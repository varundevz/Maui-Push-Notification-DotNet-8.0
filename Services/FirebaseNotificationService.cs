using Microsoft.Extensions.Logging;
#if IOS
using Foundation;
using Firebase.CloudMessaging;
#endif

namespace Maui_App_Notification.Services;

public class FirebaseNotificationService : IFirebaseNotificationService
{
    private readonly ILogger<FirebaseNotificationService>? _logger;
    private string? _fcmToken;

    public FirebaseNotificationService(ILogger<FirebaseNotificationService>? logger = null)
    {
        _logger = logger;
    }

    public event EventHandler<string>? TokenReceived;
    public event EventHandler<Dictionary<string, object>>? NotificationReceived;

    public void Initialize()
    {
        _logger?.LogInformation("Firebase Notification Service initialized");
    }

    public Task<string?> GetTokenAsync()
    {
#if IOS
        // Try to get from Messaging first (most up-to-date)
        try
        {
            var token = Messaging.SharedInstance?.FcmToken;
            if (!string.IsNullOrEmpty(token))
            {
                // Store it for future use
                NSUserDefaults.StandardUserDefaults.SetString(token, "FCMToken");
                NSUserDefaults.StandardUserDefaults.Synchronize();
                _fcmToken = token;
                return Task.FromResult<string?>(token);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting token from Messaging: {ex.Message}");
        }
        
        // Get token from NSUserDefaults (stored by AppDelegate - may be simulated token)
        var storedToken = NSUserDefaults.StandardUserDefaults.StringForKey("FCMToken");
        if (!string.IsNullOrEmpty(storedToken))
        {
            _fcmToken = storedToken;
            return Task.FromResult<string?>(storedToken);
        }
        
        // Return cached token if available
        if (!string.IsNullOrEmpty(_fcmToken))
        {
            return Task.FromResult<string?>(_fcmToken);
        }
#endif
        return Task.FromResult<string?>(_fcmToken);
    }

    public void OnTokenReceived(string token)
    {
        _fcmToken = token;
        _logger?.LogInformation($"FCM Token received: {token}");
        TokenReceived?.Invoke(this, token);
    }

    public void OnNotificationReceived(Dictionary<string, object> data)
    {
        _logger?.LogInformation($"Notification received with data: {string.Join(", ", data.Select(kvp => $"{kvp.Key}={kvp.Value}"))}");
        NotificationReceived?.Invoke(this, data);
    }
}

