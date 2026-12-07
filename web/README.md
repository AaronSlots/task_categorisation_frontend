# Web client

This standalone Blazor WebAssembly host uses the [shared Razor components](../shared/). Install the .NET 10 SDK (or a compatible newer SDK) and run from the repository root:

```powershell
dotnet run --project frontend\web\TaskCategorisation.Web.csproj
```

Open the URL printed by the command. The first build restores NuGet packages. For static hosting:

```powershell
dotnet publish frontend\web\TaskCategorisation.Web.csproj -c Release
```

Deploy the contents of `bin\Release\net10.0\publish\wwwroot` to Azure Static Web Apps. The included `staticwebapp.config.json` handles client-side navigation. Before running, set the values from the infrastructure deployment outputs in `wwwroot\appsettings.json` (`entraClientId`, `entraApiScope`, tenant ID, and the API URL). Users sign in with Microsoft Entra ID (redirect flow) and the site calls the API with their access token. The deployment registers `http://localhost:5209` and `https://localhost:7199` redirect URIs for local runs; the API must allow the origin in CORS.
