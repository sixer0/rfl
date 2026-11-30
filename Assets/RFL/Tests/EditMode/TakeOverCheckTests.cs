#nullable enable
using NUnit.Framework;

namespace RFL.Tests
{
    // Take-over check (tools/ci_handoff.md): fails on purpose. Never merged.
    public class TakeOverCheckTests
    {
        [Test]
        public void FailsOnPurpose() => Assert.AreEqual(1, 2);
    }
}
