using System.Net;
using System.Text.Json;
using NUnit.Framework;
using Allure.NUnit;
using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using AutomationExercise.Api;

namespace AutomationExercise.Tests;

[TestFixture]
[AllureNUnit]
[AllureFeature("API Automation")]
public sealed class ApiTests
{
    private ProductApiClient _client = null!;

    [SetUp]
    public void SetUp() => _client = new ProductApiClient();

    [Test]
    [AllureStory("Product catalog")]
    [AllureSeverity(SeverityLevel.normal)]
    public async Task GetProductListReturnsProducts()
    {
        var response = await _client.GetProductsAsync();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(response.Content, Is.Not.Null.And.Not.Empty);

        using var json = JsonDocument.Parse(response.Content!);
        Assert.That(json.RootElement.GetProperty("products").GetArrayLength(), Is.GreaterThan(0));
    }

    public static IEnumerable<TestCaseData> ProductCases()
    {
        var productName = Environment.GetEnvironmentVariable("PRODUCT_NAME");
        if (string.IsNullOrWhiteSpace(productName))
            productName = "Blue Top";

        yield return new TestCaseData(productName.Trim()).SetName($"SearchProductReturnsMatchingProducts(\"{productName.Trim()}\")");
    }

    [TestCaseSource(nameof(ProductCases))]
    [AllureStory("Product search")]
    [AllureSeverity(SeverityLevel.normal)]
    public async Task SearchProductReturnsMatchingProducts(string searchTerm)
    {
        var response = await _client.SearchProductAsync(searchTerm);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        using var json = JsonDocument.Parse(response.Content!);
        var products = json.RootElement.GetProperty("products");
        Assert.That(products.GetArrayLength(), Is.GreaterThan(0));
        Assert.That(products[0].GetProperty("name").GetString(), Does.Contain(searchTerm));
    }

    [Test]
    [AllureStory("Search validation")]
    [AllureSeverity(SeverityLevel.minor)]
    public async Task SearchProductWithMissingParameterReturnsNegativeResponse()
    {
        var response = await _client.SearchProductAsync("Automation");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(response.Content, Does.Contain("Bad request").Or.Contain("parameter"));
    }
}
