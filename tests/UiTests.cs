using System.Runtime.InteropServices;
using Microsoft.Playwright;
using NUnit.Framework;
using Allure.NUnit;
using Allure.Net.Commons;
using Allure.Net.Commons.Attributes;
using AutomationExercise.Pages;

namespace AutomationExercise.Tests;

[TestFixture]
[AllureNUnit]
[AllureFeature("UI Automation")]
public sealed class UiTests
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IPage _page = null!;

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [SetUp]
    public async Task SetUp()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new()
        {
            Channel = "msedge",
            Headless = false,
            SlowMo = 500,
            Args = new[]
            {
                "--start-maximized",
                "--window-position=0,0",
                "--window-size=1920,1080"
            }
        });
        _page = await _browser.NewPageAsync(new()
        {
            ViewportSize = null
        });

        _page.SetDefaultTimeout(30000);
        _page.SetDefaultNavigationTimeout(60000);
        MaximizeBrowserWindow();

        _page.Dialog += async (_, dialog) =>
        {
            if (dialog.Type == DialogType.Alert)
                await dialog.AcceptAsync();
            else
                await dialog.DismissAsync();
        };
    }

    [TearDown]
    public async Task TearDown()
    {
        try
        {
            if (_page is not null && !_page.IsClosed)
            {
                var result = TestContext.CurrentContext.Result.Outcome.Status;
                var status = result == NUnit.Framework.Interfaces.TestStatus.Passed ? "passed" : "failed";
                await CaptureScreenshotAsync(status);
            }
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"Screenshot capture failed: {ex.Message}");
        }
        finally
        {
            if (_page is not null && !_page.IsClosed)
                await _page.CloseAsync();

            if (_browser is not null)
                await _browser.CloseAsync();

            _playwright?.Dispose();
        }
    }

    public static IEnumerable<TestCaseData> ProductCases()
    {
        var productName = Environment.GetEnvironmentVariable("PRODUCT_NAME");
        if (string.IsNullOrWhiteSpace(productName))
            productName = "Blue Top";

        yield return new TestCaseData(productName.Trim()).SetName($"SearchAndAddProductToCart(\"{productName.Trim()}\")");
    }

    [TestCaseSource(nameof(ProductCases))]
    [AllureStory("Search and cart")]
    [AllureSeverity(SeverityLevel.critical)]
    public async Task SearchAndAddProductToCart(string productName)
    {
        var home = new HomePage(_page);
        await home.OpenAsync();
        await home.OpenProductsAsync();

        var products = new ProductsPage(_page);
        await products.SearchAsync(productName);
        await products.AddFirstResultToCartAsync(productName);

        var cart = new CartPage(_page);
        await cart.AssertCartContentsAsync(productName);

        AllureApi.Step($"Validation passed: Product '{productName}' is present in the cart.", () => { });
        AllureApi.Step("Validation passed: Exactly one matching cart row is displayed.", () => { });
        AllureApi.Step("Validation passed: Cart quantity, unit price, and line total are displayed.", () => { });

        TestContext.Progress.WriteLine($"VALIDATION PASSED: Product '{productName}' is present in the cart.");
        TestContext.Progress.WriteLine("VALIDATION PASSED: Exactly one matching cart row is displayed.");
        TestContext.Progress.WriteLine("VALIDATION PASSED: Cart quantity, unit price, and line total are displayed.");
    }

    private static void MaximizeBrowserWindow()
    {
        if (!OperatingSystem.IsWindows())
            return;

        var windowHandle = GetForegroundWindow();
        if (windowHandle != IntPtr.Zero)
        {
            const int SwMaximize = 3;
            ShowWindow(windowHandle, SwMaximize);
        }
    }

    private async Task CaptureScreenshotAsync(string status)
    {
        var projectDirectory = FindProjectDirectory();
        var screenshotDirectory = Path.Combine(projectDirectory, "Screenshots");
        Directory.CreateDirectory(screenshotDirectory);

        var testName = TestContext.CurrentContext.Test.Name
            .Replace(' ', '-')
            .Replace('"', '-');

        var fileName = $"{testName}-{status}-{DateTime.Now:yyyyMMdd-HHmmss}.png";
        var screenshotPath = Path.Combine(screenshotDirectory, fileName);

        await _page.ScreenshotAsync(new()
        {
            Path = screenshotPath,
            FullPage = true
        });

        TestContext.AddTestAttachment(screenshotPath, $"{status} UI screenshot");
        AllureApi.AddAttachment($"{status} UI screenshot", "image/png", screenshotPath);
        TestContext.Progress.WriteLine($"Screenshot saved: {screenshotPath}");
    }

    private static string FindProjectDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (directory.GetFiles("*.csproj").Length > 0)
                return directory.FullName;

            directory = directory.Parent;
        }

        return Directory.GetCurrentDirectory();
    }
}
