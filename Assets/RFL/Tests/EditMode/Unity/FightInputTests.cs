#nullable enable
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
            var input = new FightInput(pad);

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
        public void NoDeviceGivesEmptyFrames()
        {
            var input = new FightInput(null);
            input.Latch();
            Assert.AreEqual(default(InputFrame), input.Sample());
        }
    }
}
