# MAUI Hybrid app

This .NET MAUI Blazor Hybrid host displays the same [Razor components](../shared/) as the web client. Its initial targets are Android and Windows; iOS and macOS are not configured.

Install the .NET 10 SDK and the [.NET MAUI development prerequisites](https://learn.microsoft.com/dotnet/maui/get-started/installation), including Android SDK/emulator for Android and Windows SDK/WebView2 for Windows. From the repository root, install the required workloads and build:

```powershell
dotnet workload restore frontend\app\TaskCategorisation.App.csproj
dotnet build frontend\app\TaskCategorisation.App.csproj -f net10.0-windows10.0.19041.0
dotnet build frontend\app\TaskCategorisation.App.csproj -f net10.0-android
```

Run or debug the appropriate target using Visual Studio or the .NET MAUI extension for VS Code, with a Windows device or Android emulator/device. The placeholder application ID `com.example.taskcategorisation` and generated Windows package identity must be replaced with identifiers you own before distributing the app. Set the deployment outputs in `AuthSettings.cs`. Sign-in uses MSAL.NET with the system browser (`http://localhost` redirect on Windows); for Android also add the redirect URI `msal<clientId>://auth` to the client app registration (it cannot be known before the first deployment). Tokens are kept in memory, so users sign in again after restarting the app. This project could not be built in the authoring environment (MAUI workload missing); verify it with `dotnet build`.
