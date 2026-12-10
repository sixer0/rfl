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

        /// <summary>The state with P1's record of its last input left out, which follows the input by design.</summary>
        static ulong FightHash(MatchState s)
        {
            s.P1.PrevButtons = 0;
            s.P1.PrevDirs = 0;
            return s.Hash();
        }

        static ulong AfterHolding(byte buttons, byte dirs, int ticks = 60)
        {
            var sim = Sim();
            var s = Fight(sim);
            Run(sim, ref s, t => new InputFrame(buttons, dirs), ticks);
            return FightHash(s);
        }

        static ulong AfterTapping(byte buttons, byte dirs = 0, int ticks = 60)
        {
            var sim = Sim();
            var s = Fight(sim);
            Run(sim, ref s, t => t % 4 == 0 ? new InputFrame(buttons, dirs) : None, ticks);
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

        [TestCase(InputFrame.LeftBumper)]
        [TestCase(InputFrame.RightBumper)]
        [TestCase((byte)(InputFrame.LeftBumper | InputFrame.RightBumper))]
        public void ButtonsWithoutAnActionChangeNoState(byte buttons)
        {
            ulong idle = AfterHolding(0, 0);
            Assert.AreEqual(idle, AfterHolding(buttons, 0), "held");
            Assert.AreEqual(idle, AfterTapping(buttons), "tapped");
        }

        // ---------------------------------------------------------------- CM-03: no free jump

        [Test]
        public void UpDoesNotJump()
        {
            var sim = Sim();
            var s = Fight(sim);
            bool jumped = false;
            Run(
                sim,
                ref s,
                t => new InputFrame(0, InputFrame.Up),
                120,
                (t, st) => jumped |= st.P1.Mode == RobotMode.Jump
            );
            Assert.IsFalse(jumped, "held for two seconds");
            Assert.AreEqual(AfterHolding(0, 0), AfterHolding(0, InputFrame.Up), "held");
            Assert.AreEqual(AfterHolding(0, 0), AfterTapping(0, InputFrame.Up), "tapped");
        }

        // ---------------------------------------------------------------- CM-06, CM-13: heavy punches, no kicks

        [TestCase(InputFrame.LeftHeavy, MoveId.HeavyLeft)]
        [TestCase(InputFrame.RightHeavy, MoveId.HeavyRight)]
        public void AAndBStartTheHeavyPunches(byte button, MoveId heavy)
        {
            var sim = Sim();
            var s = Fight(sim);
            Run(sim, ref s, t => t == 0 ? new InputFrame(button, 0) : None, 1);
            Assert.AreEqual(RobotMode.Attack, s.P1.Mode);
            Assert.AreEqual(heavy, s.P1.Move);
            var m = sim.Move(heavy);
            Assert.AreEqual(HitLevel.Mid, m.Level, "a punch, not a low");
            Assert.IsFalse(m.IsKick);
        }

        /// <summary>
        /// Box 3: what the design leaves out of the controls cannot be reached from input. Both robots get random
        /// frames over every button and direction bit, each held for 8 ticks, for a whole round.
        /// </summary>
        [Test]
        public void NoInputReachesAKickOrAJump()
        {
            var sim = Sim();
            var s = Fight(sim);
            uint lcg = 20261209;
            InputFrame Next()
            {
                lcg = lcg * 1664525u + 1013904223u;
                return new InputFrame((byte)(lcg >> 24), (byte)((lcg >> 16) & 15));
            }
            InputFrame in1 = default,
                in2 = default;
            int attacks = 0;
            for (int t = 0; t < 5400; t++)
            {
                if (t % 8 == 0)
                {
                    in1 = Next();
                    in2 = Next();
                }
                sim.Tick(ref s, in1, in2);
                foreach (var r in new[] { s.P1, s.P2 })
                {
                    Assert.AreNotEqual(RobotMode.Jump, r.Mode, $"tick {t}: a jump");
                    Assert.IsFalse(
                        r.Mode == RobotMode.Attack && sim.Move(r.Move).IsKick,
                        $"tick {t}: {r.Move}"
                    );
                    if (r.Mode == RobotMode.Attack && r.MoveFrame == 1)
                        attacks++;
                }
            }
            Assert.Greater(attacks, 100, "the random input does start moves");
        }

        // ---------------------------------------------------------------- CM-08: block on LT

        static (int hits, int blocks, int p2Mm) JabAgainst(InputFrame p2)
        {
            var sim = Sim();
            var s = Fight(sim);
            int hits = 0,
                blocks = 0;
            for (int t = 0; t < 40; t++)
            {
                sim.Tick(ref s, t == 0 ? new InputFrame(InputFrame.LeftPunch, 0) : None, p2);
                for (int i = 0; i < s.EventCount; i++)
                {
                    hits += s.Event(i).Type == SimEventType.Hit ? 1 : 0;
                    blocks += s.Event(i).Type == SimEventType.Block ? 1 : 0;
                }
            }
            return (hits, blocks, s.P2.X.ToMilli());
        }

        [Test]
        public void LtBlocksAndStandsStill()
        {
            // P2 stands on the right, so right is back for it.
            var r = JabAgainst(new InputFrame(InputFrame.LeftTrigger, InputFrame.Right));
            Assert.AreEqual((0, 1), (r.hits, r.blocks));
            Assert.That(
                r.p2Mm,
                Is.InRange(650, 800),
                "no walking while blocking; only the pushback"
            );
        }

        [Test]
        public void HoldingBackOnlyWalksBack()
        {
            var r = JabAgainst(new InputFrame(0, InputFrame.Right));
            Assert.AreEqual((1, 0), (r.hits, r.blocks), "back is no guard");
        }

        // ---------------------------------------------------------------- CM-10: duck on RT

        [Test]
        public void RtDucksAndStandsStill()
        {
            var sim = Sim();
            var s = Fight(sim, -2000, 2000);
            Run(sim, ref s, t => new InputFrame(InputFrame.RightTrigger, InputFrame.Right), 30);
            Assert.IsTrue(s.P1.Crouching);
            Assert.IsFalse(s.P1.Blocking, "a duck is no guard");
            Assert.AreEqual(-2000, s.P1.X.ToMilli(), "ducking robots do not walk");
        }

        [Test]
        public void DownAloneDoesNothing()
        {
            Assert.AreEqual(AfterHolding(0, 0), AfterHolding(0, InputFrame.Down), "held");
            Assert.AreEqual(AfterHolding(0, 0), AfterTapping(0, InputFrame.Down), "tapped");
        }

        // ---------------------------------------------------------------- CM-11: dodge on LB

        static int Dashes(Func<int, InputFrame> p1, int ticks = 60)
        {
            var sim = Sim();
            var s = Fight(sim, -2000, 2000);
            int dashes = 0;
            Run(sim, ref s, p1, ticks, (t, st) =>
            {
                for (int i = 0; i < st.EventCount; i++)
                    dashes += st.Event(i).Type == SimEventType.Dash ? 1 : 0;
            });
            return dashes;
        }

        [Test]
        public void LbAndForwardDashWhicheverComesFirst()
        {
            Assert.AreEqual(
                1,
                Dashes(t => new InputFrame(
                    InputFrame.LeftBumper,
                    t >= 5 ? InputFrame.Right : (byte)0
                )),
                "LB held, then forward"
            );
            Assert.AreEqual(
                1,
                Dashes(t => new InputFrame(
                    t >= 5 ? InputFrame.LeftBumper : (byte)0,
                    InputFrame.Right
                )),
                "walking forward, then LB"
            );
        }

        [Test]
        public void HoldingLbAndForwardDashesOnce()
        {
            Assert.AreEqual(
                1,
                Dashes(t => new InputFrame(InputFrame.LeftBumper, InputFrame.Right), 120)
            );
        }

        [Test]
        public void ADoubleTapNoLongerDashes()
        {
            Assert.AreEqual(
                0,
                Dashes(t => t == 0 || t == 6 ? new InputFrame(0, InputFrame.Right) : None)
            );
        }

        [TestCase(InputFrame.Up)]
        [TestCase(InputFrame.Down)]
        public void LbWithUpOrDownDoesNothing(byte dir)
        {
            ulong idle = AfterHolding(0, 0);
            Assert.AreEqual(idle, AfterHolding(InputFrame.LeftBumper, dir), "held");
            Assert.AreEqual(idle, AfterTapping(InputFrame.LeftBumper, dir), "tapped");
        }

        // ---------------------------------------------------------------- CM-12, CM-14: RB and LB + RB

        [TestCase(InputFrame.LeftPunch)]
        [TestCase(InputFrame.RightPunch)]
        [TestCase(InputFrame.LeftHeavy)]
        [TestCase(InputFrame.RightHeavy)]
        public void APunchWithRbHeldDoesNothing(byte punch)
        {
            var sim = Sim();
            var s = Fight(sim);
            Run(
                sim,
                ref s,
                t => new InputFrame((byte)(InputFrame.RightBumper | (t % 4 == 0 ? punch : 0)), 0),
                60
            );
            Assert.AreEqual(AfterHolding(0, 0), FightHash(s), "tapped while RB is held");
            Assert.AreEqual(
                AfterHolding(0, 0),
                AfterTapping((byte)(InputFrame.RightBumper | punch)),
                "pressed with RB"
            );
        }

        [Test]
        public void LbAndRbWithADirectionDoNotDash()
        {
            const byte both = InputFrame.LeftBumper | InputFrame.RightBumper;
            Assert.AreEqual(0, Dashes(t => new InputFrame(both, InputFrame.Right)), "forward");
            Assert.AreEqual(0, Dashes(t => new InputFrame(both, InputFrame.Left)), "back");
        }
    }
}
