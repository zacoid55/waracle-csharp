using Microsoft.Playwright;
using QaTaskCSharp.Support;

namespace QaTaskCSharp.Helpers;

public static class LoginHelper
{
    /// <summary>
    /// Helper method to perform login with provided credentials
    /// </summary>
    /// <param name="page">Playwright page object</param>
    /// <param name="credential">Credential object containing username and password</param>
    public static async Task LoginWithCredentials(IPage page, ICredential credential)
    {
        await page.FillAsync(Selectors.TextFields.Username, credential.Username);
        await page.FillAsync(Selectors.TextFields.Password, credential.Password);
        await page.ClickAsync(Selectors.Buttons.Login);
    }
}
