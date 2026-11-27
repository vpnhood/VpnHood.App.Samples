using VpnHood.Core.Client.Devices.Abstractions.UiContexts;

namespace VpnHood.App.CoreSample.MauiForm;

public partial class App
{
    // the platform's UI, which Android's activity sets: VpnServiceManager.Start asks for the VPN permission in it
    public static IUiContext? UiContext { get; set; }

    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell());
        return window;
    }

}