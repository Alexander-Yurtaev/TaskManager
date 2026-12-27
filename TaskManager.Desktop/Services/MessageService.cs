using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System.Threading.Tasks;

namespace TaskManager.Desktop.Services;

public class MessageService : IMessageService
{
    #region Implementation of IMessageService

    public async Task ShowInfoAsync(string title, string message)
    {
        var box = MessageBoxManager.GetMessageBoxStandard(
            title,
            message,
            ButtonEnum.Ok,
            Icon.Info);

        var owner = GetMainWindow();
        if (owner != null)
        {
            await box.ShowWindowDialogAsync(owner);
        }
        else
        {
            await box.ShowWindowAsync();
        }
    }

    #endregion Implementation of IMessageService

    #region Private Methods

    private Window? GetMainWindow()
    {
        var app = Application.Current;
        if (app?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            return desktop.MainWindow;
        }

        return null;
    }

    #endregion Private Methods
}