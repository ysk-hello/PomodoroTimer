using PomodoroTimer.Models;

namespace PomodoroTimer.Services;

/// <summary>
/// Loads and persists user-configurable settings: work/break durations and theme.
/// Values are loaded once at construction and cached; each Save* call persists
/// immediately and raises <see cref="SettingsChanged"/>.
/// </summary>
public interface ISettingsService
{
    int WorkMinutes { get; }

    int BreakMinutes { get; }

    AppTheme Theme { get; }

    /// <summary>Raised after any setting is saved.</summary>
    event EventHandler? SettingsChanged;

    void SaveWorkMinutes(int minutes);

    void SaveBreakMinutes(int minutes);

    void SaveTheme(AppTheme theme);
}
