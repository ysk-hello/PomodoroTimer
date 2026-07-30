using PomodoroTimer.Models;
using PomodoroTimer.Services;

namespace PomodoroTimer.Tests;

/// <summary>
/// Covers SettingsService load/save logic against a fake in-memory storage
/// (the real ApplicationData-backed storage requires packaged app identity).
/// </summary>
public class SettingsServiceTests
{
    [Fact]
    public void Construct_WithEmptyStorage_UsesDefaults()
    {
        var service = new SettingsService(new FakeSettingsStorage());

        Assert.Equal(25, service.WorkMinutes);
        Assert.Equal(5, service.BreakMinutes);
        Assert.Equal(AppTheme.Light, service.Theme);
    }

    [Fact]
    public void SaveWorkMinutes_PersistsAcrossNewServiceInstance()
    {
        var storage = new FakeSettingsStorage();
        var service = new SettingsService(storage);

        service.SaveWorkMinutes(45);

        var reloaded = new SettingsService(storage);
        Assert.Equal(45, reloaded.WorkMinutes);
    }

    [Fact]
    public void SaveBreakMinutes_PersistsAcrossNewServiceInstance()
    {
        var storage = new FakeSettingsStorage();
        var service = new SettingsService(storage);

        service.SaveBreakMinutes(15);

        var reloaded = new SettingsService(storage);
        Assert.Equal(15, reloaded.BreakMinutes);
    }

    [Fact]
    public void SaveTheme_PersistsAcrossNewServiceInstance()
    {
        var storage = new FakeSettingsStorage();
        var service = new SettingsService(storage);

        service.SaveTheme(AppTheme.Dark);

        var reloaded = new SettingsService(storage);
        Assert.Equal(AppTheme.Dark, reloaded.Theme);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void SaveWorkMinutes_WithNonPositiveValue_IsIgnored(int invalidMinutes)
    {
        var service = new SettingsService(new FakeSettingsStorage());

        service.SaveWorkMinutes(invalidMinutes);

        Assert.Equal(25, service.WorkMinutes);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void SaveBreakMinutes_WithNonPositiveValue_IsIgnored(int invalidMinutes)
    {
        var service = new SettingsService(new FakeSettingsStorage());

        service.SaveBreakMinutes(invalidMinutes);

        Assert.Equal(5, service.BreakMinutes);
    }

    [Fact]
    public void SaveWorkMinutes_RaisesSettingsChanged()
    {
        var service = new SettingsService(new FakeSettingsStorage());
        var raised = false;
        service.SettingsChanged += (_, _) => raised = true;

        service.SaveWorkMinutes(30);

        Assert.True(raised);
    }

    [Fact]
    public void SaveWorkMinutes_WithNonPositiveValue_DoesNotRaiseSettingsChanged()
    {
        var service = new SettingsService(new FakeSettingsStorage());
        var raised = false;
        service.SettingsChanged += (_, _) => raised = true;

        service.SaveWorkMinutes(0);

        Assert.False(raised);
    }
}
