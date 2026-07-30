using Windows.Storage;

namespace PomodoroTimer.Services;

/// <summary>
/// <see cref="ISettingsStorage"/> backed by the app's local
/// <see cref="ApplicationData"/> settings container, so values persist across restarts.
/// </summary>
public sealed class ApplicationDataSettingsStorage : ISettingsStorage
{
    private readonly ApplicationDataContainer _localSettings = ApplicationData.Current.LocalSettings;

    public T Read<T>(string key, T defaultValue)
    {
        if (_localSettings.Values.TryGetValue(key, out var value) && value is T typedValue)
        {
            return typedValue;
        }

        return defaultValue;
    }

    public void Write<T>(string key, T value)
    {
        _localSettings.Values[key] = value;
    }
}
