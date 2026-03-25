namespace DvKit.Models;

public class HelperEntry
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string File { get; set; } = string.Empty;
    public string DefaultNamespace { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public List<string> Dependencies { get; set; } = new();
    public List<string> Nuget { get; set; } = new();
}
