using Avalonia.Controls;

namespace Lanternshelf.Desktop.Views;

public partial class MainWindow : Window
{
    private bool _quitting;

    public MainWindow()
    {
        InitializeComponent();
        var rows = SampleLibrary.Works.Select(work => new WorkRow(work)).ToList();
        Works.ItemsSource = rows;
        Count.Text = rows.Count.ToString(System.Globalization.CultureInfo.InvariantCulture);
        Archived.Text = $"{rows.Count} works safely archived";
    }

    public void Open()
    {
        Show();
        WindowState = WindowState == WindowState.Minimized ? WindowState.Normal : WindowState;
        Activate();
    }

    public void Toggle()
    {
        if (IsVisible)
        {
            Hide();
        }
        else
        {
            Open();
        }
    }

    /// <summary>Lets the next close end the window instead of hiding it.</summary>
    public void Quit()
    {
        _quitting = true;
        Close();
    }

    // Lanternshelf lives in the tray: the close button hides the window, and the copies keep being looked after.
    protected override void OnClosing(WindowClosingEventArgs e)
    {
        if (!_quitting)
        {
            e.Cancel = true;
            Hide();
        }

        base.OnClosing(e);
    }
}
