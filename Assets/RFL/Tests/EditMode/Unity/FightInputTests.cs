#nullable enable
using System.Reflection;
using NUnit.Framework;
using RFL.Game.Input;
using RFL.Sim;
using UnityEngine.InputSystem;

namespace RFL.Tests
{
    /// <summary>FightInput turns one device into one InputFrame per tick (APP-032).</summary>
    public class FightInputTests : InputTestFixture
    {
        /// <summary>One rendered frame: the Input System updates, then the driver latches.</summary>
        static void Frame(FightInput input)
        {
            InputSystem.Update();
            input.Latch();
        }

        [Test]
        public void OneFramePerTickCarriesHeldButtonsAndDirections()
        {
            var pad = InputSystem.AddDevice<Gamepad>();
            using var input = new FightInput(pad);

            Press(pad.buttonWest, queueEventOnly: true);
            Set(pad.leftStick, new UnityEngine.Vector2(1f, 0f), queueEventOnly: true);
            Frame(input);
            var f = input.Sample();
            Assert.AreEqual(InputFrame.LeftPunch, f.Buttons);
            Assert.AreEqual(InputFrame.Right, f.Dirs);

            Frame(input);
            Assert.AreEqual(
                InputFrame.LeftPunch,
                input.Sample().Buttons,
                "a held button stays in the next tick"
            );

            Release(pad.buttonWest, queueEventOnly: true);
            Set(pad.leftStick, UnityEngine.Vector2.zero, queueEventOnly: true);
            Frame(input);
            f = input.Sample();
            Assert.AreEqual(0, f.Buttons);
            Assert.AreEqual(0, f.Dirs);
        }

        [Test]
        public void ButtonTapShorterThanATickIsKept()
        {
            var pad = InputSystem.AddDevice<Gamepad>();
            using var input = new FightInput(pad);

            Press(pad.buttonNorth, queueEventOnly: true);
            Frame(input);
            Release(pad.buttonNorth, queueEventOnly: true);
            Frame(input);
            Assert.AreEqual(
                InputFrame.RightPunch,
                input.Sample().Buttons,
                "the tap reaches the tick"
            );
            Frame(input);
            Assert.AreEqual(0, input.Sample().Buttons, "and only that tick");
        }

        [Test]
        public void DirectionTapShorterThanATickIsKept()
        {
            var keys = InputSystem.AddDevice<Keyboard>();
            using var input = new FightInput(keys);

            Press(keys.dKey, queueEventOnly: true);
            Frame(input);
            Release(keys.dKey, queueEventOnly: true);
            Frame(input);
            Assert.AreEqual(InputFrame.Right, input.Sample().Dirs, "the tap reaches the tick");
            Frame(input);
            Assert.AreEqual(0, input.Sample().Dirs, "and only that tick");
        }

        [Test]
        public void SampleBeforeLatchCountsAPressOnce()
        {
            // The driver may step the sim before it latches in a frame; the press counts in one tick only.
            var keys = InputSystem.AddDevice<Keyboard>();
            using var input = new FightInput(keys);

            Press(keys.uKey, queueEventOnly: true);
            InputSystem.Update();
            Assert.AreEqual(InputFrame.LeftPunch, input.Sample().Buttons, "held at the tick");
            input.Latch();
            Release(keys.uKey, queueEventOnly: true);
            Frame(input);
            Assert.AreEqual(0, input.Sample().Buttons, "released before the next tick");
        }

        [Test]
        public void TapInTheFrameOfATickReachesThatTick()
        {
            var keys = InputSystem.AddDevice<Keyboard>();
            using var input = new FightInput(keys);

            Press(keys.uKey, queueEventOnly: true);
            Release(keys.uKey, queueEventOnly: true);
            InputSystem.Update(); // pressed and released inside the first rendered frame
            Assert.AreEqual(InputFrame.LeftPunch, input.Sample().Buttons, "that tick");
            input.Latch();
            Frame(input);
            Assert.AreEqual(0, input.Sample().Buttons, "and only that tick");
        }

        [Test]
        public void LaterOfTwoOppositeTapsWins()
        {
            var keys = InputSystem.AddDevice<Keyboard>();
            using var input = new FightInput(keys);

            Press(keys.aKey, queueEventOnly: true);
            Frame(input);
            Release(keys.aKey, queueEventOnly: true);
            Frame(input);
            Press(keys.dKey, queueEventOnly: true);
            Frame(input);
            Release(keys.dKey, queueEventOnly: true);
            Frame(input);
            Assert.AreEqual(
                InputFrame.Right,
                input.Sample().Dirs,
                "left, then right, within one tick"
            );
        }

        [Test]
        public void TapThenPressAgainGivesTheSimTwoPresses()
        {
            // The sim reads a press as a change from 0 to 1, so a second press needs an empty tick first.
            var keys = InputSystem.AddDevice<Keyboard>();
            using var input = new FightInput(keys);

            Press(keys.dKey, queueEventOnly: true);
            Frame(input);
            Release(keys.dKey, queueEventOnly: true);
            Frame(input);
            Assert.AreEqual(InputFrame.Right, input.Sample().Dirs, "the tap");
            Press(keys.dKey, queueEventOnly: true);
            Frame(input);
            Assert.AreEqual(0, input.Sample().Dirs, "one empty tick");
            Frame(input);
            Assert.AreEqual(InputFrame.Right, input.Sample().Dirs, "the second press");
            Frame(input);
            Assert.AreEqual(InputFrame.Right, input.Sample().Dirs, "held, no more gaps");
        }

        [Test]
        public void ReleaseAndPressAgainWithinATickGivesTheSimTwoPresses()
        {
            var pad = InputSystem.AddDevice<Gamepad>();
            using var input = new FightInput(pad);

            Press(pad.buttonWest, queueEventOnly: true);
            Frame(input);
            Assert.AreEqual(InputFrame.LeftPunch, input.Sample().Buttons, "held");
            Release(pad.buttonWest, queueEventOnly: true);
            Frame(input);
            Press(pad.buttonWest, queueEventOnly: true);
            Frame(input);
            Assert.AreEqual(0, input.Sample().Buttons, "one empty tick");
            Frame(input);
            Assert.AreEqual(InputFrame.LeftPunch, input.Sample().Buttons, "the second press");
            Frame(input);
            Assert.AreEqual(InputFrame.LeftPunch, input.Sample().Buttons, "held, no more gaps");
        }

        [Test]
        public void StickNearThePressPointDoesNotTapAgain()
        {
            var pad = InputSystem.AddDevice<Gamepad>();
            using var input = new FightInput(pad);
            var full = new UnityEngine.Vector2(0.8f, 0f);
            var near = new UnityEngine.Vector2(0.48f, 0f); // below the press point, above the release point
            var low = new UnityEngine.Vector2(0.3f, 0f);

            Set(pad.leftStick, near, queueEventOnly: true);
            InputSystem.Update();
            float press = pad.leftStick.right.pressPointOrDefault;
            float value = pad.leftStick.right.ReadValue();
            Assert.That(value, Is.LessThan(press), "the near value is below the press point");
            Assert.That(
                value,
                Is.GreaterThan(press * InputSystem.settings.buttonReleaseThreshold),
                "and above the release point"
            );
            Assert.AreEqual(0, input.Sample().Dirs, "near alone does not press");

            for (int i = 0; i < 3; i++)
            {
                Set(pad.leftStick, full, queueEventOnly: true);
                Frame(input);
                Assert.AreEqual(InputFrame.Right, input.Sample().Dirs, $"full, pass {i}");
                Set(pad.leftStick, near, queueEventOnly: true);
                Frame(input);
                Assert.AreEqual(
                    InputFrame.Right,
                    input.Sample().Dirs,
                    $"back near, pass {i}: still held"
                );
            }
            Set(pad.leftStick, low, queueEventOnly: true);
            Frame(input);
            Assert.AreEqual(0, input.Sample().Dirs, "below the release point");
        }

        [Test]
        public void HeldDirectionWinsOverATapOfTheOpposite()
        {
            var keys = InputSystem.AddDevice<Keyboard>();
            using var input = new FightInput(keys);

            Press(keys.aKey, queueEventOnly: true);
            Frame(input);
            Release(keys.aKey, queueEventOnly: true);
            Frame(input);
            Press(keys.dKey, queueEventOnly: true);
            Frame(input);
            Assert.AreEqual(
                InputFrame.Right,
                input.Sample().Dirs,
                "left was tapped, right is held"
            );
        }

        [Test]
        public void NothingStaysLatchedAfterThePadIsRemoved()
        {
            var pad = InputSystem.AddDevice<Gamepad>();
            using var input = new FightInput(pad);

            Press(pad.buttonWest, queueEventOnly: true);
            Frame(input);
            Release(pad.buttonWest, queueEventOnly: true);
            InputSystem.Update(); // the tap is latched, not yet sampled
            InputSystem.RemoveDevice(pad);
            Assert.AreEqual(
                default(InputFrame),
                input.Sample(),
                "a removed pad gives empty frames"
            );

            InputSystem.AddDevice(pad); // a reconnect adds the same device again
            Frame(input);
            Assert.AreEqual(
                0,
                input.Sample().Buttons,
                "the tap from before is gone when it comes back"
            );
        }

        [Test]
        public void RemovalEmptiesTheLatchBeforeAnySample()
        {
            // No Sample runs while the pad is gone, so only the device-change handler can empty the latch.
            // Disabling is not tested on its own: the Input System also resets a device it disables or
            // enables, and the reset empties the latch (NothingStaysHeldAfterTheDeviceIsResetOrDisabled).
            var pad = InputSystem.AddDevice<Gamepad>();
            using var input = new FightInput(pad);

            Press(pad.buttonWest, queueEventOnly: true);
            Frame(input);
            Release(pad.buttonWest, queueEventOnly: true);
            InputSystem.Update();
            InputSystem.RemoveDevice(pad);
            InputSystem.AddDevice(pad);
            Frame(input);
            Assert.AreEqual(0, input.Sample().Buttons, "the tap from before the removal is gone");
        }

        [Test]
        public void NothingStaysHeldAfterTheDeviceIsResetOrDisabled()
        {
            // The Input System resets or disables a device on focus changes, depending on its settings.
            var keys = InputSystem.AddDevice<Keyboard>();
            using var input = new FightInput(keys);

            Press(keys.uKey, queueEventOnly: true);
            Press(keys.wKey, queueEventOnly: true);
            Frame(input);
            InputSystem.ResetDevice(keys);
            Assert.AreEqual(default(InputFrame), input.Sample(), "after a reset");

            Press(keys.uKey, queueEventOnly: true);
            Frame(input);
            InputSystem.DisableDevice(keys);
            Assert.AreEqual(default(InputFrame), input.Sample(), "while disabled");
            InputSystem.EnableDevice(keys);
            Release(keys.uKey, queueEventOnly: true);
            Frame(input);
            Assert.AreEqual(default(InputFrame), input.Sample(), "after it is enabled again");
        }

        [Test]
        public void FocusLossEmptiesTheLatch()
        {
            var keys = InputSystem.AddDevice<Keyboard>();
            using var input = new FightInput(keys);

            Press(keys.uKey, queueEventOnly: true);
            Frame(input);
            Release(keys.uKey, queueEventOnly: true);
            InputSystem.Update(); // released while the game is in the background; no frame runs
            LoseFocus(input);
            Assert.AreEqual(0, input.Sample().Buttons);
        }

        [Test]
        public void HeldThroughAFocusLossIsNotPressedAgain()
        {
            // The device keeps its state through the focus loss (a sync on refocus, or a pad that keeps
            // sending); the sim must see one long press, not a release and a new press.
            var keys = InputSystem.AddDevice<Keyboard>();
            using var input = new FightInput(keys);
            var held = new InputFrame(InputFrame.LeftPunch, InputFrame.Right);

            Press(keys.uKey, queueEventOnly: true);
            Press(keys.dKey, queueEventOnly: true);
            Frame(input);
            Assert.AreEqual(held, input.Sample(), "held before the focus loss");
            LoseFocus(input);
            for (int i = 0; i < 2; i++)
            {
                Frame(input);
                Assert.AreEqual(held, input.Sample(), $"still held, tick {i} after");
            }
        }

        [Test]
        public void StickHeldThroughAFocusLossKeepsItsReleasePoint()
        {
            var pad = InputSystem.AddDevice<Gamepad>();
            using var input = new FightInput(pad);

            Set(pad.leftStick, new UnityEngine.Vector2(0.8f, 0f), queueEventOnly: true);
            Frame(input);
            Assert.AreEqual(InputFrame.Right, input.Sample().Dirs, "held before the focus loss");
            LoseFocus(input);
            // Below the press point, above the release point (StickNearThePressPointDoesNotTapAgain).
            Set(pad.leftStick, new UnityEngine.Vector2(0.48f, 0f), queueEventOnly: true);
            Frame(input);
            Assert.AreEqual(
                InputFrame.Right,
                input.Sample().Dirs,
                "near the press point, still held"
            );
        }

        /// <summary>
        /// The Input System gives no focus callback and a test cannot raise Application.focusChanged,
        /// so the handler FightInput subscribes is called directly.
        /// </summary>
        static void LoseFocus(FightInput input)
        {
            var onFocusChanged = typeof(FightInput).GetMethod(
                "OnFocusChanged",
                BindingFlags.NonPublic | BindingFlags.Instance,
                null,
                new[] { typeof(bool) },
                null
            );
            Assert.IsNotNull(
                onFocusChanged,
                "FightInput has no private OnFocusChanged(bool); if the focus handler was renamed, rename it here too"
            );
            onFocusChanged!.Invoke(input, new object[] { false });
        }

        [Test]
        public void DisposedInputGivesEmptyFrames()
        {
            var keys = InputSystem.AddDevice<Keyboard>();
            var input = new FightInput(keys);

            Press(keys.uKey, queueEventOnly: true);
            Frame(input);
            input.Dispose();
            Frame(input);
            Assert.AreEqual(default(InputFrame), input.Sample());
        }

        [Test]
        public void NoDeviceGivesEmptyFrames()
        {
            var input = new FightInput(null);
            input.Latch();
            Assert.AreEqual(default(InputFrame), input.Sample());
        }
    }
}
