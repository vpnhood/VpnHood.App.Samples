using Microsoft.Extensions.Logging;
using VpnHood.AppLogic.App;
using VpnHood.AppHosting.Maui;
using VpnHood.Core.Client.Abstractions;
#if WINDOWS
using VpnHood.Core.Client.VpnServices.Host.WindowsTun;
#endif

namespace VpnHood.App.AppLogicSample.MauiForm;

// ReSharper disable StringLiteralTypo
public static class MauiProgram
{
    // Who the app is and its options: what every VpnHood app hands its platform. The app runs in this
    // process, and the pages talk to it through VpnHoodAppMaui.Instance.Api.
    private static AppInitParams CreateInitParams()
    {
        return new AppInitParams
        {
            AppId = "com.vpnhood.applogicsample.mauiform",
            AppName = "VpnHood! AppLogic Sample",
            AppVersion = typeof(MauiProgram).Assembly.GetName().Version ??
                         throw new InvalidOperationException("The sample's assembly has no version."),
            StorageFolderName = "VpnHoodAppLogicSample",
            AppOptionsFactory = context => new AppOptions(context, IsDebugMode)
            {
                // one ID on every platform, so it is its own base
                AppIdBase = context.AppId,
                PackageTitle = "VpnHoodAppLogicSample",
                CompanyName = "VpnHood",
                // the logo and the consent summary in a UI store; this sample's own pages read neither
                LogoAssetPath = "images/logo.png",
                PrivacyConsentAssetName = "privacy-consent",
                AccessKeys = [ClientOptions.TestAccessKey], // This is for test purpose only and can not be used in production
                EventWatcherInterval = TimeSpan.FromSeconds(1)
            }
        };
    }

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

        // init VpnHood maui app
        var initParams = CreateInitParams();
#if WINDOWS
        // Android starts the VPN service itself; on Windows nothing does, so the tunnel runs in this process too
        VpnHoodAppMaui.Init(initParams, new WindowsInProcessDevice(initParams.ResolveStoragePath(), IsDebugMode));
#else
        VpnHoodAppMaui.Init(initParams);
#endif

        if (IsDebugMode)
            builder.Logging.AddDebug();

        return builder.Build();
    }

#if DEBUG
    public static bool IsDebugMode => true;
#else
    public static bool IsDebugMode => false;
#endif

}
