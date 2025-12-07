using Foundation;
using UserNotifications;

namespace Maui_App_Notification.Platforms.iOS.Services;

public static class LocalNotificationService
{
	public static async Task SendLocalNotificationAsync(string title, string body, Dictionary<string, string>? data = null)
	{
		try
		{
			var content = new UNMutableNotificationContent
			{
				Title = title,
				Body = body,
				Sound = UNNotificationSound.Default
			};

			// Add custom data if provided
			if (data != null)
			{
				var userInfo = new NSMutableDictionary();
				foreach (var item in data)
				{
					userInfo[new NSString(item.Key)] = new NSString(item.Value);
				}
				content.UserInfo = userInfo;
			}

			// Create trigger (immediate)
			var trigger = UNTimeIntervalNotificationTrigger.CreateTrigger(0.1, false);

			// Create request
			var request = UNNotificationRequest.FromIdentifier(
				Guid.NewGuid().ToString(),
				content,
				trigger);

			// Schedule notification
			await UNUserNotificationCenter.Current.AddNotificationRequestAsync(request);
			
			System.Diagnostics.Debug.WriteLine($"✅ Local notification sent: {title} - {body}");
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"❌ Error sending local notification: {ex.Message}");
		}
	}
}

