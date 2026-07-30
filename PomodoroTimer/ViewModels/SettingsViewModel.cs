using CommunityToolkit.Mvvm.ComponentModel;
using PomodoroTimer.Models;
using PomodoroTimer.Services;

namespace PomodoroTimer.ViewModels;

/// <summary>
/// Drives the Settings screen: work/break durations (minutes) and theme choice.
/// Each property setter saves immediately via <see cref="ISettingsService"/>.
/// </summary>
public partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;

    /// <summary>Bound directly to NumberBox.Value (double); persisted as whole minutes.</summary>
    [ObservableProperty]
    public partial double WorkMinutes { get; set; }

    [ObservableProperty]
    public partial double BreakMinutes { get; set; }

    /// <summary>0 = Light, 1 = Dark; bound to the Theme RadioButtons.SelectedIndex.</summary>
    [ObservableProperty]
    public partial int ThemeIndex { get; set; }

    public SettingsViewModel(ISettingsService settingsService)
    {
        _settingsService = settingsService;

        WorkMinutes = _settingsService.WorkMinutes;
        BreakMinutes = _settingsService.BreakMinutes;
        ThemeIndex = _settingsService.Theme == AppTheme.Dark ? 1 : 0;
    }

    partial void OnWorkMinutesChanged(double value)
    {
        var minutes = (int)Math.Round(value);
        if (minutes > 0)
        {
            _settingsService.SaveWorkMinutes(minutes);
        }
    }

    partial void OnBreakMinutesChanged(double value)
    {
        var minutes = (int)Math.Round(value);
        if (minutes > 0)
        {
            _settingsService.SaveBreakMinutes(minutes);
        }
    }

    partial void OnThemeIndexChanged(int value) =>
        _settingsService.SaveTheme(value == 1 ? AppTheme.Dark : AppTheme.Light);
}
