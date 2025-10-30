using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Text.RegularExpressions;
using NUnit.Framework;
using QaTaskCSharp.Helpers;
using QaTaskCSharp.Support;

namespace QaTaskCSharp.Tests;

[TestFixture]
public class HappyPathTests : BaseUiTest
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

    [Test]
    public async Task ShouldLoginAndPurchaseItems()
    {
        await LoginHelper.LoginWithCredentials(Page, ValidLogins.ValidUsernameAndPassword);
        await Expect(Page).ToHaveURLAsync(new Regex(@"/inventory\.html$"));

        await Page.Locator(Selectors.Buttons.AddBackpackToCart).ClickAsync();
        await Page.Locator(Selectors.Buttons.AddBikeLightToCart).ClickAsync();
        await Page.Locator(Selectors.Buttons.AddOnesieToCart).ClickAsync();

        await Expect(Page.Locator(Selectors.Containers.ShoppingCartBadge))
            .ToHaveTextAsync("3");

        await Page.Locator(Selectors.Links.ShoppingCart).ClickAsync();

        await Page.Locator(Selectors.Buttons.Checkout).ClickAsync();

        var details = new CheckoutDetails("John", "Doe", "12345");
        await DetailsHelper.FillDetailsAsync(Page, details);

        await Page.Locator(Selectors.Buttons.Continue).ClickAsync();
        await Page.Locator(Selectors.Buttons.Finish).ClickAsync();

        await Expect(Page.Locator(Selectors.Containers.CheckoutComplete))
            .ToHaveTextAsync("Thank you for your order!");
    }
}
