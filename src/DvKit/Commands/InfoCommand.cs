using System.CommandLine;
using DvKit.Services;

namespace DvKit.Commands;

public static class InfoCommand
{
    public static Command Create()
    {
        var nameArg = new Argument<string>("name", "Helper name");

        var registryOption = new Option<string?>(
            "--registry",
            "Custom registry URL (overrides default)");

        var cmd = new Command("info", "Show details about a helper")
        {
            nameArg,
            registryOption
        };

        cmd.SetHandler(async (string name, string? registry) =>
        {
            using var http = new HttpClient();
            var service = new RegistryService(http);

            try
            {
                var model = await service.FetchAsync(registry ?? RegistryService.DefaultRegistryUrl);
                var entry = service.Find(model, name);

                if (entry is null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Error.WriteLine($"Helper '{name}' not found.");
                    Console.ResetColor();
                    Environment.Exit(1);
                    return;
                }

                Label("Name:        "); Console.WriteLine(entry.Name);
                Label("Category:    "); Console.WriteLine(entry.Category);
                Label("Description: "); Console.WriteLine(entry.Description);
                Label("File:        "); Console.WriteLine(entry.File);
                Label("Namespace:   "); Console.WriteLine(entry.DefaultNamespace);

                if (entry.Dependencies.Count > 0)
                {
                    Label("Depends on:  ");
                    Console.WriteLine(string.Join(", ", entry.Dependencies));
                }

                if (entry.Nuget.Count > 0)
                {
                    Label("NuGet:       ");
                    foreach (var pkg in entry.Nuget)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"  dotnet add package {pkg}");
                        Console.ResetColor();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Error.WriteLine($"Error: {ex.Message}");
                Console.ResetColor();
                Environment.Exit(1);
            }
        }, nameArg, registryOption);

        return cmd;
    }

    private static void Label(string text)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write(text);
        Console.ResetColor();
    }
}
