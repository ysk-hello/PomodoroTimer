using Microsoft.UI.Xaml.Controls;
using PomodoroTimer.ViewModels;

namespace PomodoroTimer.Views;

/// <summary>
/// The Timer screen: large mm:ss countdown, current phase, and Start/Pause/Reset controls.
/// </summary>
public sealed partial class TimerPage : Page
{
    public TimerViewModel ViewModel { get; } = new(App.TimerService, App.SettingsService);

    public TimerPage()
    {
        InitializeComponent();

        // TimerService is an app-level singleton; unsubscribe when this page instance
        // (and its ViewModel) is discarded so navigating away/back doesn't leak handlers.
        Unloaded += (_, _) => ViewModel.Dispose();
    }

    public static bool Not(bool value) => !value;
}
