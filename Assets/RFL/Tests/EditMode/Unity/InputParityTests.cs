#nullable enable
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using RFL.Game.Input;
using RFL.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace RFL.Tests
{
    /// <summary>
    /// The same scripted presses on a pad and on a keyboard give identical InputFrame sequences, including
    /// taps shorter than one tick, a release and press again inside one tick, the later of two opposite taps,
    /// and a stick held near its press point (APP-032). Each step is one rendered frame; some end with a tick.
    /// </summary>
    public class InputParityTests : InputTestFixture
    {
        const byte LP = InputFrame.LeftPunch,
            RP = InputFrame.RightPunch,
            LK = InputFrame.LeftKick,
            RK = InputFrame.RightKick;
        const byte L = InputFrame.Left,
            R = InputFrame.Right,
            U = InputFrame.Up,
            D = InputFrame.Down;

        readonly struct Step
        {
            public readonly byte Buttons,
                Dirs;
            public readonly bool Tick;

            // On the stick, the direction is held at 0.48 instead of 1: below the press point, above the
            // release point (FightInputTests.StickNearThePressPointDoesNotTapAgain). Keys and d-pad hold it.
            public readonly bool Near;

            public Step(byte buttons, byte dirs, bool tick, bool near = false)
            {
                Buttons = buttons;
                Dirs = dirs;
                Tick = tick;
                Near = near;
            }
        }

        // What is held during each rendered frame, and whether a tick samples after it.
        static readonly Step[] Script =
        {
            new Step(0, 0, true),
            new Step(LP, 0, false), // a punch tap shorter than one tick
            new Step(0, 0, true),
            new Step(0, R, false),
            new Step(0, R, true),
            new Step(RP, R, false),
            new Step(RP, R, true),
            new Step(0, 0, false),
            new Step(0, L, false), // a direction tap shorter than one tick
            new Step(0, 0, true),
            new Step(LK, U, false),
            new Step(LK | RK, U, true),
            new Step(0, D, true),
            new Step(0, L | R, true), // opposite directions cancel (keys and d-pad; a stick is centred)
            new Step(LP, 0, true),
            new Step(0, 0, false), // released and pressed again inside one tick
            new Step(LP, 0, true),
            new Step(LP, 0, true),
            new Step(0, L, false), // two opposite taps inside one tick: the later wins
            new Step(0, R, false),
            new Step(0, 0, true),
            new Step(0, 0, true),
            new Step(0, R, true),
            new Step(0, R, true, near: true), // the stick stays held near its press point
            new Step(0, R, true),
            new Step(0, 0, true),
        };

        static readonly InputFrame[] Expected =
        {
            new InputFrame(0, 0),
            new InputFrame(LP, 0),
            new InputFrame(0, R),
            new InputFrame(RP, R),
            new InputFrame(0, L),
            new InputFrame(LK | RK, U),
            new InputFrame(0, D),
            new InputFrame(0, 0),
            new InputFrame(LP, 0),
            new InputFrame(0, 0), // one empty tick between the two presses
            new InputFrame(LP, 0),
            new InputFrame(0, R),
            new InputFrame(0, 0),
            new InputFrame(0, R),
            new InputFrame(0, R),
            new InputFrame(0, R),
            new InputFrame(0, 0),
        };

        static KeyboardState Keys(Step s)
        {
            var keys = new List<Key>();
            void Add(bool on, Key k)
            {
                if (on)
                    keys.Add(k);
            }
            Add((s.Buttons & LP) != 0, Key.U);
            Add((s.Buttons & RP) != 0, Key.I);
            Add((s.Buttons & LK) != 0, Key.J);
            Add((s.Buttons & RK) != 0, Key.K);
            Add((s.Dirs & L) != 0, Key.A);
            Add((s.Dirs & R) != 0, Key.D);
            Add((s.Dirs & U) != 0, Key.W);
            Add((s.Dirs & D) != 0, Key.S);
            return new KeyboardState(keys.ToArray());
        }

        static GamepadState Pad(Step s, bool stick)
        {
            var buttons = new List<GamepadButton>();
            void Add(bool on, GamepadButton b)
            {
                if (on)
                    buttons.Add(b);
            }
            Add((s.Buttons & LP) != 0, GamepadButton.West);
            Add((s.Buttons & RP) != 0, GamepadButton.North);
            Add((s.Buttons & LK) != 0, GamepadButton.South);
            Add((s.Buttons & RK) != 0, GamepadButton.East);
            if (!stick)
            {
                Add((s.Dirs & L) != 0, GamepadButton.DpadLeft);
                Add((s.Dirs & R) != 0, GamepadButton.DpadRight);
                Add((s.Dirs & U) != 0, GamepadButton.DpadUp);
                Add((s.Dirs & D) != 0, GamepadButton.DpadDown);
            }
            var state = new GamepadState(buttons.ToArray());
            float tilt = s.Near ? 0.48f : 1f;
            if (stick)
                state.leftStick = new Vector2(
                    ((s.Dirs & R) != 0 ? tilt : 0f) - ((s.Dirs & L) != 0 ? tilt : 0f),
                    ((s.Dirs & U) != 0 ? tilt : 0f) - ((s.Dirs & D) != 0 ? tilt : 0f)
                );
            return state;
        }

        [TestCase(false, TestName = "PadDpadAndKeyboardGiveTheSameFrames")]
        [TestCase(true, TestName = "PadStickAndKeyboardGiveTheSameFrames")]
        public void PadAndKeyboardGiveTheSameFrames(bool stick)
        {
            var pad = InputSystem.AddDevice<Gamepad>();
            var keyboard = InputSystem.AddDevice<Keyboard>();
            using var padInput = new FightInput(pad);
            using var keyInput = new FightInput(keyboard);
            var fromPad = new List<InputFrame>();
            var fromKeys = new List<InputFrame>();

            foreach (var s in Script)
            {
                InputSystem.QueueStateEvent(pad, Pad(s, stick));
                InputSystem.QueueStateEvent(keyboard, Keys(s));
                InputSystem.Update();
                padInput.Latch();
                keyInput.Latch();
                if (s.Tick)
                {
                    fromPad.Add(padInput.Sample());
                    fromKeys.Add(keyInput.Sample());
                }
            }

            string Show(IEnumerable<InputFrame> fs) =>
                string.Join(" ", fs.Select(f => $"{f.Buttons}/{f.Dirs}"));
            Assert.AreEqual(Show(Expected), Show(fromKeys), "keyboard");
            Assert.AreEqual(Show(fromKeys), Show(fromPad), stick ? "pad stick" : "pad d-pad");
        }
    }
}
