using System.Runtime.InteropServices;
using System.Text;

namespace WowNumLock;

static class Program
{
    const byte VkNumLock = 0x90;
    const uint KeyeventfExtendedKey = 0x1;
    const uint KeyeventfKeyUp = 0x2;

    static bool enabled = true;
    static Icon iconIdle = null!;
    static Icon iconActive = null!;
    static DateTime lastToggleUtc;

    [STAThread]
    static void Main()
    {
        using var mutex = new Mutex(initiallyOwned: true, @"Local\WoWNumlocker.SingleInstance", out bool createdNew);
        if (!createdNew)
            return;

        ApplicationConfiguration.Initialize();

        iconIdle = LoadEmbeddedIcon("app.ico");
        iconActive = LoadEmbeddedIcon("app-on.ico");

        using var trayIcon = new NotifyIcon
        {
            Icon = iconIdle,
            Text = "WoW Numlocker: Waiting for WoW",
            Visible = true
        };

        using var timer = new System.Windows.Forms.Timer { Interval = 1000 };
        timer.Tick += (_, _) =>
        {
            // State check — next tick loops back here.
            if (!enabled)
                goto Wait;

            bool wow = IsWowRunning();
            bool numOn = Control.IsKeyLocked(Keys.NumLock);

            if (wow && !numOn && (DateTime.UtcNow - lastToggleUtc).TotalMilliseconds > 1500)
            {
                lastToggleUtc = DateTime.UtcNow;
                TurnNumLockOn();
            }

            UpdateTray(trayIcon, wow);
            return;

        Wait:
            trayIcon.Icon = iconIdle;
            trayIcon.Text = "WoW Numlocker: Off";
        };

        using var menu = new ContextMenuStrip();
        var toggleItem = new ToolStripMenuItem("Keep NumLock on while WoW is running")
        {
            Checked = true,
            CheckOnClick = true
        };

        toggleItem.CheckedChanged += (_, _) => enabled = toggleItem.Checked;

        menu.Items.Add(toggleItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => Application.Exit());
        trayIcon.ContextMenuStrip = menu;

        trayIcon.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
                toggleItem.Checked = !toggleItem.Checked;
        };

        timer.Start();
        UpdateTray(trayIcon);

        Application.ApplicationExit += (_, _) =>
        {
            timer.Stop();
            trayIcon.Visible = false;
        };

        Application.Run();
    }

    static void UpdateTray(NotifyIcon tray, bool? wowRunning = null)
    {
        bool wow = wowRunning ?? IsWowRunning();
        bool numOn = Control.IsKeyLocked(Keys.NumLock);
        bool showGreen = wow && numOn;
        Icon next = showGreen ? iconActive : iconIdle;
        if (!ReferenceEquals(tray.Icon, next))
            tray.Icon = next;

        tray.Text = showGreen
            ? "WoW Numlocker: WoW + NumLock on"
            : wow
                ? "WoW Numlocker: NumLock off, turning on"
                : "WoW Numlocker: Waiting for WoW";
    }

    static Icon LoadEmbeddedIcon(string fileName)
    {
        var asm = typeof(Program).Assembly;
        foreach (var name in new[] { $"WowNumLock.{fileName}", fileName })
        {
            using var stream = asm.GetManifestResourceStream(name);
            if (stream != null)
                return new Icon(stream);
        }

        try
        {
            var extracted = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            if (extracted != null)
                return extracted;
        }
        catch
        {
            // Fall back below.
        }

        return (Icon)SystemIcons.Application.Clone();
    }

    static bool IsWowRunning()
    {
        bool found = false;
        EnumWindowsProc callback = (hWnd, _) =>
        {
            if (!IsWindowVisible(hWnd))
                return true;

            var cls = new StringBuilder(256);
            GetClassName(hWnd, cls, cls.Capacity);
            if (cls.ToString().StartsWith("GxWindowClass", StringComparison.OrdinalIgnoreCase))
            {
                found = true;
                return false;
            }

            var className = cls.ToString();
            if (className.StartsWith("Chrome_WidgetWin", StringComparison.OrdinalIgnoreCase)
                || className.StartsWith("Mozilla", StringComparison.OrdinalIgnoreCase)
                || className.Equals("ApplicationFrameWindow", StringComparison.OrdinalIgnoreCase))
                return true;

            var title = new StringBuilder(512);
            GetWindowText(hWnd, title, title.Capacity);
            if (title.ToString().Equals("World of Warcraft", StringComparison.OrdinalIgnoreCase))
            {
                found = true;
                return false;
            }

            return true;
        };

        EnumWindows(callback, IntPtr.Zero);
        GC.KeepAlive(callback);
        return found;
    }

    static void TurnNumLockOn()
    {
        keybd_event(VkNumLock, 0x45, KeyeventfExtendedKey, UIntPtr.Zero);
        keybd_event(VkNumLock, 0x45, KeyeventfExtendedKey | KeyeventfKeyUp, UIntPtr.Zero);
    }

    delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

    [DllImport("user32.dll")]
    static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll")]
    static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
}
