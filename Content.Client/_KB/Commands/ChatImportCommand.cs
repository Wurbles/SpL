using System.IO;
using System.Text;
using Content.Client._KB.UI;
using Content.Shared.Administration;
using Robust.Client.UserInterface;
using Robust.Shared.Console;

namespace Content.Server._KB.Commands;

/// <summary>
/// a
/// </summary>
[AnyCommand]
public sealed class ImportChatCommand : LocalizedCommands
{
    [Dependency] private readonly ILogManager _logManager = default!;
    [Dependency] private readonly IFileDialogManager _dialogManager = default!;
    [Dependency] private readonly IUserInterfaceManager _userInterfaceManager = default!;

    private bool _currentlyExportingLogs = false;
    private ISawmill _sawmill = default!;
    public override string Command => "loadchatlog";
    public override string Description => "Load chat and stuff, this is a work in progress and I'll write a better description later";

    public override async void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (_currentlyExportingLogs)
            return;

        _currentlyExportingLogs = true;

        var file = await _dialogManager.OpenFile(access: FileAccess.Read);

        if (file == null)
        {
            _currentlyExportingLogs = false;
            return;
        }
        _sawmill = _logManager.GetSawmill("SpL");

        var export = new StringBuilder();
        var reader = new StreamReader(file);
        var text = await reader.ReadToEndAsync();
        var listbase = text.Split('\n');
        var listsorted = new StringBuilder();
        for (var i = 0; i < listbase.Length - 1; i++)
        {
            var line = listbase[i];
            line = line.Replace("\\n", "\n");
            if (i % 2 == 0)
            {
                var ok = new List<string>(line.Split(':'));
                string col = "D3D3D3";
                switch (ok[1])
                {
                    case "Server":
                        col = "FFA500";
                        break;
                    case "Admin":
                    case "AdminAlert":
                        col = "FF0000";
                        break;
                    case "AdminChat":
                        col = "FF69B4";
                        break;
                    case "Dead":
                        col = "9370DB";
                        break;
                    case "LOOC":
                        col = "48D1CC";
                        break;
                    case "OOC":
                        col = "87CEFA";
                        break;
                    default:
                        break;
                }
                listsorted.Append($"[color=#{col}]");
            }
            else
            {
                listsorted.Append($"{line}[/color]\n");
            }
        }
        string newtext = listsorted.ToString();
        _userInterfaceManager.GetUIController<ChatImportController>().OpenChatImportWindow(newtext);
    }
}