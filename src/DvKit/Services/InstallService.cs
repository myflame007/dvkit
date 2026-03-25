using DvKit.Models;

namespace DvKit.Services;

public class InstallService
{
    private readonly HttpClient _http;

    public InstallService(HttpClient http)
    {
        _http = http;
    }

    public async Task<InstallResult> InstallAsync(
        HelperEntry entry,
        string outputDir,
        string? targetNamespace,
        string baseUrl = RegistryService.DefaultBaseUrl,
        bool dryRun = false)
    {
        var fileUrl = $"{baseUrl.TrimEnd('/')}/{entry.File}";
        string source;

        try
        {
            source = await _http.GetStringAsync(fileUrl);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException(
                $"Could not download '{entry.File}' from {fileUrl}: {ex.Message}", ex);
        }

        if (!string.IsNullOrWhiteSpace(targetNamespace)
            && !string.IsNullOrWhiteSpace(entry.DefaultNamespace))
        {
            source = source.Replace(
                $"namespace {entry.DefaultNamespace}",
                $"namespace {targetNamespace}");
        }

        var targetFile = Path.Combine(outputDir, entry.File);

        if (!dryRun)
        {
            Directory.CreateDirectory(outputDir);
            await File.WriteAllTextAsync(targetFile, source);
        }

        return new InstallResult(entry.Name, targetFile, entry.Nuget, dryRun);
    }
}

public record InstallResult(
    string Name,
    string TargetFile,
    List<string> NugetPackages,
    bool DryRun);
