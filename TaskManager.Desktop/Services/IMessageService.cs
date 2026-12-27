using MsBox.Avalonia.Enums;
using System.Threading.Tasks;

namespace TaskManager.Desktop.Services;

public interface IMessageService
{
    Task ShowInfoAsync(string title, string message);
    Task ShowErrorAsync(string title, string message);

    Task<ButtonResult> ShowConfirmDialog(string title, string message, ButtonEnum buttons, Icon icon);
}