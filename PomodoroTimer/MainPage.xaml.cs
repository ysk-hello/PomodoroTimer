using Microsoft.UI.Xaml.Controls;
using PomodoroTimer.Views;

namespace PomodoroTimer;

/// <summary>
/// The navigation shell hosted by <see cref="MainWindow"/>. Switches the content
/// Frame between <see cref="TimerPage"/> and <see cref="SettingsPage"/>.
/// </summary>
public sealed partial class MainPage : Page
{
    public MainPage()
    {
        InitializeComponent();

        // Select the Timer item by default; this triggers SelectionChanged and navigates.
        NavView.SelectedItem = NavView.MenuItems[0];
    }

    private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.IsSettingsSelected)
        {
            ContentFrame.Navigate(typeof(SettingsPage));
        }
        else if (args.SelectedItemContainer is NavigationViewItem { Tag: "Timer" })
        {
            ContentFrame.Navigate(typeof(TimerPage));
        }
    }
}
