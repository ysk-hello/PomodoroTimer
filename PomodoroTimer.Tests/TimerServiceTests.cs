using PomodoroTimer.Models;
using PomodoroTimer.Services;

namespace PomodoroTimer.Tests;

/// <summary>
/// Covers TimerService countdown and automatic phase-switching logic.
/// Uses <see cref="TimerService.AdvanceOneSecond"/> (internal, via InternalsVisibleTo)
/// to drive the countdown deterministically instead of waiting on the real 1-second timer.
/// </summary>
public class TimerServiceTests
{
    [Fact]
    public void InitialState_IsWorkPhaseWithConfiguredDuration()
    {
        var service = new TimerService();
        service.Configure(workMinutes: 25, breakMinutes: 5);

        Assert.Equal(PomodoroPhase.Work, service.CurrentPhase);
        Assert.Equal(25 * 60, service.RemainingSeconds);
        Assert.False(service.IsRunning);
    }

    [Fact]
    public void AdvanceOneSecond_DecrementsRemainingSeconds()
    {
        var service = new TimerService();
        service.Configure(workMinutes: 1, breakMinutes: 1);

        service.AdvanceOneSecond();

        Assert.Equal(59, service.RemainingSeconds);
        Assert.Equal(PomodoroPhase.Work, service.CurrentPhase);
    }

    [Fact]
    public void AdvanceOneSecond_WhenWorkPhaseReachesZero_SwitchesToBreak()
    {
        var service = new TimerService();
        service.Configure(workMinutes: 1, breakMinutes: 5);

        for (var i = 0; i < 60; i++)
        {
            service.AdvanceOneSecond();
        }

        Assert.Equal(PomodoroPhase.Break, service.CurrentPhase);
        Assert.Equal(5 * 60, service.RemainingSeconds);
    }

    [Fact]
    public void AdvanceOneSecond_WhenBreakPhaseReachesZero_SwitchesBackToWork()
    {
        var service = new TimerService();
        service.Configure(workMinutes: 1, breakMinutes: 1);

        // Run through the full Work phase, then the full Break phase.
        for (var i = 0; i < 120; i++)
        {
            service.AdvanceOneSecond();
        }

        Assert.Equal(PomodoroPhase.Work, service.CurrentPhase);
        Assert.Equal(60, service.RemainingSeconds);
    }

    [Fact]
    public void PhaseChanged_IsRaisedOnlyWhenPhaseSwitches()
    {
        var service = new TimerService();
        service.Configure(workMinutes: 1, breakMinutes: 1);

        var raisedCount = 0;
        service.PhaseChanged += (_, _) => raisedCount++;

        for (var i = 0; i < 59; i++)
        {
            service.AdvanceOneSecond();
        }

        Assert.Equal(0, raisedCount);

        service.AdvanceOneSecond(); // 60th second: Work -> Break

        Assert.Equal(1, raisedCount);
    }

    [Fact]
    public void StartThenPause_TogglesIsRunning()
    {
        var service = new TimerService();

        service.Start();
        Assert.True(service.IsRunning);

        service.Pause();
        Assert.False(service.IsRunning);
    }

    [Fact]
    public void Reset_ReturnsToStartOfWorkPhase()
    {
        var service = new TimerService();
        service.Configure(workMinutes: 25, breakMinutes: 5);

        for (var i = 0; i < 100; i++)
        {
            service.AdvanceOneSecond();
        }

        service.Start();
        service.Reset();

        Assert.Equal(PomodoroPhase.Work, service.CurrentPhase);
        Assert.Equal(25 * 60, service.RemainingSeconds);
        Assert.False(service.IsRunning);
    }

    [Fact]
    public void Configure_WhileNotRunning_RefreshesRemainingTimeForCurrentPhase()
    {
        var service = new TimerService();
        service.Configure(workMinutes: 25, breakMinutes: 5);

        service.Configure(workMinutes: 10, breakMinutes: 5);

        Assert.Equal(10 * 60, service.RemainingSeconds);
    }

    [Fact]
    public void Configure_WhileRunning_DoesNotChangeRemainingTimeImmediately()
    {
        var service = new TimerService();
        service.Configure(workMinutes: 25, breakMinutes: 5);
        service.AdvanceOneSecond(); // 24:59 remaining
        service.Start();

        service.Configure(workMinutes: 10, breakMinutes: 5);

        Assert.Equal(25 * 60 - 1, service.RemainingSeconds);

        service.Pause();
    }
}
