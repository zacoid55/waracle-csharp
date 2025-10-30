using Microsoft.Playwright;
using NUnit.Framework;

namespace QaTaskCSharp;

[SetUpFixture]
public class GlobalSetup
{
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Microsoft.Playwright.Program.Main(new[] { "install" });
    }
}
