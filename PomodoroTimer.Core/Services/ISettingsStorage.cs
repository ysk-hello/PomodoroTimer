namespace PomodoroTimer.Services;

/// <summary>
/// Minimal key/value persistence abstraction. Kept separate from
/// <see cref="ISettingsService"/> so tests can substitute an in-memory
/// implementation instead of the real Windows.Storage.ApplicationData API
/// (which requires a packaged app identity and is not available under `dotnet test`).
/// </summary>
public interface ISettingsStorage
{
    T Read<T>(string key, T defaultValue);

    void Write<T>(string key, T value);
}
