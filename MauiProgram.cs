using Microsoft.Extensions.Logging;
using Maui_App_Notification.Services;

namespace Maui_App_Notification;

public static class MauiProgram
{
	public static IServiceProvider? Services { get; private set; }

	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		// Register Firebase Notification Service
		builder.Services.AddSingleton<IFirebaseNotificationService, FirebaseNotificationService>();

		var app = builder.Build();
		Services = app.Services;
		return app;
	}
}
