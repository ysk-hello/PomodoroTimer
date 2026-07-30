namespace PomodoroTimer.Models;

/// <summary>
/// The user-selectable app theme. Kept independent of Microsoft.UI.Xaml.ElementTheme
/// so Models/Services stay free of WinUI dependencies and are easy to unit test.
/// </summary>
public enum AppTheme
{
    Light,
    Dark
}
