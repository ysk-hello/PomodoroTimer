using PomodoroTimer.Models;

namespace PomodoroTimer.Services;

/// <summary>
/// Default <see cref="ITimerService"/> implementation. Uses a plain
/// <see cref="System.Threading.Timer"/> (not a WinUI DispatcherQueueTimer) so the
/// countdown logic has no UI-thread dependency and can be unit tested directly.
/// Consumers (ViewModels) are responsible for marshalling event callbacks back to
/// the UI thread.
/// </summary>
public sealed class TimerService : ITimerService, IDisposable
{
    private readonly object _lock = new();
    private System.Threading.Timer? _timer;
    private int _workSeconds = SettingsService.DefaultWorkMinutes * 60;
    private int _breakSeconds = SettingsService.DefaultBreakMinutes * 60;

    public PomodoroPhase CurrentPhase { get; private set; } = PomodoroPhase.Work;

    public int RemainingSeconds { get; private set; }

    public bool IsRunning { get; private set; }

    public event EventHandler? Tick;

    public event EventHandler? PhaseChanged;

    public TimerService()
    {
        RemainingSeconds = _workSeconds;
    }

    public void Configure(int workMinutes, int breakMinutes)
    {
        lock (_lock)
        {
            _workSeconds = Math.Max(1, workMinutes) * 60;
            _breakSeconds = Math.Max(1, breakMinutes) * 60;

            if (!IsRunning)
            {
                RemainingSeconds = CurrentPhase == PomodoroPhase.Work ? _workSeconds : _breakSeconds;
            }
        }

        Tick?.Invoke(this, EventArgs.Empty);
    }

    public void Start()
    {
        lock (_lock)
        {
            if (IsRunning)
            {
                return;
            }

            IsRunning = true;
            _timer = new System.Threading.Timer(OnTimerCallback, null, 1000, 1000);
        }

        Tick?.Invoke(this, EventArgs.Empty);
    }

    public void Pause()
    {
        lock (_lock)
        {
            if (!IsRunning)
            {
                return;
            }

            IsRunning = false;
            _timer?.Dispose();
            _timer = null;
        }

        Tick?.Invoke(this, EventArgs.Empty);
    }

    public void Reset()
    {
        lock (_lock)
        {
            IsRunning = false;
            _timer?.Dispose();
            _timer = null;
            CurrentPhase = PomodoroPhase.Work;
            RemainingSeconds = _workSeconds;
        }

        PhaseChanged?.Invoke(this, EventArgs.Empty);
        Tick?.Invoke(this, EventArgs.Empty);
    }

    private void OnTimerCallback(object? state)
    {
        AdvanceOneSecond();
        Tick?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Advances the countdown by one second, switching phase when it reaches zero.
    /// Internal (not private) so unit tests can drive the countdown deterministically
    /// without waiting on the real 1-second timer.
    /// </summary>
    internal void AdvanceOneSecond()
    {
        bool phaseSwitched;

        lock (_lock)
        {
            if (RemainingSeconds > 0)
            {
                RemainingSeconds--;
            }

            phaseSwitched = RemainingSeconds <= 0;

            if (phaseSwitched)
            {
                CurrentPhase = CurrentPhase == PomodoroPhase.Work ? PomodoroPhase.Break : PomodoroPhase.Work;
                RemainingSeconds = CurrentPhase == PomodoroPhase.Work ? _workSeconds : _breakSeconds;
            }
        }

        if (phaseSwitched)
        {
            PhaseChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }
}
