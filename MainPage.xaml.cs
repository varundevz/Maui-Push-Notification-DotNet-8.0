using Maui_App_Notification.Services;
using Microsoft.Extensions.DependencyInjection;
#if IOS
using Maui_App_Notification.Platforms.iOS.Services;
#endif

namespace Maui_App_Notification;

public partial class MainPage : ContentPage
{
	private readonly IFirebaseNotificationService? _firebaseService;
	int count = 0;

	public MainPage() : this(MauiProgram.Services?.GetService<IFirebaseNotificationService>())
	{
	}

	public MainPage(IFirebaseNotificationService? firebaseService)
	{
		InitializeComponent();
		_firebaseService = firebaseService;

		if (_firebaseService != null)
		{
			// Subscribe to token and notification events
			_firebaseService.TokenReceived += OnTokenReceived;
			_firebaseService.NotificationReceived += OnNotificationReceived;

			// Try to get existing token
			LoadToken();
			
			// Periodically check for token (in case it arrives later)
			Device.StartTimer(TimeSpan.FromSeconds(3), () =>
			{
				if (string.IsNullOrEmpty(TokenLabel.Text) || TokenLabel.Text.Contains("waiting") || TokenLabel.Text.Contains("will appear"))
				{
					LoadToken();
					return true; // Continue timer
				}
				return false; // Stop timer
			});
		}
		else
		{
			TokenStatusLabel.Text = "Firebase service not available";
			TokenLabel.Text = "Service initialization failed";
		}
	}

	private async void LoadToken()
	{
		if (_firebaseService == null) return;
		
		try
		{
			var token = await _firebaseService.GetTokenAsync();
			if (!string.IsNullOrEmpty(token))
			{
				UpdateTokenDisplay(token);
			}
			else
			{
				TokenStatusLabel.Text = "Waiting for token...";
				TokenLabel.Text = "Token will appear after Firebase initialization.\nNote: FCM tokens require APNs registration.\nPush notifications only work on physical devices.";
				TokenLabel.TextColor = Colors.Gray;
			}
		}
		catch (Exception ex)
		{
			TokenStatusLabel.Text = $"Error: {ex.Message}";
		}
	}

	private async void OnGetTokenClicked(object sender, EventArgs e)
	{
		if (_firebaseService == null)
		{
			TokenStatusLabel.Text = "Firebase service not available";
			return;
		}
		
		try
		{
			GetTokenBtn.IsEnabled = false;
			GetTokenBtn.Text = "Getting token...";
			TokenStatusLabel.Text = "Requesting token...";
			
			// Try to get token
			var token = await _firebaseService.GetTokenAsync();
			
			// If still no token, wait a bit and try again
			if (string.IsNullOrEmpty(token))
			{
				await Task.Delay(1000);
				token = await _firebaseService.GetTokenAsync();
			}
			
			if (!string.IsNullOrEmpty(token))
			{
				UpdateTokenDisplay(token);
			}
			else
			{
				// Try to generate simulated token for simulator
#if IOS
				await Task.Delay(500);
				token = await _firebaseService.GetTokenAsync();
				if (!string.IsNullOrEmpty(token))
				{
					UpdateTokenDisplay(token);
				}
				else
				{
					TokenStatusLabel.Text = "Token not available";
					TokenLabel.Text = "Firebase may not be initialized or APNs not registered.\nNote: Push notifications require a physical device.\nSimulator will use a simulated token.";
					TokenLabel.TextColor = Colors.Orange;
				}
#else
				TokenStatusLabel.Text = "Token not available";
				TokenLabel.Text = "Firebase may not be initialized or APNs not registered.\nNote: Push notifications require a physical device.";
				TokenLabel.TextColor = Colors.Orange;
#endif
			}
		}
		catch (Exception ex)
		{
			TokenStatusLabel.Text = $"Error: {ex.Message}";
			TokenLabel.Text = ex.ToString();
		}
		finally
		{
			GetTokenBtn.IsEnabled = true;
			GetTokenBtn.Text = "Get FCM Token";
		}
	}

	private void OnTokenReceived(object? sender, string token)
	{
		MainThread.BeginInvokeOnMainThread(() =>
		{
			UpdateTokenDisplay(token);
		});
	}

	private void UpdateTokenDisplay(string token)
	{
		TokenStatusLabel.Text = "Token received!";
		TokenLabel.Text = token;
		TokenLabel.TextColor = Colors.Green;
	}

	private void OnNotificationReceived(object? sender, Dictionary<string, object> data)
	{
		MainThread.BeginInvokeOnMainThread(() =>
		{
			var notificationText = string.Join("\n", data.Select(kvp => $"{kvp.Key}: {kvp.Value}"));
			NotificationLabel.Text = notificationText;
			NotificationLabel.TextColor = Colors.Blue;
		});
	}

	private async void OnCounterClicked(object sender, EventArgs e)
	{
		count++;

		SemanticScreenReader.Announce($"Test notification sent {count} time{(count > 1 ? "s" : "")}");
		
		// Send a local notification when button is clicked
#if IOS
		try
		{
			var notificationData = new Dictionary<string, string>
			{
				{ "action", "button_clicked" },
				{ "count", count.ToString() },
				{ "timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
			};
			
			await LocalNotificationService.SendLocalNotificationAsync(
				"Button Clicked!",
				$"You clicked the button {count} time{(count > 1 ? "s" : "")}",
				notificationData
			);
			
			// Also update the notification label
			var notificationText = $"Button Clicked!\nCount: {count}\nTime: {DateTime.Now:HH:mm:ss}";
			NotificationLabel.Text = notificationText;
			NotificationLabel.TextColor = Colors.Green;
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"Error sending notification: {ex.Message}");
		}
#endif
	}
}

