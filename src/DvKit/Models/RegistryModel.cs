namespace DvKit.Models;

public class RegistryModel
{
    public string Version { get; set; } = string.Empty;
    public List<HelperEntry> Helpers { get; set; } = new();
}
