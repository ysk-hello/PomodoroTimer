using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Dispatching;
using PomodoroTimer.Models;
using PomodoroTimer.Services;

namespace PomodoroTimer.ViewModels;

/// <summary>
/// Drives the Timer screen: mirrors <see cref="ITimerService"/> state as
/// display-ready values and exposes Start/Pause/Reset commands.
/// </summary>
public partial class TimerViewModel : ObservableObject, IDisposable
{
    private readonly ITimerService _timerService;
    private readonly ISettingsService _settingsService;
    private readonly DispatcherQueue _dispatcherQueue;

    [ObservableProperty]
    public partial string RemainingTimeText { get; set; } = "00:00";

    [ObservableProperty]
    public partial string PhaseText { get; set; } = "Work";

    [ObservableProperty]
    public partial bool IsRunning { get; set; }

    public TimerViewModel(ITimerService timerService, ISettingsService settingsService)
    {
        _timerService = timerService;
        _settingsService = settingsService;
        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();

        _timerService.Tick += OnTimerServiceChanged;
        _timerService.PhaseChanged += OnTimerServiceChanged;
        _settingsService.SettingsChanged += OnSettingsChanged;

        UpdateDisplay();
    }

    [RelayCommand]
    private void Start() => _timerService.Start();

    [RelayCommand]
    private void Pause() => _timerService.Pause();

    [RelayCommand]
    private void Reset() => _timerService.Reset();

    private void OnTimerServiceChanged(object? sender, EventArgs e) =>
        _dispatcherQueue.TryEnqueue(UpdateDisplay);

    private void OnSettingsChanged(object? sender, EventArgs e) =>
        _dispatcherQueue.TryEnqueue(() =>
        {
            // Refresh configured durations (a no-op on the remaining time while running).
            _timerService.Configure(_settingsService.WorkMinutes, _settingsService.BreakMinutes);
            UpdateDisplay();
        });

    private void UpdateDisplay()
    {
        var remaining = TimeSpan.FromSeconds(Math.Max(0, _timerService.RemainingSeconds));
        RemainingTimeText = $"{(int)remaining.TotalMinutes:D2}:{remaining.Seconds:D2}";
        PhaseText = _timerService.CurrentPhase == PomodoroPhase.Work ? "Work" : "Break";
        IsRunning = _timerService.IsRunning;
    }

    public void Dispose()
    {
        _timerService.Tick -= OnTimerServiceChanged;
        _timerService.PhaseChanged -= OnTimerServiceChanged;
        _settingsService.SettingsChanged -= OnSettingsChanged;
    }
}
