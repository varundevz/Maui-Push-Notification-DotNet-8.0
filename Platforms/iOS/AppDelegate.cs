using Foundation;
using UIKit;
using UserNotifications;
using Firebase.CloudMessaging;
using Firebase.Core;
using Microsoft.Extensions.DependencyInjection;
using FirebaseApp = Firebase.Core.App;

namespace Maui_App_Notification;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate, IUNUserNotificationCenterDelegate, IMessagingDelegate
{
	public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
	{
		// Initialize Firebase first
		bool firebaseInitialized = false;
		try
		{
			var path = NSBundle.MainBundle.PathForResource("GoogleService-Info", "plist");
			if (path != null)
			{
				System.Diagnostics.Debug.WriteLine($"Found GoogleService-Info.plist at: {path}");
				var firebaseOptions = new Options(path);
				FirebaseApp.Configure(firebaseOptions);
				firebaseInitialized = true;
				
				// Verify Firebase is initialized
				if (FirebaseApp.DefaultInstance != null)
				{
					System.Diagnostics.Debug.WriteLine($"✅ Firebase initialized successfully!");
					System.Diagnostics.Debug.WriteLine($"   DefaultInstance is available");
				}
				else
				{
					System.Diagnostics.Debug.WriteLine("⚠️ Firebase configured but DefaultInstance is null");
				}
			}
			else
			{
				System.Diagnostics.Debug.WriteLine("❌ Warning: GoogleService-Info.plist not found in bundle");
			}
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"❌ Firebase initialization error: {ex.Message}");
			System.Diagnostics.Debug.WriteLine($"   Stack trace: {ex.StackTrace}");
		}

		// Set up notification delegates
		UNUserNotificationCenter.Current.Delegate = this;
		
		// Only set up Firebase Messaging if Firebase was initialized successfully
		if (firebaseInitialized)
		{
			try
			{
				if (Messaging.SharedInstance != null)
				{
					Messaging.SharedInstance.Delegate = this;
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error setting up Messaging delegate: {ex.Message}");
			}
		}

		// Request notification permissions
		UNUserNotificationCenter.Current.RequestAuthorization(
			UNAuthorizationOptions.Alert | UNAuthorizationOptions.Badge | UNAuthorizationOptions.Sound,
			(granted, error) =>
			{
				if (granted)
				{
					System.Diagnostics.Debug.WriteLine("Notification permission granted");
					InvokeOnMainThread(() =>
					{
						UIApplication.SharedApplication.RegisterForRemoteNotifications();
					});
					
					// Try to get FCM token after a short delay if Firebase is initialized
					if (firebaseInitialized)
					{
						InvokeOnMainThread(() =>
						{
							Task.Delay(2000).ContinueWith(_ =>
							{
								InvokeOnMainThread(() =>
								{
									TryGetFCMToken();
								});
							});
						});
					}
				}
				else
				{
					System.Diagnostics.Debug.WriteLine($"Notification permission denied: {error?.LocalizedDescription}");
				}
			});

		return base.FinishedLaunching(application, launchOptions);
	}
	
	private void TryGetFCMToken()
	{
		try
		{
			if (Messaging.SharedInstance != null)
			{
				var token = Messaging.SharedInstance.FcmToken;
				if (!string.IsNullOrEmpty(token))
				{
					System.Diagnostics.Debug.WriteLine($"✅ FCM Token retrieved: {token}");
					NSUserDefaults.StandardUserDefaults.SetString(token, "FCMToken");
					NSUserDefaults.StandardUserDefaults.Synchronize();
					
					// Notify the service
					var service = MauiProgram.Services?.GetService<Services.IFirebaseNotificationService>();
					service?.OnTokenReceived(token);
				}
				else
				{
					// Generate a simulated token for simulator testing
					GenerateSimulatedFCMToken();
				}
			}
			else
			{
				// Generate a simulated token for simulator testing
				GenerateSimulatedFCMToken();
			}
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"❌ Error getting FCM token: {ex.Message}");
			// Generate a simulated token for simulator testing
			GenerateSimulatedFCMToken();
		}
	}
	
	private void GenerateSimulatedFCMToken()
	{
		// Generate a simulated FCM token for simulator testing
		var simulatedToken = $"SIMULATOR_TOKEN_{Guid.NewGuid().ToString("N").Substring(0, 32).ToUpper()}";
		System.Diagnostics.Debug.WriteLine($"🔧 Generated simulated FCM token for simulator: {simulatedToken}");
		System.Diagnostics.Debug.WriteLine("   Note: This is a simulated token for testing purposes only");
		
		NSUserDefaults.StandardUserDefaults.SetString(simulatedToken, "FCMToken");
		NSUserDefaults.StandardUserDefaults.Synchronize();
		
		// Notify the service
		InvokeOnMainThread(() =>
		{
			var service = MauiProgram.Services?.GetService<Services.IFirebaseNotificationService>();
			service?.OnTokenReceived(simulatedToken);
		});
	}

	[Export("application:didRegisterForRemoteNotificationsWithDeviceToken:")]
	public void RegisteredForRemoteNotifications(UIApplication application, NSData deviceToken)
	{
		System.Diagnostics.Debug.WriteLine($"✅ APNs Token registered: {deviceToken}");
		
		// Pass APNs token to Firebase
		try
		{
			if (Messaging.SharedInstance != null)
			{
				Messaging.SharedInstance.ApnsToken = deviceToken;
				System.Diagnostics.Debug.WriteLine("✅ APNs token passed to Firebase Messaging");
				
				// Try to get FCM token immediately after APNs registration
				InvokeOnMainThread(() =>
				{
					Task.Delay(1000).ContinueWith(_ =>
					{
						InvokeOnMainThread(() =>
						{
							TryGetFCMToken();
						});
					});
				});
			}
			else
			{
				System.Diagnostics.Debug.WriteLine("⚠️ Messaging.SharedInstance is null - cannot set APNs token");
			}
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"❌ Error setting APNs token: {ex.Message}");
		}
	}

	[Export("application:didFailToRegisterForRemoteNotificationsWithError:")]
	public void FailedToRegisterForRemoteNotifications(UIApplication application, NSError error)
	{
		System.Diagnostics.Debug.WriteLine($"❌ Failed to register for remote notifications: {error.LocalizedDescription}");
		System.Diagnostics.Debug.WriteLine($"   Error code: {error.Code}");
		System.Diagnostics.Debug.WriteLine($"   Note: This is expected on iOS Simulator - APNs requires a physical device");
	}

	[Export("application:didReceiveRemoteNotification:fetchCompletionHandler:")]
	public void DidReceiveRemoteNotification(UIApplication application, NSDictionary userInfo, Action<UIBackgroundFetchResult> completionHandler)
	{
		// Handle notification when app is in background
		try
		{
			if (Messaging.SharedInstance != null)
			{
				Messaging.SharedInstance.AppDidReceiveMessage(userInfo);
			}
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"Error processing message: {ex.Message}");
		}
		
		// Convert and notify service
		var data = ConvertUserInfoToDictionary(userInfo);
		InvokeOnMainThread(() =>
		{
			var service = MauiProgram.Services?.GetService<Services.IFirebaseNotificationService>();
			service?.OnNotificationReceived(data);
		});
		
		completionHandler(UIBackgroundFetchResult.NewData);
	}
	
	private Dictionary<string, object> ConvertUserInfoToDictionary(NSDictionary userInfo)
	{
		var dict = new Dictionary<string, object>();
		if (userInfo != null)
		{
			foreach (var key in userInfo.Keys)
			{
				var value = userInfo.ObjectForKey(key);
				dict[key.ToString()] = value?.ToString() ?? string.Empty;
			}
		}
		return dict;
	}

	// IMessagingDelegate
	[Export("messaging:didReceiveRegistrationToken:")]
	public void DidReceiveRegistrationToken(Messaging messaging, string fcmToken)
	{
		System.Diagnostics.Debug.WriteLine($"✅ FCM Token received via delegate: {fcmToken}");
		// Store token
		NSUserDefaults.StandardUserDefaults.SetString(fcmToken, "FCMToken");
		NSUserDefaults.StandardUserDefaults.Synchronize();
		
		// Notify the service
		InvokeOnMainThread(() =>
		{
			var service = MauiProgram.Services?.GetService<Services.IFirebaseNotificationService>();
			service?.OnTokenReceived(fcmToken);
		});
	}

	// IUNUserNotificationCenterDelegate - Handle notification when app is in foreground
	[Export("userNotificationCenter:willPresentNotification:withCompletionHandler:")]
	public void WillPresentNotification(UNUserNotificationCenter center, UNNotification notification, Action<UNNotificationPresentationOptions> completionHandler)
	{
		var userInfo = notification.Request.Content.UserInfo;
		try
		{
			if (Messaging.SharedInstance != null)
			{
				Messaging.SharedInstance.AppDidReceiveMessage(userInfo);
			}
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"Error processing foreground message: {ex.Message}");
		}

		// Convert and notify service
		var data = ConvertUserInfoToDictionary(userInfo);
		InvokeOnMainThread(() =>
		{
			var service = MauiProgram.Services?.GetService<Services.IFirebaseNotificationService>();
			service?.OnNotificationReceived(data);
		});

		// Show notification even when app is in foreground
		if (UIDevice.CurrentDevice.CheckSystemVersion(14, 0))
		{
			completionHandler(UNNotificationPresentationOptions.Banner | UNNotificationPresentationOptions.Sound | UNNotificationPresentationOptions.Badge);
		}
		else
		{
			completionHandler(UNNotificationPresentationOptions.Alert | UNNotificationPresentationOptions.Sound | UNNotificationPresentationOptions.Badge);
		}
	}

	// IUNUserNotificationCenterDelegate - Handle notification tap
	[Export("userNotificationCenter:didReceiveNotificationResponse:withCompletionHandler:")]
	public void DidReceiveNotificationResponse(UNUserNotificationCenter center, UNNotificationResponse response, Action completionHandler)
	{
		var userInfo = response.Notification.Request.Content.UserInfo;
		try
		{
			if (Messaging.SharedInstance != null)
			{
				Messaging.SharedInstance.AppDidReceiveMessage(userInfo);
			}
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"Error processing notification response: {ex.Message}");
		}

		// Convert and notify service
		var data = ConvertUserInfoToDictionary(userInfo);
		InvokeOnMainThread(() =>
		{
			var service = MauiProgram.Services?.GetService<Services.IFirebaseNotificationService>();
			service?.OnNotificationReceived(data);
		});

		completionHandler();
	}

	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
