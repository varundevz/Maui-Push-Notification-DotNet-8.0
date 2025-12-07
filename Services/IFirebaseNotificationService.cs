namespace Maui_App_Notification.Services;

public interface IFirebaseNotificationService
{
    Task<string?> GetTokenAsync();
    void Initialize();
    void OnTokenReceived(string token);
    void OnNotificationReceived(Dictionary<string, object> data);
    event EventHandler<string>? TokenReceived;
    event EventHandler<Dictionary<string, object>>? NotificationReceived;
}

