using VpnHood.Core.Client;
using VpnHood.Core.Client.Abstractions;
using VpnHood.Net.Toolkit.Sockets;
using VpnHood.Net.VpnAdapters.WinTun;

// ReSharper disable StringLiteralTypo
namespace VpnHood.App.CoreSample.WinConsole;

internal class Program
{
    private static async Task Main()
    {
        Console.WriteLine("Hello VpnClient!");

        // the network adapter the tunnel's packets go through; it needs administrator rights
        var winVpnAdapter = new WinTunVpnAdapter(new WinTunVpnAdapterSettings
        {
            AdapterName = "VpnHoodSample",
            Blocking = true
        });

        var clientOptions = new ClientOptions
        {
            AdapterName = "VpnHoodSample",
            // a clientId should be generated for each client
            ClientId = Guid.Parse("7BD6C156-EEA3-43D5-90AF-B118FE47ED0A").ToString(),
            AccessKey = ClientOptions.TestAccessKey // This is for test purpose only and can not be used in production
        };
        // no QUIC here, so the tunnel goes over TCP: VpnHood.Net.Quic.MsQuic's MsQuicClientFactory in place of null adds it
        var vpnHoodClient = new VpnHoodClient(
            winVpnAdapter, new ClientSocketFactory(new SystemSocketFactory(), quicClientFactory: null),
            netFilter: null,
            proxyConnector: null,
            tracker: null,
            workingFolder: Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VpnHood.App.CoreSample.WinConsole"),
            options: clientOptions);

        // connect to VpnHood server
        Console.WriteLine("Connecting...");
        await vpnHoodClient.Connect(CancellationToken.None);
        Console.WriteLine("Connected.");

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\nIP logging is enabled on these servers. Please follow United States law, especially if using torrent. Read privacy policy before use: https://github.com/vpnhood/VpnHood/blob/main/PRIVACY.md\n");
        Console.ResetColor();

        Console.WriteLine("VpnHood Client Is Running! Open your browser and browse the Internet!");
        Console.WriteLine("This is a test server, and the session will be terminated in a few minutes.");
        Console.WriteLine("Press Ctrl+C to stop.");
        while (vpnHoodClient.State != ClientState.Disposed)
            await Task.Delay(1000);
    }
}