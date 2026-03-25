using System.CommandLine;
using DvKit.Commands;

var root = new RootCommand("dvkit – manage and add Dataverse helpers to your project")
{
    ListCommand.Create(),
    InfoCommand.Create(),
    AddCommand.Create()
};

return await root.InvokeAsync(args);
