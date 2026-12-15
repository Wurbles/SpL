using JetBrains.Annotations;
using Robust.Client.UserInterface.Controllers;

namespace Content.Client._KB.UI;

[UsedImplicitly]
public sealed class ChatImportController : UIController
{
    private ChatImportWindow _chatImportWindow = default!;
    public void OpenChatImportWindow(string log)
    {
        _chatImportWindow = new ChatImportWindow(log);
        _chatImportWindow.OpenCentered();
    }
}
