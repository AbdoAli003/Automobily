namespace Automobily.WebApi.WasmClient.Services;

public class NotificationService
{
    public event Action<string>? OnShow;

    public void ShowSuccess(string message)
    {
        OnShow?.Invoke(message);
    }
}
