using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using Forms = System.Windows.Forms;

namespace Hyperion.Widget;

public partial class MainWindow : Window
{
    private readonly WindowsTelemetryService _telemetry = new();
    private readonly DispatcherTimer _timer;
    private readonly Forms.NotifyIcon _trayIcon;

    public MainWindow()
    {
        InitializeComponent();

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(2)
        };
        _timer.Tick += (_, _) => RefreshTelemetry();
        _timer.Start();
        RefreshTelemetry();

        _trayIcon = CreateTrayIcon();

        Closed += (_, _) =>
        {
            _timer.Stop();
            _telemetry.Dispose();
            _trayIcon.Dispose();
        };
    }

    private void RefreshTelemetry()
    {
        var snapshot = _telemetry.Read();

        CpuAvailableText.Text = $"{snapshot.CpuAvailable:F1}%";
        CpuGaugeText.Text = Gauge(snapshot.CpuAvailable);

        MemoryAvailableText.Text = $"{snapshot.MemoryAvailablePercent:F1}%";
        MemoryDetailText.Text = $"{snapshot.MemoryAvailableGb:F1} GB / {snapshot.MemoryTotalGb:F1} GB AVAILABLE";
        MemoryGaugeText.Text = Gauge(snapshot.MemoryAvailablePercent);

        CorruptionText.Text = $"{snapshot.CorruptionIndex:F1}";
        CorruptionGaugeText.Text = Gauge(snapshot.CorruptionIndex);

        StatusTitleText.Text = snapshot.StatusTitle;
        StatusDetailText.Text = snapshot.StatusDetail;
        TimestampText.Text = $"LINK: SYNCHRONIZED // {DateTime.Now:HH:mm:ss}";

        ApplyLevel(snapshot.Level);
    }

    private void ApplyLevel(TelemetryLevel level)
    {
        var (banner, foreground, gauge, containment) = level switch
        {
            TelemetryLevel.Critical => (
                (System.Windows.Media.Brush)new SolidColorBrush(System.Windows.Media.Color.FromRgb(69, 31, 43)),
                (System.Windows.Media.Brush)new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 122, 122)),
                (System.Windows.Media.Brush)new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 122, 122)),
                "UNSTABLE"),
            TelemetryLevel.Elevated => (
                (System.Windows.Media.Brush)new SolidColorBrush(System.Windows.Media.Color.FromRgb(59, 51, 27)),
                (System.Windows.Media.Brush)new SolidColorBrush(System.Windows.Media.Color.FromRgb(242, 200, 91)),
                (System.Windows.Media.Brush)new SolidColorBrush(System.Windows.Media.Color.FromRgb(242, 200, 91)),
                "DEGRADED"),
            _ => (
                (System.Windows.Media.Brush)new SolidColorBrush(System.Windows.Media.Color.FromRgb(22, 53, 47)),
                (System.Windows.Media.Brush)new SolidColorBrush(System.Windows.Media.Color.FromRgb(120, 228, 164)),
                (System.Windows.Media.Brush)new SolidColorBrush(System.Windows.Media.Color.FromRgb(120, 228, 164)),
                "ACTIVE")
        };

        StatusBanner.Background = banner;
        StatusBanner.BorderBrush = foreground;
        StatusDetailText.Foreground = foreground;
        StatusTitleText.Foreground = level == TelemetryLevel.Nominal
            ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(213, 247, 227))
            : foreground;
        CorruptionGaugeText.Foreground = gauge;
        ContainmentText.Text = containment;
        ContainmentText.Foreground = foreground;
    }

    private static string Gauge(double percent)
    {
        const int width = 20;
        var filled = (int)Math.Round(Clamp(percent, 0, 100) / 100.0 * width);
        return $"[{new string('█', filled)}{new string('░', width - filled)}]";
    }

    private static double Clamp(double value, double minimum, double maximum)
        => Math.Max(minimum, Math.Min(maximum, value));

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void PinButton_Click(object sender, RoutedEventArgs e)
    {
        Topmost = !Topmost;
        PinButton.Foreground = Topmost
            ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(114, 215, 223))
            : new SolidColorBrush(System.Windows.Media.Color.FromRgb(145, 188, 193));
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Hide();
        _trayIcon.ShowBalloonTip(
            3000,
            "Hyperion telemetry minimized",
            "Use the tray icon to reopen the dashboard.",
            Forms.ToolTipIcon.Info);
    }

    private Forms.NotifyIcon CreateTrayIcon()
    {
        var startupItem = new Forms.ToolStripMenuItem("Run at Windows startup");
        startupItem.Checked = IsStartupEnabled();
        startupItem.Click += (_, _) =>
        {
            startupItem.Checked = !startupItem.Checked;
            SetStartupEnabled(startupItem.Checked);
        };

        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("Open Hyperion OS", null, (_, _) => RestoreFromTray());
        menu.Items.Add(startupItem);
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) =>
        {
            _trayIcon.Visible = false;
            CloseAndExit();
        });

        var trayIcon = new Forms.NotifyIcon
        {
            Text = "Hyperion OS Tactical Telemetry",
            Icon = System.Drawing.SystemIcons.Application,
            ContextMenuStrip = menu,
            Visible = true
        };
        trayIcon.DoubleClick += (_, _) => RestoreFromTray();
        return trayIcon;
    }

    private void RestoreFromTray()
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
    }

    private void CloseAndExit()
    {
        _timer.Stop();
        _telemetry.Dispose();
        _trayIcon.Dispose();
        System.Windows.Application.Current.Shutdown();
    }

    private static bool IsStartupEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(
            "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", false);
        return key?.GetValue("HyperionOS") is not null;
    }

    private static void SetStartupEnabled(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(
            "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
        if (enabled)
        {
            var executable = Environment.ProcessPath;
            if (!string.IsNullOrWhiteSpace(executable))
            {
                key.SetValue("HyperionOS", $"\"{executable}\"");
            }
        }
        else
        {
            key.DeleteValue("HyperionOS", false);
        }
    }
}