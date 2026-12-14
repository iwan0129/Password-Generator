using Microsoft.AspNetCore.Components.WebView.WindowsForms;
using System.Drawing;
using System.IO;
using System.Windows;
using System.Windows.Resources;
using System.Windows.Forms;
using Password_Generator.Components;

namespace Password_Generator;

public partial class MainWindow : Window
{
    private readonly BlazorWebView blazorWebView;
    private readonly ContextMenuStrip trayContextMenu;
    private readonly Icon trayAppIcon;
    private readonly Stream trayIconStream;
    private readonly NotifyIcon trayIcon;
    private WindowState lastNonMinimizedState = WindowState.Normal;

    public MainWindow()
    {
        InitializeComponent();

        StreamResourceInfo iconResource = System.Windows.Application.GetResourceStream(
            new Uri("pack://application:,,,/Resources/PasswordGenerator.ico"))
            ?? throw new InvalidOperationException("The application tray icon resource could not be loaded.");
        trayIconStream = iconResource.Stream;
        trayAppIcon = new Icon(trayIconStream);
        trayContextMenu = new ContextMenuStrip();
        trayContextMenu.Items.Add("Open Password Generator", null, (_, _) => RestoreFromTray());
        trayContextMenu.Items.Add(new ToolStripSeparator());
        trayContextMenu.Items.Add("Exit", null, (_, _) => Close());
        trayIcon = new NotifyIcon
        {
            ContextMenuStrip = trayContextMenu,
            Icon = trayAppIcon,
            Text = "Password Generator",
            Visible = true
        };
        trayIcon.DoubleClick += (_, _) => RestoreFromTray();

        blazorWebView = new AppBlazorWebView
        {
            HostPage = "wwwroot\\index.html",
            Services = ((App)System.Windows.Application.Current).Services
        };
        blazorWebView.BlazorWebViewInitializing += (_, args) =>
        {
            args.UserDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Password Generator",
                "WebView2");
        };
        blazorWebView.RootComponents.Add(new RootComponent("#app", typeof(Home), null));
        webViewHost.Child = blazorWebView;
    }

    /// <summary>Serves <c>wwwroot</c> from the directory containing the executable,
    /// where single-file publish places it; in development this falls back to the
    /// default behavior and the static content provider is used.</summary>
    private sealed class AppBlazorWebView : BlazorWebView
    {
        public override Microsoft.Extensions.FileProviders.IFileProvider CreateFileProvider(string contentRootDir)
        {
            string? applicationDirectory = Path.GetDirectoryName(Environment.ProcessPath);
            string contentRoot = applicationDirectory is null
                ? contentRootDir
                : Path.Combine(applicationDirectory, "wwwroot");
            return base.CreateFileProvider(contentRoot);
        }
    }

    private void OnWindowStateChanged(object? sender, EventArgs e)
    {
        if (WindowState == WindowState.Minimized)
        {
            Hide();
            return;
        }

        lastNonMinimizedState = WindowState;
        bool isMaximized = WindowState == WindowState.Maximized;
        MaximizeGlyph.Visibility = isMaximized ? Visibility.Collapsed : Visibility.Visible;
        RestoreGlyph.Visibility = isMaximized ? Visibility.Visible : Visibility.Collapsed;
    }

    private void MinimizeWindow_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState.Minimized;

    private void RestoreFromTray()
    {
        Show();
        WindowState = lastNonMinimizedState;
        Activate();
    }

    internal void RestoreFromExternalActivation() =>
        RestoreFromTray();

    private void ToggleMaximizeWindow_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;

    private void CloseWindow_Click(object sender, RoutedEventArgs e) =>
        Close();

    protected override void OnClosed(EventArgs e)
    {
        trayIcon.Visible = false;
        trayIcon.Dispose();
        trayContextMenu.Dispose();
        trayAppIcon.Dispose();
        trayIconStream.Dispose();
        webViewHost.Child = null;
        blazorWebView.Dispose();
        base.OnClosed(e);
    }
}
