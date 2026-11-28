using Microsoft.Playwright;

namespace AutomationExercise.Pages;

public sealed class HomePage : BasePage
{
    public HomePage(IPage page) : base(page) { }

    public async Task OpenAsync()
    {
        await Page.GotoAsync(Configuration.BaseUrl, new() { WaitUntil = WaitUntilState.DOMContentLoaded });
        
        await CloseConsentAsync();
    }

    public async Task OpenProductsAsync()
    {
        await Page.GetByRole(AriaRole.Link, new() { Name = "Products", Exact = false }).ClickAsync();
        await ExpectVisibleAsync(Page.GetByRole(AriaRole.Heading, new() { Name = "All Products", Exact = false }));
    }
}
