using Android.App;
using Android.OS;
using Android.Service.QuickSettings;
using Android.Views;
using VpnHood.AppLogic.App.Android.Activities;
using VpnHood.AppLogic.App.Android.Constants;
using VpnHood.AppHosting.Maui;
using VpnHood.Net.Toolkit.Graphics;

// ReSharper disable once CheckNamespace
namespace VpnHood.App.AppLogicSample.MauiForm;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = AndroidMainActivityConstants.LaunchMode,
    Exported = AndroidMainActivityConstants.Exported,
    WindowSoftInputMode = AndroidMainActivityConstants.WindowSoftInputMode,
    ScreenOrientation = AndroidMainActivityConstants.ScreenOrientation,
    ConfigurationChanges = AndroidMainActivityConstants.ConfigChanges)]

[IntentFilter([TileService.ActionQsTilePreferences])]
public class MainActivity : VpnHoodMauiMainActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // dark bar icons over this sample's light page: the app's window, behind the bars from
        // Android 11, gives them light ones, for VpnHood's own dark UIs
        if (OperatingSystem.IsAndroidVersionAtLeast(30))
        {
            const int darkBarIcons =
                (int)(WindowInsetsControllerAppearance.LightStatusBars | WindowInsetsControllerAppearance.LightNavigationBars);

            Window?.InsetsController?.SetSystemBarsAppearance(darkBarIcons, darkBarIcons);
        }
    }

    protected override AndroidAppMainActivityHandler CreateMainActivityHandler()
    {
        // no theme colour for the system bars: they keep the system's around this sample's own pages
        return new AndroidAppMainActivityHandler(this, new AndroidMainActivityOptions(), Task.FromResult<VhColor?>(null));
    }
}
