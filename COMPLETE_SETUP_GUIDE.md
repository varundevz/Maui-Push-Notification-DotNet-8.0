# Complete Firebase Push Notification Setup Guide for iOS (.NET MAUI)

## Table of Contents
1. [Prerequisites](#prerequisites)
2. [Firebase Console Setup](#firebase-console-setup)
3. [Apple Developer Setup](#apple-developer-setup)
4. [Project Configuration](#project-configuration)
5. [Code Implementation](#code-implementation)
6. [Permissions & Capabilities](#permissions--capabilities)
7. [Testing](#testing)
8. [Troubleshooting](#troubleshooting)
9. [Version Information](#version-information)

---

## Prerequisites

### Required Software
- **macOS** (for iOS development)
- **Visual Studio 2022** or **Visual Studio for Mac** or **VS Code** with .NET MAUI extension
- **Xcode** (latest version recommended)
- **.NET 8.0 SDK** or later
- **.NET MAUI workload** installed
- **Apple Developer Account** (free or paid)

### Required Accounts
- **Firebase Account** (free tier available)
- **Apple Developer Account** (for APNs configuration)

### Verify Installation
```bash
dotnet --version          # Should show 8.0.x or later
dotnet workload list      # Should include maui
xcodebuild -version       # Should show Xcode version
```

---

## Firebase Console Setup

### Step 1: Create Firebase Project

1. Go to [Firebase Console](https://console.firebase.google.com/)
2. Click **"Add project"** or select existing project
3. Enter project name (e.g., "Maui App Notification")
4. Follow the setup wizard
5. Note your **Project ID** (e.g., `maui-app-notifiaction`)

### Step 2: Add iOS App to Firebase

1. In Firebase Console, click **"Add app"** → Select **iOS**
2. Enter **Bundle ID**: `com.mauiapp.demo` (must match your app)
3. Enter **App nickname** (optional): "Maui App Notification"
4. Enter **App Store ID** (optional, for App Store apps)
5. Click **"Register app"**
6. **Download** `GoogleService-Info.plist` file
7. **Place the file** in: `Platforms/iOS/GoogleService-Info.plist`

### Step 3: Configure APNs in Firebase

#### Option A: Using APNs Authentication Key (Recommended)

1. **Create APNs Key in Apple Developer Portal:**
   - Go to [Apple Developer Portal](https://developer.apple.com/account/resources/authkeys/list)
   - Click **"+"** to create a new key
   - Enter key name: "Firebase APNs Key"
   - Check **"Apple Push Notifications service (APNs)"**
   - Click **"Continue"** → **"Register"**
   - **Download the `.p8` file** (you can only download once!)
   - **Note the Key ID** (e.g., `95PZ5MX3VN`)
   - **Note your Team ID** (e.g., `426964WWWW`)

2. **Upload to Firebase:**
   - Go to Firebase Console → **Project Settings** → **Cloud Messaging** tab
   - Scroll to **"Apple app configuration"**
   - Under **"APNs Authentication Key"**:
     - Click **"Upload"**
     - Select your `.p8` file
     - Enter **Key ID** (from step above)
     - Enter **Team ID** (from step above)
     - Click **"Upload"**
   - Repeat for both **Development** and **Production** keys if needed

#### Option B: Using APNs Certificate (Alternative)

1. **Create APNs Certificate:**
   - Go to [Apple Developer Portal](https://developer.apple.com/account/resources/identifiers/list)
   - Select your App ID (or create new one)
   - Enable **"Push Notifications"** capability
   - Go to **Certificates** → Create new certificate
   - Select **"Apple Push Notification service SSL"**
   - Follow the wizard to create and download certificate

2. **Upload to Firebase:**
   - In Firebase Console → Project Settings → Cloud Messaging
   - Upload the certificate file
   - Select **Development** or **Production** environment

### Step 4: Verify Firebase Configuration

- ✅ Project ID matches
- ✅ Bundle ID matches: `com.mauiapp.demo`
- ✅ APNs key/certificate uploaded
- ✅ GoogleService-Info.plist downloaded

---

## Apple Developer Setup

### Step 1: Create App ID

1. Go to [Apple Developer Portal](https://developer.apple.com/account/resources/identifiers/list)
2. Click **"+"** to add new identifier
3. Select **"App IDs"** → **"App"**
4. Enter **Description**: "Maui App Notification"
5. Enter **Bundle ID**: `com.mauiapp.demo` (must match Firebase)
6. Enable **"Push Notifications"** capability
7. Click **"Continue"** → **"Register"**

### Step 2: Create Provisioning Profile

1. Go to **Certificates, Identifiers & Profiles**
2. Select **"Profiles"** → Click **"+"**
3. Select **"iOS App Development"** (for testing) or **"App Store"** (for release)
4. Select your **App ID**: `com.mauiapp.demo`
5. Select your **Certificate**
6. Select your **Devices** (for development)
7. Enter **Profile Name**: "Maui App Notification Development"
8. Click **"Generate"** → **"Download"**

### Step 3: Configure Xcode (if using Xcode)

1. Open Xcode
2. Go to **Preferences** → **Accounts**
3. Add your Apple Developer account
4. Go to **Signing & Capabilities**
5. Select your team
6. Enable **"Push Notifications"** capability

---

## Project Configuration

### Step 1: NuGet Packages

The following packages are already configured in `Maui_App_Notification.csproj`:

```xml
<ItemGroup Condition="$([MSBuild]::GetTargetPlatformIdentifier('$(TargetFramework)')) == 'ios'">
    <PackageReference Include="Xamarin.Firebase.iOS.CloudMessaging" Version="8.10.0.3" />
    <PackageReference Include="Xamarin.Firebase.iOS.Core" Version="8.10.0.3" />
</ItemGroup>
```

**Package Versions:**
- `Xamarin.Firebase.iOS.CloudMessaging`: **8.10.0.3**
- `Xamarin.Firebase.iOS.Core`: **8.10.0.3**
- `.NET MAUI`: **8.0** (uses `$(MauiVersion)`)

**To update packages:**
```bash
dotnet add package Xamarin.Firebase.iOS.CloudMessaging --version 8.10.0.3
dotnet add package Xamarin.Firebase.iOS.Core --version 8.10.0.3
```

### Step 2: GoogleService-Info.plist

1. **Location**: `Platforms/iOS/GoogleService-Info.plist`
2. **Build Action**: `BundleResource` (configured in .csproj)
3. **Verify contents** include:
   - `API_KEY`
   - `GCM_SENDER_ID`
   - `BUNDLE_ID` (must be `com.mauiapp.demo`)
   - `PROJECT_ID`
   - `GOOGLE_APP_ID`

### Step 3: Info.plist Configuration

**File**: `Platforms/iOS/Info.plist`

**Required Keys:**
```xml
<key>UIBackgroundModes</key>
<array>
    <string>remote-notification</string>
</array>
```

This enables background notification handling.

### Step 4: Entitlements.plist

**File**: `Platforms/iOS/Entitlements.plist`

**For Development:**
```xml
<key>aps-environment</key>
<string>development</string>
```

**For Production (Release builds):**
```xml
<key>aps-environment</key>
<string>production</string>
```

**Note**: Change to `production` when building for App Store.

### Step 5: Project File Configuration

**File**: `Maui_App_Notification.csproj`

**iOS Target Framework:**
```xml
<TargetFrameworks>net8.0-ios</TargetFrameworks>
<SupportedOSPlatformVersion Condition="$([MSBuild]::GetTargetPlatformIdentifier('$(TargetFramework)')) == 'ios'">11.0</SupportedOSPlatformVersion>
```

**Bundle ID:**
```xml
<ApplicationId>com.mauiapp.demo</ApplicationId>
```

**Minimum iOS Version:** iOS 11.0 (configurable)

---

## Code Implementation

### Step 1: AppDelegate Configuration

**File**: `Platforms/iOS/AppDelegate.cs`

**Key Features:**
- ✅ Firebase initialization
- ✅ Notification permission requests
- ✅ APNs token handling
- ✅ FCM token reception
- ✅ Foreground notification handling
- ✅ Background notification handling
- ✅ Simulator token generation (for testing)

**Required Using Statements:**
```csharp
using Foundation;
using UIKit;
using UserNotifications;
using Firebase.CloudMessaging;
using Firebase.Core;
using Microsoft.Extensions.DependencyInjection;
```

**Required Interfaces:**
```csharp
public class AppDelegate : MauiUIApplicationDelegate, 
    IUNUserNotificationCenterDelegate, 
    IMessagingDelegate
```

### Step 2: Firebase Service

**File**: `Services/FirebaseNotificationService.cs`

**Features:**
- Token retrieval
- Token storage
- Notification event handling
- Simulator support

### Step 3: Local Notification Service

**File**: `Platforms/iOS/Services/LocalNotificationService.cs`

**Purpose:** For simulator testing (local notifications work on simulators)

### Step 4: Dependency Injection

**File**: `MauiProgram.cs`

**Registration:**
```csharp
builder.Services.AddSingleton<IFirebaseNotificationService, FirebaseNotificationService>();
```

---

## Permissions & Capabilities

### Required Permissions

#### 1. Notification Permissions (Runtime)

**Requested in AppDelegate:**
```csharp
UNUserNotificationCenter.Current.RequestAuthorization(
    UNAuthorizationOptions.Alert | 
    UNAuthorizationOptions.Badge | 
    UNAuthorizationOptions.Sound,
    (granted, error) => { ... });
```

**Permission Types:**
- `Alert`: Show notification banners/alerts
- `Badge`: Update app badge number
- `Sound`: Play notification sounds

#### 2. Background Modes

**In Info.plist:**
```xml
<key>UIBackgroundModes</key>
<array>
    <string>remote-notification</string>
</array>
```

**Purpose:** Allows app to receive notifications in background.

#### 3. Push Notifications Capability

**In Entitlements.plist:**
```xml
<key>aps-environment</key>
<string>development</string>  <!-- or "production" -->
```

**Environments:**
- `development`: For development/testing builds
- `production`: For App Store/TestFlight builds

### Capability Requirements

1. **Push Notifications** capability must be enabled in:
   - Apple Developer Portal (App ID)
   - Xcode (if using Xcode)
   - Entitlements.plist

2. **Background Modes** must include:
   - Remote notifications

---

## Testing

### Testing on iOS Simulator

**Limitations:**
- ❌ Real FCM tokens cannot be generated (APNs doesn't work on simulators)
- ❌ Push notifications from Firebase won't be received
- ✅ App functionality can be tested
- ✅ Local notifications work (for UI testing)
- ✅ Simulated FCM tokens are generated automatically

**What Works:**
- Firebase initialization
- Notification permission requests
- Local notifications (when clicking buttons)
- UI functionality
- Code execution paths

### Testing on Physical Device

**Requirements:**
- Physical iPhone or iPad
- Connected to Mac via USB or WiFi
- Provisioning profile installed
- Device registered in Apple Developer Portal

**Steps:**
1. Connect device to Mac
2. Trust the computer on device
3. Build and deploy:
   ```bash
   dotnet build -f net8.0-ios -t:Run
   ```
4. Grant notification permissions when prompted
5. FCM token will be generated automatically
6. Copy token from app UI
7. Test from Firebase Console

### Testing Push Notifications

#### Method 1: Firebase Console

1. Go to Firebase Console → **Cloud Messaging**
2. Click **"Send your first message"** or **"New campaign"**
3. Enter **Notification title** and **text**
4. Click **"Send test message"**
5. Enter **FCM token** from your app
6. Click **"Test"**
7. Notification should appear on device

#### Method 2: FCM REST API

```bash
curl -X POST https://fcm.googleapis.com/v1/projects/YOUR_PROJECT_ID/messages:send \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "message": {
      "token": "FCM_TOKEN_FROM_APP",
      "notification": {
        "title": "Test Notification",
        "body": "This is a test message"
      },
      "data": {
        "key1": "value1",
        "key2": "value2"
      }
    }
  }'
```

#### Method 3: Using Firebase Admin SDK

```csharp
var message = new Message
{
    Token = "FCM_TOKEN_FROM_APP",
    Notification = new Notification
    {
        Title = "Test Notification",
        Body = "This is a test message"
    },
    Data = new Dictionary<string, string>
    {
        { "key1", "value1" },
        { "key2", "value2" }
    }
};

var response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
```

---

## Troubleshooting

### Issue: FCM Token Not Generated

**Possible Causes:**
1. Running on simulator (expected - use physical device)
2. Firebase not initialized
3. APNs not configured in Firebase
4. Notification permissions not granted
5. Bundle ID mismatch

**Solutions:**
- ✅ Check console logs for "Firebase initialized successfully"
- ✅ Verify GoogleService-Info.plist is in app bundle
- ✅ Check APNs key is uploaded in Firebase Console
- ✅ Grant notification permissions in device Settings
- ✅ Verify bundle ID matches: `com.mauiapp.demo`

### Issue: Notifications Not Received

**Possible Causes:**
1. Testing on simulator (won't work - use physical device)
2. Wrong APNs environment (development vs production)
3. Invalid FCM token
4. App in foreground (check notification handling code)
5. Notification payload format incorrect

**Solutions:**
- ✅ Test on physical device
- ✅ Check Entitlements.plist has correct `aps-environment`
- ✅ Verify FCM token is current (tokens can expire)
- ✅ Check notification handling in AppDelegate
- ✅ Verify notification payload format

### Issue: App Crashes on Launch

**Possible Causes:**
1. GoogleService-Info.plist missing
2. Firebase initialization error
3. Missing permissions
4. Code signing issues

**Solutions:**
- ✅ Verify GoogleService-Info.plist exists in `Platforms/iOS/`
- ✅ Check console logs for initialization errors
- ✅ Verify all NuGet packages are restored
- ✅ Check code signing configuration

### Issue: Build Errors

**Common Errors:**

1. **"GoogleService-Info.plist not found"**
   - Solution: Ensure file is in `Platforms/iOS/` directory
   - Check build action is `BundleResource`

2. **"Firebase packages not found"**
   - Solution: Run `dotnet restore`
   - Verify package versions in .csproj

3. **Code signing errors**
   - Solution: Configure signing in project properties
   - Select correct provisioning profile

### Debug Checklist

- [ ] Firebase project created
- [ ] iOS app added to Firebase
- [ ] GoogleService-Info.plist downloaded and placed correctly
- [ ] APNs key uploaded to Firebase
- [ ] Bundle ID matches everywhere
- [ ] NuGet packages restored
- [ ] Info.plist has `UIBackgroundModes`
- [ ] Entitlements.plist configured
- [ ] Notification permissions granted
- [ ] Testing on physical device (not simulator)

---

## Version Information

### Current Versions

**.NET & MAUI:**
- .NET SDK: **8.0** or later
- .NET MAUI: **8.0** (uses `$(MauiVersion)`)
- Target Framework: **net8.0-ios**

**Firebase Packages:**
- `Xamarin.Firebase.iOS.CloudMessaging`: **8.10.0.3**
- `Xamarin.Firebase.iOS.Core`: **8.10.0.3**

**iOS Requirements:**
- Minimum iOS Version: **11.0**
- Recommended: **iOS 14.0+** (for best notification features)
- Xcode: **Latest stable version**

**Apple Requirements:**
- APNs Authentication Key: **Any version** (recommended)
- APNs Certificate: **Any version** (alternative)
- Team ID: **Required**
- Key ID: **Required** (for .p8 keys)

### Version Compatibility

**Firebase iOS SDK 8.10.0.3:**
- Compatible with iOS 11.0+
- Compatible with .NET 8.0
- Compatible with .NET MAUI 8.0
- Supports both APNs key and certificate methods

**.NET MAUI 8.0:**
- Requires .NET 8.0 SDK
- Supports iOS 11.0+
- Full Firebase Cloud Messaging support

### Updating Versions

**To update Firebase packages:**
```bash
dotnet add package Xamarin.Firebase.iOS.CloudMessaging --version [NEW_VERSION]
dotnet add package Xamarin.Firebase.iOS.Core --version [NEW_VERSION]
```

**To update .NET MAUI:**
```bash
dotnet workload update maui
```

**Check for updates:**
```bash
dotnet workload list
```

---

## Complete File Structure

```
Maui_App_Notification/
├── Platforms/
│   └── iOS/
│       ├── AppDelegate.cs                    # Firebase & notification setup
│       ├── Info.plist                        # Background modes
│       ├── Entitlements.plist                # Push notification capability
│       ├── GoogleService-Info.plist          # Firebase configuration
│       └── Services/
│           └── LocalNotificationService.cs    # Local notifications
├── Services/
│   ├── IFirebaseNotificationService.cs       # Service interface
│   └── FirebaseNotificationService.cs        # Service implementation
├── MainPage.xaml                             # UI
├── MainPage.xaml.cs                          # UI code-behind
├── MauiProgram.cs                            # DI registration
└── Maui_App_Notification.csproj              # Project configuration
```

---

## Quick Reference

### Bundle ID
```
com.mauiapp.demo
```

### Project ID (Firebase)
```
maui-app-notifiaction
```

### Key Files
- `Platforms/iOS/GoogleService-Info.plist` - Firebase config
- `Platforms/iOS/Entitlements.plist` - Push notification capability
- `Platforms/iOS/Info.plist` - Background modes
- `Platforms/iOS/AppDelegate.cs` - Main implementation

### Important URLs
- Firebase Console: https://console.firebase.google.com/
- Apple Developer: https://developer.apple.com/account/
- FCM Documentation: https://firebase.google.com/docs/cloud-messaging

---

## Summary

This app is fully configured for Firebase Push Notifications on iOS with:

✅ Firebase project setup
✅ APNs authentication configured
✅ All required permissions
✅ Background notification support
✅ Foreground notification handling
✅ Simulator testing support
✅ Physical device testing ready
✅ Complete error handling
✅ Comprehensive logging

**Next Steps:**
1. Deploy to physical device
2. Test push notifications from Firebase Console
3. Integrate with your backend server (optional)
4. Configure production APNs for App Store release

---

**Last Updated:** December 2024
**Compatible with:** .NET 8.0, .NET MAUI 8.0, iOS 11.0+

