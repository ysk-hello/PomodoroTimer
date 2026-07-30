using PomodoroTimer.Models;

namespace PomodoroTimer.Services;

/// <summary>
/// Owns Pomodoro countdown state: the current phase, the remaining time, and
/// automatic alternation between Work and Break phases when time runs out.
/// </summary>
public interface ITimerService
{
    /// <summary>The phase currently counting down.</summary>
    PomodoroPhase CurrentPhase { get; }

    /// <summary>Seconds remaining in the current phase.</summary>
    int RemainingSeconds { get; }

    /// <summary>Whether the countdown is actively running.</summary>
    bool IsRunning { get; }

    /// <summary>Raised every second while running, and whenever the displayed state changes.</summary>
    event EventHandler? Tick;

    /// <summary>Raised when the phase switches (Work &lt;-&gt; Break), including on Reset.</summary>
    event EventHandler? PhaseChanged;

    /// <summary>
    /// Sets the configured durations for each phase. If the timer is not running,
    /// the remaining time for the current phase is refreshed immediately.
    /// </summary>
    void Configure(int workMinutes, int breakMinutes);

    /// <summary>Starts (or resumes) the countdown.</summary>
    void Start();

    /// <summary>Pauses the countdown without losing the remaining time.</summary>
    void Pause();

    /// <summary>Stops the countdown and returns to the start of a Work phase.</summary>
    void Reset();
}
