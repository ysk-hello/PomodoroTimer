using Microsoft.UI.Xaml.Controls;
using PomodoroTimer.ViewModels;

namespace PomodoroTimer.Views;

/// <summary>
/// The Settings screen: work/break minute inputs and a Light/Dark theme choice.
/// Changes are saved immediately (see <see cref="SettingsViewModel"/>) and persist across restarts.
/// </summary>
public sealed partial class SettingsPage : Page
{
    public SettingsViewModel ViewModel { get; } = new(App.SettingsService);

    public SettingsPage()
    {
        InitializeComponent();
    }
}
