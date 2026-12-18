using System.IO;
using System.Linq;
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

    private ISawmill _sawmill = default!;
    public override string Command => "loadchatlog";
    public override string Description => "Load chat and stuff, this is a work in progress and I'll write a better description later";

    public override async void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        var file = await _dialogManager.OpenFile(access: FileAccess.Read);

        if (file == null)
        {
            return;
        }
        _sawmill = _logManager.GetSawmill("SpL");

        var export = new StringBuilder();
        var reader = new StreamReader(file);
        var text = await reader.ReadToEndAsync();
        List<string> listbase = text.Split('\n').ToList();

        // (I had previously added separators between lines to help with separating out log segments by hand)
        listbase.RemoveAll(x => x is "\r");

        var listsorted = new StringBuilder();
        for (var i = 0; i < listbase.Count - 1; i++)
        {
            var line = listbase[i];
            line = line.Replace("\\n", "\n");
            if (i % 2 == 0)
            {
                var ok = new List<string>(line.Split(':'));
                string col = ok[1] switch
                {
                    "Server"        => "FFA500",
                    "Admin"         => "FF0000",
                    "AdminAlert"    => "FF0000",
                    "AdminChat"     => "FF69B4",
                    "Dead"          => "9370DB",
                    "LOOC"          => "48D1CC",
                    "OOC"           => "87CEFA",
                    _               => "D3D3D3"
                };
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