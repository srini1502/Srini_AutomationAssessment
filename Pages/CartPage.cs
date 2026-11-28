using Microsoft.Playwright;
using NUnit.Framework;

namespace AutomationExercise.Pages;

public sealed class CartPage : BasePage
{
    public CartPage(IPage page) : base(page) { }

    public async Task<ILocator> GetProductRowAsync(string productName)
    {
        var cartRow = Page.Locator("#cart_info_table tbody tr")
            .Filter(new() { HasText = productName });

        await ExpectVisibleAsync(cartRow);
        return cartRow.First;
    }

    public async Task AssertCartContentsAsync(string productName)
    {
        var escapedProductName = System.Text.RegularExpressions.Regex.Escape(productName);
        var matchingRows = Page.Locator("#cart_info_table tbody tr")
            .Filter(new() { HasTextRegex = new System.Text.RegularExpressions.Regex(escapedProductName, System.Text.RegularExpressions.RegexOptions.IgnoreCase) });

        Assert.Multiple(async () =>
        {
            Assert.That(await matchingRows.CountAsync(), Is.EqualTo(1),
                $"Expected exactly one cart row for '{productName}'.");

            await ExpectVisibleAsync(matchingRows.First);

            var rowText = await matchingRows.First.InnerTextAsync();
            Assert.That(rowText.ToLowerInvariant(), Does.Contain(productName.ToLowerInvariant()),
                $"The cart row must contain product name '{productName}' (case-insensitive).");

            var quantity = matchingRows.First.Locator(".cart_quantity").Locator("button, .disabled");
            Assert.That(await quantity.CountAsync(), Is.GreaterThan(0),
                "A quantity value must be displayed in the cart row.");

            var price = matchingRows.First.Locator(".cart_price");
            Assert.That(await price.InnerTextAsync(), Does.StartWith("Rs."),
                "The cart must display a valid product price.");

            var total = matchingRows.First.Locator(".cart_total");
            Assert.That(await total.InnerTextAsync(), Does.StartWith("Rs."),
                "The cart must display a valid line total.");
        });
    }
}
