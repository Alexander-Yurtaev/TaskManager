using System.Threading.Tasks;

namespace TaskManager.Desktop.Services;

public interface IMessageService
{
    Task ShowInfoAsync(string title, string message);
}