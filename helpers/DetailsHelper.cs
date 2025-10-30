using Microsoft.Playwright;
using QaTaskCSharp.Support;

namespace QaTaskCSharp.Helpers;

public record CheckoutDetails(string FirstName, string SecondName, string PostCode);

public static class DetailsHelper
{
    /// <summary>
    /// Helper method to fill checkout form details
    /// </summary>
    /// <param name="page">Playwright page object</param>
    /// <param name="details">Object containing firstName, secondName, and postCode</param>
    public static async Task FillDetailsAsync(IPage page, CheckoutDetails details)
    {
        await page.FillAsync(Selectors.TextFields.FirstName, details.FirstName);
        await page.FillAsync(Selectors.TextFields.LastName, details.SecondName);
        await page.FillAsync(Selectors.TextFields.PostCode, details.PostCode);
    }
}
