using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TaskCategorisation.Shared.Api;
using TaskCategorisation.Shared.Auth;
using TaskCategorisation.Web;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var entra = builder.Configuration.GetSection("Entra");
builder.Services.AddMsalAuthentication(options =>
{
    entra.Bind(options.ProviderOptions.Authentication);
    options.ProviderOptions.DefaultAccessTokenScopes.Add(entra["ApiScope"]!);
    options.ProviderOptions.LoginMode = "redirect";
});

builder.Services.AddScoped<IAuthService, MsalAuthService>();
builder.Services.AddTransient<BearerTokenHandler>();
builder.Services.AddHttpClient<TaskApiClient>(client => client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!))
    .AddHttpMessageHandler<BearerTokenHandler>();

await builder.Build().RunAsync();
