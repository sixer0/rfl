using System;
using System.IO;
using NUnit.Framework;

/// <summary>Tests read project files relative to the repository root, as Unity does.</summary>
[SetUpFixture]
public sealed class RepositoryRoot
{
    [OneTimeSetUp]
    public void UseRepositoryRoot()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "ProjectSettings")))
            dir = dir.Parent;
        Assert.IsNotNull(dir, "repository root not found");
        Environment.CurrentDirectory = dir.FullName;
    }
}
