using Microsoft.Playwright;

namespace AutomationExercise.Pages;

public abstract class BasePage
{
    protected readonly IPage Page;

    protected BasePage(IPage page)
    {
        Page = page;
    }

    protected async Task ExpectVisibleAsync(ILocator locator)
    {
        await locator.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });
    }

    protected async Task CloseConsentAsync()
    {
        var buttons = Page.GetByRole(AriaRole.Button, new() { NameRegex = new("Accept|Consent|Agree|Allow", System.Text.RegularExpressions.RegexOptions.IgnoreCase) });
        try
        {
            if (await buttons.CountAsync() > 0)
                await buttons.First.ClickAsync(new() { Timeout = 3000 });
        }
        catch (TimeoutException)
        {
            // Consent banners are optional and can disappear before interaction.
        }
    }
}
