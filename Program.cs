using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Text.Json;
using System.Windows.Forms;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new TrayApplicationContext());
    }
}

// Central tray-based application context
public class TrayApplicationContext : ApplicationContext
{
    private const int HOTKEY_ID = 0x1000;
    private NativeWindow _messageWindow;
    private NotifyIcon _trayIcon;
    private AppSettings _settings;

    // Modifiers
    private const uint MOD_ALT = 0x0001;
    private const uint MOD_CONTROL = 0x0002;
    private const uint MOD_SHIFT = 0x0004;
    private const uint MOD_WIN = 0x0008;

    public TrayApplicationContext()
    {
        _settings = AppSettings.Load();

        _messageWindow = new MessageWindow(this);

        _trayIcon = new NotifyIcon();
        _trayIcon.Icon = System.Drawing.SystemIcons.Application;
        _trayIcon.Text = "OneNoteTextGrab";
        _trayIcon.Visible = true;

        var menu = new ContextMenuStrip();
        var settingsItem = new ToolStripMenuItem("Settings...");
        settingsItem.Click += (s, e) => ShowSettings();
        var startupItem = new ToolStripMenuItem("Run at startup") { Checked = _settings.RunAtStartup, CheckOnClick = true };
        startupItem.CheckedChanged += (s, e) => ToggleStartup(startupItem.Checked);
        var exitItem = new ToolStripMenuItem("Exit");
        exitItem.Click += (s, e) => ExitApplication();

        menu.Items.Add(settingsItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(startupItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(exitItem);

        _trayIcon.ContextMenuStrip = menu;

        RegisterHotkeyFromSettings();
    }

    private void RegisterHotkeyFromSettings()
    {
        UnregisterHotKey(_messageWindow.Handle, HOTKEY_ID);
        uint mods = _settings.Modifiers;
        if (!RegisterHotKey(_messageWindow.Handle, HOTKEY_ID, mods, (int)_settings.Hotkey))
        {
            // ignore failure — user can open settings to select another hotkey
        }
    }

    private void ShowSettings()
    {
        using (var form = new SettingsForm(_settings))
        {
            if (form.ShowDialog() == DialogResult.OK)
            {
                _settings = form.Result;
                _settings.Save();
                RegisterHotkeyFromSettings();
                ((ToolStripMenuItem)_trayIcon.ContextMenuStrip.Items[2]).Checked = _settings.RunAtStartup;
            }
        }
    }

    private void ToggleStartup(bool enable)
    {
        _settings.RunAtStartup = enable;
        _settings.Save();
        StartupShortcut.Set(enable);
    }

    private void ExitApplication()
    {
        _trayIcon.Visible = false;
        UnregisterHotKey(_messageWindow.Handle, HOTKEY_ID);
        _messageWindow.DestroyHandle();
        _trayIcon.Dispose();
        Application.Exit();
    }

    public void OnHotkeyPressed()
    {
        // Reuse previous clipboard logic: send Ctrl+C, wait, prefer text
        try
        {
            SendKeys.SendWait("^c");
            Thread.Sleep(150);
            IDataObject data = null;
            for (int i = 0; i < 5; i++)
            {
                try { data = Clipboard.GetDataObject(); break; } catch { Thread.Sleep(50); }
            }

            if (data == null) return;

            if (data.GetDataPresent(DataFormats.UnicodeText))
            {
                var text = Clipboard.GetText(TextDataFormat.UnicodeText);
                SetClipboardTextOnly(text);
            }
            else if (data.GetDataPresent(DataFormats.Text))
            {
                var text = Clipboard.GetText(TextDataFormat.Text);
                SetClipboardTextOnly(text);
            }
            else if (data.GetDataPresent(DataFormats.Html))
            {
                var html = Clipboard.GetData(DataFormats.Html) as string ?? string.Empty;
                var text = HtmlToPlainText(html);
                SetClipboardTextOnly(text);
            }
        }
        catch { }
    }

    private static void SetClipboardTextOnly(string text)
    {
        if (text == null) text = string.Empty;
        var retry = 0;
        while (true)
        {
            try
            {
                Clipboard.Clear();
                Clipboard.SetText(text, TextDataFormat.UnicodeText);
                return;
            }
            catch
            {
                if (++retry > 5) return;
                Thread.Sleep(50);
            }
        }
    }

    private static string HtmlToPlainText(string html)
    {
        if (string.IsNullOrEmpty(html)) return string.Empty;
        var fragmentMatch = Regex.Match(html, @"(?s)<!--StartFragment-->(.*?)<!--EndFragment-->", RegexOptions.IgnoreCase);
        if (fragmentMatch.Success) html = fragmentMatch.Groups[1].Value;
        var text = Regex.Replace(html, "<[^>]+>", string.Empty);
        text = System.Net.WebUtility.HtmlDecode(text);
        return text;
    }

    // Native window receives WM_HOTKEY messages
    private class MessageWindow : NativeWindow
    {
        private TrayApplicationContext _ctx;
        public MessageWindow(TrayApplicationContext ctx)
        {
            _ctx = ctx;
            CreateHandle(new CreateParams());
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_HOTKEY = 0x0312;
            if (m.Msg == WM_HOTKEY)
            {
                _ctx.OnHotkeyPressed();
            }
            base.WndProc(ref m);
        }
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, int vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}