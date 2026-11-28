using System.Text.Json;

namespace AutomationExercise;

public static class Configuration
{
    private static readonly Lazy<IReadOnlyDictionary<string, string>> Settings = new(LoadSettings);

    public static string BaseUrl =>
        Environment.GetEnvironmentVariable("BASE_URL")
        ?? GetSetting("BaseUrl")
        ?? "https://automationexercise.com";

    public static string ApiBaseUrl =>
        Environment.GetEnvironmentVariable("API_BASE_URL")
        ?? GetSetting("ApiBaseUrl")
        ?? "https://automationexercise.com/api";

    private static string? GetSetting(string name) =>
        Settings.Value.TryGetValue(name, out var value) ? value : null;

    private static IReadOnlyDictionary<string, string> LoadSettings()
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "appsettings.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json")
        };

        var path = candidates.FirstOrDefault(File.Exists);
        if (path is null)
            return new Dictionary<string, string>();

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var property in document.RootElement.EnumerateObject())
            {
                if (property.Value.ValueKind == JsonValueKind.String)
                    result[property.Name] = property.Value.GetString() ?? string.Empty;
            }

            return result;
        }
        catch (JsonException)
        {
            return new Dictionary<string, string>();
        }
    }
}
