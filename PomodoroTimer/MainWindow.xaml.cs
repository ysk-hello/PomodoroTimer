using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PomodoroTimer.Models;
using System.Runtime.InteropServices;
using Windows.Graphics;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace PomodoroTimer;

/// <summary>
/// The application window. This hosts a Frame that displays pages. Add your
/// UI and logic to MainPage.xaml / MainPage.xaml.cs instead of here so you
/// can use Page features such as navigation events and the Loaded lifecycle.
/// </summary>
public sealed partial class MainWindow : Window
{
    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(nint hWnd);

    public MainWindow()
    {
        InitializeComponent();

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);

        AppWindow.SetIcon("Assets/AppIcon.ico");

        ResizeToContent();

        ApplyTheme(App.SettingsService.Theme);
        App.SettingsService.SettingsChanged += (_, _) => ApplyTheme(App.SettingsService.Theme);

        // Navigate the root frame to the navigation shell on startup.
        RootFrame.Navigate(typeof(MainPage));
    }

    /// <summary>
    /// Sizes the window for a single-purpose utility with a large timer display
    /// (see the WinUI window-sizing rubric: widest row + padding, rounded to 20).
    /// AppWindow.Resize takes physical pixels, so DIPs are scaled by the monitor DPI.
    /// </summary>
    private void ResizeToContent()
    {
        const double widthDip = 480;
        const double heightDip = 600;

        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
        var scale = GetDpiForWindow(hwnd) / 96.0;
        AppWindow.Resize(new SizeInt32((int)(widthDip * scale), (int)(heightDip * scale)));
    }

    private void ApplyTheme(AppTheme theme)
    {
        RootGrid.RequestedTheme = theme == AppTheme.Dark ? ElementTheme.Dark : ElementTheme.Light;
    }
}
