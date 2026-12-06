# Frontend

This directory contains a shared Blazor UI and two hosts:

- [shared](shared/) - Razor components and styles used by both hosts.
- [web](web/README.md) - standalone Blazor WebAssembly client for browsers and Azure Static Web Apps.
- [app](app/README.md) - .NET MAUI Blazor Hybrid host for Android and Windows.
- [desktop](desktop/README.md) - details of the Windows desktop target.

Both hosts display the same starter overview. Both sign in with Microsoft Entra ID (MSAL) and read the signed-in user's tasks from the [API](../api/README.md); task editing is not implemented. Fill in the deployment outputs in `web\wwwroot\appsettings.json` and `app\AuthSettings.cs`. Blazor Hybrid runs shared Razor components inside a native app's web view; it is not a native-controls UI. React, MUI and Capacitor are not used in this architecture.
