using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace QaTaskCSharp.Tests;

public abstract class BaseUiTest : PageTest
{
    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = "https://qa-challenge.codesubmit.io"
    };
}


