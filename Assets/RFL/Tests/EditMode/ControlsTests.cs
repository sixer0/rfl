#nullable enable
using System;
using NUnit.Framework;
using RFL.Data;
using RFL.Sim;

namespace RFL.Tests
{
    /// <summary>
    /// The controls of the design document (APP-036): one or more tests per control, by its rule number in the
    /// C-0016 table. The table itself stays outside this repository.
    /// </summary>
    public class ControlsTests
    {
        static readonly InputFrame None = default;

        static Simulation Sim() =>
            new Simulation(
                StarterMoves.Table(),
                StarterMoves.Fighter(StarterTypes.Get(StarterType.Standard)),
                StarterMoves.Fighter(StarterTypes.Get(StarterType.Standard))
            );

        static MatchState Fight(Simulation sim, int p1Mm = -650, int p2Mm = 650)
        {
            var s = sim.NewMatch(new MatchConfig { Mode = MatchMode.Training, Seed = 1 });
            s.P1.X = Fix.FromMilli(p1Mm);
            s.P2.X = Fix.FromMilli(p2Mm);
            s.Phase = MatchPhase.Fight;
            s.PhaseFrames = 0;
            return s;
        }

        static void Run(
            Simulation sim,
            ref MatchState s,
            Func<int, InputFrame> p1,
            int ticks,
            Action<int, MatchState>? each = null
        )
        {
            for (int t = 0; t < ticks; t++)
            {
                sim.Tick(ref s, p1(t), None);
                each?.Invoke(t, s);
            }
        }

        /// <summary>The state with P1's record of its last buttons left out, which follows the input by design.</summary>
        static ulong FightHash(MatchState s)
        {
            s.P1.PrevButtons = 0;
            return s.Hash();
        }

        static ulong AfterHolding(byte buttons, byte dirs, int ticks = 60)
        {
            var sim = Sim();
            var s = Fight(sim);
            Run(sim, ref s, t => new InputFrame(buttons, dirs), ticks);
            return FightHash(s);
        }

        static ulong AfterTapping(byte buttons, int ticks = 60)
        {
            var sim = Sim();
            var s = Fight(sim);
            Run(sim, ref s, t => t % 4 == 0 ? new InputFrame(buttons, 0) : None, ticks);
            return FightHash(s);
        }

        // ---------------------------------------------------------------- DN-016: the four new buttons

        [Test]
        public void NewButtonsHaveTheFourFreeBits()
        {
            byte all = (byte)(
                InputFrame.LeftTrigger
                | InputFrame.RightTrigger
                | InputFrame.LeftBumper
                | InputFrame.RightBumper
            );
            Assert.AreEqual(0xF0, all);
            Assert.AreEqual(0, all & InputFrame.FaceButtons);
            Assert.AreEqual(0x0F, InputFrame.FaceButtons);
        }

        [TestCase(InputFrame.LeftTrigger)]
        [TestCase(InputFrame.RightTrigger)]
        [TestCase(InputFrame.LeftBumper)]
        [TestCase(InputFrame.RightBumper)]
        [TestCase((byte)(InputFrame.LeftBumper | InputFrame.RightBumper))]
        public void ButtonsWithoutAnActionChangeNoState(byte buttons)
        {
            ulong idle = AfterHolding(0, 0);
            Assert.AreEqual(idle, AfterHolding(buttons, 0), "held");
            Assert.AreEqual(idle, AfterTapping(buttons), "tapped");
        }
    }
}
