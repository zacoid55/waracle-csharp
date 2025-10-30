using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Text.RegularExpressions;
using NUnit.Framework;
using QaTaskCSharp.Helpers;
using QaTaskCSharp.Support;

namespace QaTaskCSharp.Tests;

[TestFixture]
public class LoginsTests : BaseUiTest
{
    [SetUp]
    public async Task SetUp()
    {
        await Page.GotoAsync("/", new() { WaitUntil = WaitUntilState.Load });
        await Page.WaitForSelectorAsync(Selectors.TextFields.Username, new() { State = WaitForSelectorState.Visible });
    }

    [TearDown]
    public async Task TearDown()
    {
        await Page.CloseAsync();
    }

    [TestFixture]
    public class LoginWithValidCredentials : LoginsTests
    {
        [Test]
        public async Task ShouldLoginWithValidCredentials()
        {
            await LoginHelper.LoginWithCredentials(Page, ValidLogins.ValidUsernameAndPassword);
            await Expect(Page).ToHaveURLAsync(new Regex(@"/inventory\.html$"));
            await Expect(Page.Locator("[data-test=\"inventory-item-sauce-labs-backpack-img\"]"))
                .ToBeVisibleAsync();
        }
    }

    [TestFixture]
    public class LoginWithInvalidCredentials : LoginsTests
    {
        [Test]
        public async Task ShouldNotLoginWithInvalidCredentials()
        {
            await LoginHelper.LoginWithCredentials(Page, InvalidLogins.InvalidUsernameAndPassword);
            await Expect(Page.Locator("[data-test=\"error\"]"))
                .ToHaveTextAsync(InvalidLogins.InvalidUsernameAndPassword.ErrorMessage);
        }

        [Test]
        public async Task ShouldNotLoginWithLockedCredentials()
        {
            await LoginHelper.LoginWithCredentials(Page, InvalidLogins.LockedUsernameAndPassword);
            await Expect(Page.Locator("[data-test=\"error\"]"))
                .ToHaveTextAsync(InvalidLogins.LockedUsernameAndPassword.ErrorMessage);
        }
    }

    [TestFixture]
    public class LoginWithProblemUsers : LoginsTests
    {
        [Test]
        [Ignore("Should login with problem user but images are not loading correctly")]
        public async Task ShouldLoginWithProblemUserButImagesAreNotLoadingCorrectly()
        {
            await LoginHelper.LoginWithCredentials(Page, ProblemLogins.ProblemUser);
            await Expect(Page).ToHaveURLAsync(new Regex(@"/inventory\.html$"));
            await Expect(Page.Locator("[data-test=\"inventory-item-sauce-labs-backpack-img\"]"))
                .ToBeVisibleAsync();
        }

        [Test]
        [Category("Slow")]
        public async Task ShouldLoginWithPerfGlitchUserButLoginIsSlow()
        {
            await LoginHelper.LoginWithCredentials(Page, ProblemLogins.PerfGlitchUser);
            await Expect(Page).ToHaveURLAsync(new Regex(@"/inventory\.html$"));
        }
    }
}
