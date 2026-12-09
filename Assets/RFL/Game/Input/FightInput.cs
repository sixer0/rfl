#nullable enable
using System;
using RFL.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;

namespace RFL.Game.Input
{
    /// <summary>
    /// Turns one device into one <see cref="InputFrame"/> per simulation tick. Presses and direction taps are
    /// latched every rendered frame, so a tap shorter than a tick is never lost. The latch is emptied when the
    /// game loses focus and when the device is removed, disconnected, reset or disabled. Held buttons are read
    /// from the device, so they let go when the Input System resets or syncs it; with runInBackground off, it
    /// does that when focus returns; a button still held then is the same press, not a new one. A removed or
    /// disabled device gives empty frames. A stick direction is let go
    /// only below its release point (InputSettings.buttonReleaseThreshold of the press point), so a stick held
    /// near the press point does not tap again and again.
    /// Layout (Xbox names): X left punch, Y right punch, A left kick, B right kick; keyboard U, I, J, K
    /// and WASD or arrows. The controls of the design document replace it with APP-036.
    /// </summary>
    public sealed class FightInput : IDisposable
    {
        readonly InputDevice? _device;
        readonly Layout? _layout;
        byte _latchedButtons;
        byte _latchedDirs;

        // What the last tick reported, the bits not held at some point since then, and presses held back
        // one tick: the sim sees a press only as a change from 0 to 1, so two presses of one bit in two
        // ticks in a row need an empty tick between them.
        byte _lastButtons;
        byte _lastDirs;
        byte _upButtons = 0xFF;
        byte _upDirs = 0xFF;
        byte _carryButtons;
        byte _carryDirs;

        // Stick directions held, with a release point below the press point; the Input System's own
        // isPressed has none, so noise around the press point would read as repeated taps (and dashes).
        byte _stickHeld;

        // The Input System update last latched, so a press is latched once whatever the call order.
        long _latchedUpdate = -1;
        bool _disposed;

        public FightInput(InputDevice? device)
        {
            _device = device;
            _layout = device switch
            {
                Gamepad g => Layout.For(g),
                Keyboard k => Layout.For(k),
                _ => null,
            };
            if (_layout == null)
                return;
            // The Input System tracks a press and release inside one update only for a control that has
            // been asked once; ask now, so a tap in the first frame is kept.
            Read(_layout.Buttons, Edge.Pressed);
            Read(_layout.Dirs, Edge.Pressed);
            InputSystem.onDeviceChange += OnDeviceChange;
            Application.focusChanged += OnFocusChanged;
        }

        public InputDevice? Device => _device;

        bool Live => !_disposed && _layout != null && _device!.added && _device.enabled;

        /// <summary>
        /// Call once per rendered frame, after the Input System has updated. A second call in the same
        /// update does nothing, and <see cref="Sample"/> latches first, so the order of the two does not matter.
        /// </summary>
        public void Latch()
        {
            if (!Live)
            {
                Clear();
                return;
            }
            uint update = InputState.updateCount;
            if (_latchedUpdate == update)
                return;
            _latchedUpdate = update;
            byte pressed = Read(_layout!.Buttons, Edge.Pressed);
            _latchedButtons |= pressed;
            _upButtons |= Up(_layout.Buttons, pressed);
            byte stickBefore = _stickHeld;
            _stickHeld = Stick(_layout.Stick, stickBefore);
            // A direction tap replaces an earlier tap of the opposite one, so the later tap wins.
            byte tapped = (byte)(Read(_layout.Dirs, Edge.Pressed) | (_stickHeld & ~stickBefore));
            _latchedDirs = (byte)((_latchedDirs & ~Opposite(tapped)) | tapped);
            byte releasedDirs = (byte)(
                Read(_layout.Dirs, Edge.Released) | (stickBefore & ~_stickHeld)
            );
            _upDirs |= (byte)(~HeldDirs() | (releasedDirs & tapped));
        }

        byte HeldDirs() => (byte)(Read(_layout!.Dirs, Edge.Held) | _stickHeld);

        static byte Stick(Binding[] bindings, byte before)
        {
            float release = InputSystem.settings.buttonReleaseThreshold;
            byte bits = 0;
            foreach (var b in bindings)
            {
                var c = b.Controls[0];
                float v = c.ReadValue();
                float press = c.pressPointOrDefault;
                if ((before & b.Bit) != 0 ? v > press * release : v >= press)
                    bits |= b.Bit;
            }
            return bits;
        }

        /// <summary>Bits not held now, or released and pressed again inside this update.</summary>
        static byte Up(Binding[] bindings, byte pressed) =>
            (byte)(~Read(bindings, Edge.Held) | (Read(bindings, Edge.Released) & pressed));

        /// <summary>Call once per simulation tick, right before the step. Empties the latch.</summary>
        public InputFrame Sample()
        {
            Latch();
            if (!Live)
            {
                _lastButtons = _lastDirs = _stickHeld = 0;
                return default;
            }
            byte heldButtons = Read(_layout!.Buttons, Edge.Held);
            byte buttons = (byte)(heldButtons | _latchedButtons | _carryButtons);
            byte held = HeldDirs();
            // A tap counts unless the opposite direction is held now; held wins. A held-back press and a tap
            // of the opposite direction in the same tick cancel out and neither reaches the sim (of two taps,
            // the later wins; the held-back press is not a tap of this tick).
            byte dirs = Cancel((byte)(held | ((_latchedDirs | _carryDirs) & ~Opposite(held))));
            // Pressed again since the last tick reported it: report 0 now and the press on the next tick.
            // A third press before that tick merges into the held-back one, so the sim sees two presses.
            byte againButtons = (byte)(_lastButtons & _upButtons & buttons);
            byte againDirs = (byte)(_lastDirs & _upDirs & dirs);
            buttons &= (byte)~againButtons;
            dirs &= (byte)~againDirs;
            _latchedButtons = 0;
            _latchedDirs = 0;
            _carryButtons = againButtons;
            _carryDirs = againDirs;
            _lastButtons = buttons;
            _lastDirs = dirs;
            _upButtons = (byte)~heldButtons;
            _upDirs = (byte)~held;
            return new InputFrame(buttons, dirs);
        }

        /// <summary>Drops the two handlers; from then on every frame is empty.</summary>
        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            if (_layout != null)
            {
                InputSystem.onDeviceChange -= OnDeviceChange;
                Application.focusChanged -= OnFocusChanged;
            }
            Clear();
        }

        /// <summary>
        /// Forgets latched presses and a press held back a tick. What is held is left to the device, so a
        /// button or stick held through this stays the same press and does not reach the sim as a new one.
        /// The release is forgotten too: released and pressed again between the last tick and a focus loss,
        /// a button or direction reaches the sim as one long press.
        /// </summary>
        void Clear()
        {
            _latchedButtons = 0;
            _latchedDirs = 0;
            _carryButtons = 0;
            _carryDirs = 0;
            _upButtons = 0;
            _upDirs = 0;
        }

        // runInBackground is off: the player stops on focus loss and the Input System only syncs the device
        // when focus returns, so a press latched just before would otherwise reach the first tick after.
        void OnFocusChanged(bool focus)
        {
            if (!focus)
                Clear();
        }

        void OnDeviceChange(InputDevice device, InputDeviceChange change)
        {
            if (device != _device)
                return;
            switch (change)
            {
                case InputDeviceChange.Removed:
                case InputDeviceChange.Disconnected:
                case InputDeviceChange.Disabled:
                case InputDeviceChange.SoftReset:
                case InputDeviceChange.HardReset:
                    Clear();
                    break;
            }
        }

        const byte Horizontal = InputFrame.Left | InputFrame.Right;
        const byte Vertical = InputFrame.Up | InputFrame.Down;

        static byte Opposite(byte d) =>
            (byte)(
                ((d & InputFrame.Left) != 0 ? InputFrame.Right : 0)
                | ((d & InputFrame.Right) != 0 ? InputFrame.Left : 0)
                | ((d & InputFrame.Up) != 0 ? InputFrame.Down : 0)
                | ((d & InputFrame.Down) != 0 ? InputFrame.Up : 0)
            );

        /// <summary>Left with right, or up with down, cancel out.</summary>
        static byte Cancel(byte d)
        {
            if ((d & Horizontal) == Horizontal)
                d &= unchecked((byte)~Horizontal);
            if ((d & Vertical) == Vertical)
                d &= unchecked((byte)~Vertical);
            return d;
        }

        enum Edge
        {
            Held,
            Pressed,
            Released,
        }

        static byte Read(Binding[] bindings, Edge edge)
        {
            byte bits = 0;
            foreach (var b in bindings)
            {
                foreach (var c in b.Controls)
                {
                    bool on = edge switch
                    {
                        Edge.Pressed => c.wasPressedThisFrame,
                        Edge.Released => c.wasReleasedThisFrame,
                        _ => c.isPressed,
                    };
                    if (on)
                    {
                        bits |= b.Bit;
                        break;
                    }
                }
            }
            return bits;
        }

        readonly struct Binding
        {
            public readonly byte Bit;
            public readonly ButtonControl[] Controls;

            public Binding(byte bit, params ButtonControl[] controls)
            {
                Bit = bit;
                Controls = controls;
            }
        }

        /// <summary>One table per device: each InputFrame bit and the controls that set it.</summary>
        sealed class Layout
        {
            public Binding[] Buttons = Array.Empty<Binding>();
            public Binding[] Dirs = Array.Empty<Binding>();

            /// <summary>Stick directions, one control each, read with a release point (see <see cref="Stick"/>).</summary>
            public Binding[] Stick = Array.Empty<Binding>();

            public static Layout For(Gamepad g) =>
                new Layout
                {
                    Buttons = new[]
                    {
                        new Binding(InputFrame.LeftPunch, g.buttonWest),
                        new Binding(InputFrame.RightPunch, g.buttonNorth),
                        new Binding(InputFrame.LeftKick, g.buttonSouth),
                        new Binding(InputFrame.RightKick, g.buttonEast),
                    },
                    Dirs = new[]
                    {
                        new Binding(InputFrame.Left, g.dpad.left),
                        new Binding(InputFrame.Right, g.dpad.right),
                        new Binding(InputFrame.Up, g.dpad.up),
                        new Binding(InputFrame.Down, g.dpad.down),
                    },
                    Stick = new[]
                    {
                        new Binding(InputFrame.Left, g.leftStick.left),
                        new Binding(InputFrame.Right, g.leftStick.right),
                        new Binding(InputFrame.Up, g.leftStick.up),
                        new Binding(InputFrame.Down, g.leftStick.down),
                    },
                };

            public static Layout For(Keyboard k) =>
                new Layout
                {
                    Buttons = new[]
                    {
                        new Binding(InputFrame.LeftPunch, k.uKey),
                        new Binding(InputFrame.RightPunch, k.iKey),
                        new Binding(InputFrame.LeftKick, k.jKey),
                        new Binding(InputFrame.RightKick, k.kKey),
                    },
                    Dirs = new[]
                    {
                        new Binding(InputFrame.Left, k.aKey, k.leftArrowKey),
                        new Binding(InputFrame.Right, k.dKey, k.rightArrowKey),
                        new Binding(InputFrame.Up, k.wKey, k.upArrowKey),
                        new Binding(InputFrame.Down, k.sKey, k.downArrowKey),
                    },
                };
        }
    }
}
