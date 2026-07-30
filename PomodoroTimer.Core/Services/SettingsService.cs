using PomodoroTimer.Models;

namespace PomodoroTimer.Services;

/// <summary>
/// Default <see cref="ISettingsService"/> implementation. Pure logic over an
/// <see cref="ISettingsStorage"/> abstraction, so it can be unit tested with a fake storage.
/// </summary>
public sealed class SettingsService : ISettingsService
{
    internal const string WorkMinutesKey = "WorkMinutes";
    internal const string BreakMinutesKey = "BreakMinutes";
    internal const string ThemeKey = "Theme";

    internal const int DefaultWorkMinutes = 25;
    internal const int DefaultBreakMinutes = 5;
    internal const AppTheme DefaultTheme = AppTheme.Light;

    private readonly ISettingsStorage _storage;

    public int WorkMinutes { get; private set; }

    public int BreakMinutes { get; private set; }

    public AppTheme Theme { get; private set; }

    public event EventHandler? SettingsChanged;

    public SettingsService(ISettingsStorage storage)
    {
        _storage = storage;

        WorkMinutes = _storage.Read(WorkMinutesKey, DefaultWorkMinutes);
        BreakMinutes = _storage.Read(BreakMinutesKey, DefaultBreakMinutes);

        var storedTheme = _storage.Read(ThemeKey, (int)DefaultTheme);
        Theme = Enum.IsDefined(typeof(AppTheme), storedTheme) ? (AppTheme)storedTheme : DefaultTheme;
    }

    public void SaveWorkMinutes(int minutes)
    {
        if (minutes <= 0)
        {
            return;
        }

        WorkMinutes = minutes;
        _storage.Write(WorkMinutesKey, minutes);
        SettingsChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SaveBreakMinutes(int minutes)
    {
        if (minutes <= 0)
        {
            return;
        }

        BreakMinutes = minutes;
        _storage.Write(BreakMinutesKey, minutes);
        SettingsChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SaveTheme(AppTheme theme)
    {
        Theme = theme;
        _storage.Write(ThemeKey, (int)theme);
        SettingsChanged?.Invoke(this, EventArgs.Empty);
    }
}
