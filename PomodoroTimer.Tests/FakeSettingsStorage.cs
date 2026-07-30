using PomodoroTimer.Services;

namespace PomodoroTimer.Tests;

/// <summary>
/// In-memory <see cref="ISettingsStorage"/> used in tests instead of the real
/// ApplicationData-backed storage, which requires a packaged app identity.
/// </summary>
public sealed class FakeSettingsStorage : ISettingsStorage
{
    private readonly Dictionary<string, object?> _values = new();

    public T Read<T>(string key, T defaultValue)
    {
        if (_values.TryGetValue(key, out var value) && value is T typedValue)
        {
            return typedValue;
        }

        return defaultValue;
    }

    public void Write<T>(string key, T value)
    {
        _values[key] = value;
    }
}
