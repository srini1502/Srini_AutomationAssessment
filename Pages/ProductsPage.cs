using Microsoft.Playwright;

namespace AutomationExercise.Pages;

public sealed class ProductsPage : BasePage
{
    public ProductsPage(IPage page) : base(page) { }

    public async Task SearchAsync(string productName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productName);

        var searchField = Page.Locator("#search_product");
        var searchIcon = Page.Locator("#submit_search");

        await searchField.FillAsync(productName);
        await searchIcon.HoverAsync();
        await searchIcon.ClickAsync();

        await ExpectVisibleAsync(Page.GetByRole(AriaRole.Heading, new() { Name = "Searched Products", Exact = false }));
    }

    public async Task AddFirstResultToCartAsync(string productName)
    {
        var escapedProductName = System.Text.RegularExpressions.Regex.Escape(productName);
        var productCard = Page.Locator(".product-image-wrapper")
            .Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex(escapedProductName, System.Text.RegularExpressions.RegexOptions.IgnoreCase) })
            .First;
        await productCard.ScrollIntoViewIfNeededAsync();
        await productCard.HoverAsync();
        await productCard.Locator(".product-overlay a.add-to-cart").ClickAsync();

        await Page.GetByRole(AriaRole.Link, new() { Name = "View Cart", Exact = false }).ClickAsync();
    }
}
