using Android.App;
using Android.Content;
using Microsoft.Identity.Client;

namespace TaskCategorisation.App;

/// <summary>Receives the Entra redirect (msal{clientId}://auth) after sign-in in the system browser.</summary>
[Activity(Exported = true)]
[IntentFilter([Intent.ActionView], Categories = [Intent.CategoryBrowsable, Intent.CategoryDefault], DataHost = "auth", DataScheme = "msal" + AuthSettings.ClientId)]
public class MsalActivity : BrowserTabActivity
{
}
