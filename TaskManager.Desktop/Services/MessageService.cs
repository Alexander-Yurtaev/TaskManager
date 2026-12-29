using System;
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
        await ShowMessageAsync(Icon.Info, title, message);
    }

    public async Task ShowWarningAsync(string message)
    {
        await ShowMessageAsync(Icon.Warning, "Внимание!", message);
    }

    public async Task ShowErrorAsync(string title, Exception ex)
    {
        var message = ex.GetBaseException().Message;
        await ShowMessageAsync(Icon.Error, title, message);
    }

    public async Task<ButtonResult> ShowConfirmDialog(string title, string message, ButtonEnum buttons, Icon icon)
    {
        var box = MessageBoxManager
            .GetMessageBoxStandard(
            title,
            message,
            buttons,
            icon);

        var owner = GetMainWindow();
        if (owner != null)
        {
            return await box.ShowWindowDialogAsync(owner);
        }
        else
        {
            return await box.ShowWindowAsync();
        }
    }

    #endregion Implementation of IMessageService

    #region Private Methods

    private async Task ShowMessageAsync(Icon icon, string title, string message)
    {
        var box = MessageBoxManager.GetMessageBoxStandard(
            title,
            message,
            ButtonEnum.Ok,
            icon);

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