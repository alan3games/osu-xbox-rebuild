using Windows.ApplicationModel.Activation;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace UwpOsu;

sealed partial class App : Application
{
    /// <summary>
    /// How the osu! cursor is driven, from pointer.txt in the app's local folder (written with "hybrid" on first run):
    /// <list type="bullet">
    /// <item><b>hybrid</b>: the console pointer stays on but is hidden. The pad moves the cursor itself (left stick, A = click) and a USB mouse moves it from raw mouse movement.</item>
    /// <item><b>pad</b>: the console pointer is off, only the pad drives the cursor. A USB mouse does not work in this mode.</item>
    /// <item><b>system</b>: the console's own pointer (left stick + A) is used, shown on top of osu!'s cursor.</item>
    /// </list>
    /// </summary>
    public static string PointerMode { get; private set; } = "auto";

    public App()
    {
        BootDiagnostics.Write("V21 PREVIEW 2 BUILD - 01 App constructor");
        InitializeComponent();
        BootDiagnostics.Write("02 App XAML initialized");

        try
        {
            string path = System.IO.Path.Combine(Windows.Storage.ApplicationData.Current.LocalFolder.Path, "pointer.txt");

            if (System.IO.File.Exists(path))
            {
                string mode = System.IO.File.ReadAllText(path).Trim().ToLowerInvariant();

                if (mode == "auto" || mode == "pad" || mode == "system" || mode == "hybrid" || mode == "usb" || mode == "usb-native" || mode == "usb-visible" || mode == "usb-raw-native")
                    PointerMode = mode;
                else if (mode == "compat")
                    PointerMode = "system";
            }
            else
                System.IO.File.WriteAllText(path, "auto\n");
        }
        catch
        {
            // Keep the default.
        }

        // V18: Compare native input with and without automatic Xbox pointer emulation.
        RequiresPointerMode = (PointerMode == "pad" || PointerMode == "usb-native" || PointerMode == "usb-raw-native") ? ApplicationRequiresPointerMode.WhenRequested : ApplicationRequiresPointerMode.Auto;
    }

    protected override void OnLaunched(LaunchActivatedEventArgs e)
    {
        BootDiagnostics.Write("03 OnLaunched");
        if (Window.Current.Content is not Frame)
            Window.Current.Content = new Frame();

        var frame = (Frame)Window.Current.Content;

        if (frame.Content == null)
            frame.Navigate(typeof(MainPage), e.Arguments);

        BootDiagnostics.Write("04 Activating window");
        Window.Current.Activate();
        BootDiagnostics.Write("05 Window activated");
    }
}
