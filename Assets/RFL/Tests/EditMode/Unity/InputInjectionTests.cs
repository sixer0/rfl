#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using RFL.Game.Input;
using RFL.Sim;

namespace RFL.Tests
{
    /// <summary>
    /// The game reads fight input from devices only: no type in RFL.Game takes an InputFrame from outside or
    /// keeps a queue of them, so a player build has no test-only way to inject input (APP-032). Tests drive
    /// virtual devices instead.
    /// </summary>
    public class InputInjectionTests
    {
        static bool Mentions(Type t) =>
            t == typeof(InputFrame)
            || (t.HasElementType && Mentions(t.GetElementType()!))
            || (t.IsGenericType && t.GetGenericArguments().Any(Mentions));

        [Test]
        public void NoGameTypeTakesOrStoresInputFrames()
        {
            const BindingFlags all =
                BindingFlags.Public
                | BindingFlags.NonPublic
                | BindingFlags.Instance
                | BindingFlags.Static
                | BindingFlags.DeclaredOnly;
            var found = new List<string>();
            foreach (var type in typeof(FightInput).Assembly.GetTypes())
            {
                foreach (
                    var m in type.GetMethods(all)
                        .Cast<MethodBase>()
                        .Concat(type.GetConstructors(all))
                )
                {
                    if (m.GetParameters().Any(p => Mentions(p.ParameterType)))
                        found.Add($"{type.FullName}.{m.Name}");
                }
                foreach (var f in type.GetFields(all))
                {
                    if (Mentions(f.FieldType))
                        found.Add($"{type.FullName}.{f.Name}");
                }
            }
            Assert.IsEmpty(found, "takes or stores InputFrames: " + string.Join(", ", found));
        }

        [Test]
        public void TheCheckFindsAQueueOfFrames()
        {
            Assert.IsTrue(Mentions(typeof(Queue<InputFrame>)));
            Assert.IsTrue(Mentions(typeof(InputFrame[])));
            Assert.IsTrue(Mentions(typeof(Func<int, InputFrame>)));
            Assert.IsFalse(Mentions(typeof(byte)));
        }
    }
}
