using System.CommandLine;
using DvKit.Services;

namespace DvKit.Commands;

public static class AddCommand
{
    public static Command Create()
    {
        var nameArg = new Argument<string>("name", "Helper name");

        var namespaceOption = new Option<string?>(
            new[] { "--namespace", "-n" },
            "Target namespace to use in the copied file");

        var outputOption = new Option<string>(
            new[] { "--output", "-o" },
            () => ".",
            "Output directory (default: current directory)");

        var registryOption = new Option<string?>(
            "--registry",
            "Custom registry URL (overrides default)");

        var dryRunOption = new Option<bool>(
            "--dry-run",
            "Show what would be installed without writing any files");

        var cmd = new Command("add", "Add a helper to your project")
        {
            nameArg,
            namespaceOption,
            outputOption,
            registryOption,
            dryRunOption
        };

        cmd.SetHandler(async (
            string name,
            string? ns,
            string output,
            string? registry,
            bool dryRun) =>
        {
            using var http = new HttpClient();
            var registryService = new RegistryService(http);
            var installService = new InstallService(http);

            var registryUrl = registry ?? RegistryService.DefaultRegistryUrl;
            var baseUrl = string.IsNullOrWhiteSpace(registry)
                ? RegistryService.DefaultBaseUrl
                : registryUrl[..registryUrl.LastIndexOf('/')] + "/helpers/";

            try
            {
                var model = await registryService.FetchAsync(registryUrl);
                var toInstall = registryService.ResolveDependencies(model, name);

                if (dryRun)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("Dry run – no files will be written.\n");
                    Console.ResetColor();
                }

                var allNuget = new List<string>();

                foreach (var entry in toInstall)
                {
                    var isDependency = !entry.Name.Equals(name, StringComparison.OrdinalIgnoreCase);

                    if (isDependency)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("  dependency  ");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("  add         ");
                    }

                    Console.ResetColor();
                    Console.Write(entry.Name.PadRight(32));

                    var result = await installService.InstallAsync(
                        entry, output, ns, baseUrl, dryRun);

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine(result.TargetFile);
                    Console.ResetColor();

                    allNuget.AddRange(entry.Nuget);
                }

                var uniqueNuget = allNuget.Distinct().ToList();
                if (uniqueNuget.Count > 0)
                {
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.DarkCyan;
                    Console.WriteLine("  Required NuGet packages:");
                    Console.ResetColor();
                    foreach (var pkg in uniqueNuget)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"    dotnet add package {pkg}");
                        Console.ResetColor();
                    }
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
        }, nameArg, namespaceOption, outputOption, registryOption, dryRunOption);

        return cmd;
    }
}
