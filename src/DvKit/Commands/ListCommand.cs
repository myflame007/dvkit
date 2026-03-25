using System.CommandLine;
using DvKit.Services;

namespace DvKit.Commands;

public static class ListCommand
{
    public static Command Create()
    {
        var registryOption = new Option<string?>(
            "--registry",
            "Custom registry URL (overrides default)");

        var categoryOption = new Option<string?>(
            "--category",
            "Filter by category");

        var cmd = new Command("list", "List all available helpers")
        {
            registryOption,
            categoryOption
        };

        cmd.SetHandler(async (string? registry, string? category) =>
        {
            using var http = new HttpClient();
            var service = new RegistryService(http);

            try
            {
                var model = await service.FetchAsync(registry ?? RegistryService.DefaultRegistryUrl);

                var helpers = model.Helpers.AsEnumerable();
                if (!string.IsNullOrWhiteSpace(category))
                    helpers = helpers.Where(h => h.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

                var list = helpers.OrderBy(h => h.Category).ThenBy(h => h.Name).ToList();

                if (list.Count == 0)
                {
                    Console.WriteLine("No helpers found.");
                    return;
                }

                var currentCategory = string.Empty;
                foreach (var h in list)
                {
                    if (h.Category != currentCategory)
                    {
                        currentCategory = h.Category;
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine($"\n  {currentCategory}");
                        Console.ResetColor();
                    }

                    Console.Write("    ");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(h.Name.PadRight(32));
                    Console.ResetColor();
                    Console.WriteLine(h.Description);
                }

                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Error.WriteLine($"Error: {ex.Message}");
                Console.ResetColor();
                Environment.Exit(1);
            }
        }, registryOption, categoryOption);

        return cmd;
    }
}
