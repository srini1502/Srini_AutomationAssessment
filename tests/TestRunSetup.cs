using System.Text.Json;
using System.Text.Json.Nodes;
using NUnit.Framework;

namespace AutomationExercise.Tests;

[SetUpFixture]
public sealed class TestRunSetup
{
    [OneTimeSetUp]
    public void CleanTestArtifacts()
    {
        var projectDirectory = FindProjectDirectory();

        foreach (var relativePath in new[]
        {
            "TestResults",
            "Screenshots",
            "allure-results",
            "allure-report",
            "test-results",
            "playwright-report",
            "blob-report"
        })
        {
            var path = Path.Combine(projectDirectory, relativePath);
            if (Directory.Exists(path))
                Directory.Delete(path, recursive: true);

            TestContext.Progress.WriteLine($"Cleaned test artifacts: {path}");
        }
    }

    [OneTimeTearDown]
    public void RemoveFailedTestStackTraces()
    {
        var projectDirectory = FindProjectDirectory();
        var allureResultsDirectory = Path.Combine(projectDirectory, "allure-results");

        if (!Directory.Exists(allureResultsDirectory))
            return;

        foreach (var resultFile in Directory.GetFiles(allureResultsDirectory, "*-result.json"))
        {
            var root = JsonNode.Parse(File.ReadAllText(resultFile))?.AsObject();
            if (root is null)
                continue;

            var status = root["status"]?.GetValue<string>();
            var isFailure = status is not null
                && (status.Equals("failed", StringComparison.OrdinalIgnoreCase)
                    || status.Equals("broken", StringComparison.OrdinalIgnoreCase));
            if (!isFailure)
                continue;

            var statusDetails = root["statusDetails"]?.AsObject();
            if (statusDetails is not null)
            {
                statusDetails.Remove("trace");

                var originalMessage = statusDetails["message"]?.GetValue<string>() ?? string.Empty;
                statusDetails["message"] = BuildSafeFailureMessage(originalMessage);
            }

            File.WriteAllText(resultFile, root.ToJsonString(new JsonSerializerOptions
            {
                WriteIndented = false
            }));
        }

        TestContext.Progress.WriteLine("Removed failed-test stack traces from Allure result JSON.");
    }

    private static string BuildSafeFailureMessage(string message)
    {
        if (message.Contains("Expected: OK", StringComparison.OrdinalIgnoreCase)
            && message.Contains("But was:  0", StringComparison.OrdinalIgnoreCase))
            return "Expected HTTP 200 OK, but no HTTP response was received (status 0).";

        if (message.Contains("ERR_CONNECTION_RESET", StringComparison.OrdinalIgnoreCase)
            || message.Contains("net::ERR", StringComparison.OrdinalIgnoreCase))
            return "The browser could not connect to the website (network connection reset).";

        if (message.Contains("Expected:", StringComparison.OrdinalIgnoreCase)
            && message.Contains("But was:", StringComparison.OrdinalIgnoreCase))
            return "A test assertion failed because the actual result did not match the expected result.";

        return "The test failed during execution or validation.";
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
