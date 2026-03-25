using System.Text.Json;
using System.Text.Json.Serialization;
using DvKit.Models;

namespace DvKit.Services;

public class RegistryService
{
    public const string DefaultRegistryUrl =
        "https://raw.githubusercontent.com/myflame007/dvkit/main/registry/registry.json";

    public const string DefaultBaseUrl =
        "https://raw.githubusercontent.com/myflame007/dvkit/main/registry/helpers/";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _http;

    public RegistryService(HttpClient http)
    {
        _http = http;
    }

    public async Task<RegistryModel> FetchAsync(string registryUrl = DefaultRegistryUrl)
    {
        try
        {
            var json = await _http.GetStringAsync(registryUrl);
            return JsonSerializer.Deserialize<RegistryModel>(json, JsonOptions)
                   ?? throw new InvalidOperationException("Registry is empty.");
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException(
                $"Could not fetch registry from {registryUrl}: {ex.Message}", ex);
        }
    }

    public HelperEntry? Find(RegistryModel registry, string name)
        => registry.Helpers.FirstOrDefault(h =>
            h.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Resolves all entries that need to be installed including transitive dependencies,
    /// in dependency-first order.
    /// </summary>
    public List<HelperEntry> ResolveDependencies(RegistryModel registry, string name)
    {
        var result = new List<HelperEntry>();
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        Resolve(registry, name, result, visited);
        return result;
    }

    private void Resolve(
        RegistryModel registry,
        string name,
        List<HelperEntry> result,
        HashSet<string> visited)
    {
        if (!visited.Add(name))
            return;

        var entry = Find(registry, name)
                    ?? throw new InvalidOperationException($"Helper '{name}' not found in registry.");

        foreach (var dep in entry.Dependencies)
            Resolve(registry, dep, result, visited);

        result.Add(entry);
    }
}
