using System;
using System.Linq;
using System.Windows.Forms;

public class SettingsForm : Form
{
    private ComboBox _modCombo;
    private ComboBox _keyCombo;
    private CheckBox _startupCheck;
    private Button _ok;
    private Button _cancel;
    public AppSettings Result { get; private set; }

    public SettingsForm(AppSettings current)
    {
        Text = "OneNoteTextGrab Settings";
        Width = 360; Height = 180; FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false; StartPosition = FormStartPosition.CenterScreen;

        var lblHot = new Label() { Left = 12, Top = 12, Text = "Hotkey:" };
        _modCombo = new ComboBox() { Left = 80, Top = 8, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        _modCombo.Items.AddRange(new object[] { "Ctrl+Alt", "Ctrl+Shift", "Alt+Shift", "Ctrl", "Alt", "Shift" });

        _keyCombo = new ComboBox() { Left = 270, Top = 8, Width = 60, DropDownStyle = ComboBoxStyle.DropDownList };
        foreach (var k in Enum.GetValues(typeof(System.Windows.Forms.Keys)).Cast<System.Windows.Forms.Keys>())
        {
            if ((int)k >= (int)Keys.A && (int)k <= (int)Keys.Z)
                _keyCombo.Items.Add(k);
        }

        _startupCheck = new CheckBox() { Left = 12, Top = 50, Width = 300, Text = "Run at startup" };

        _ok = new Button() { Text = "OK", Left = 180, Width = 75, Top = 100, DialogResult = DialogResult.OK };
        _cancel = new Button() { Text = "Cancel", Left = 260, Width = 75, Top = 100, DialogResult = DialogResult.Cancel };

        Controls.Add(lblHot);
        Controls.Add(_modCombo);
        Controls.Add(_keyCombo);
        Controls.Add(_startupCheck);
        Controls.Add(_ok);
        Controls.Add(_cancel);

        _ok.Click += (s, e) => { ApplyAndClose(); };

        // Initialize values from current
        _startupCheck.Checked = current.RunAtStartup;
        // set modifier combo
        if (current.Modifiers == (0x0002u | 0x0001u)) _modCombo.SelectedIndex = 0; // Ctrl+Alt
        else if (current.Modifiers == (0x0002u | 0x0004u)) _modCombo.SelectedIndex = 1; // Ctrl+Shift
        else if (current.Modifiers == (0x0001u | 0x0004u)) _modCombo.SelectedIndex = 2; // Alt+Shift
        else if (current.Modifiers == 0x0002u) _modCombo.SelectedIndex = 3; // Ctrl
        else if (current.Modifiers == 0x0001u) _modCombo.SelectedIndex = 4; // Alt
        else if (current.Modifiers == 0x0004u) _modCombo.SelectedIndex = 5; // Shift
        else _modCombo.SelectedIndex = 0;

        _keyCombo.SelectedItem = current.Hotkey;
    }

    private void ApplyAndClose()
    {
        var mods = 0u;
        switch (_modCombo.SelectedIndex)
        {
            case 0: mods = 0x0002u | 0x0001u; break; // Ctrl+Alt
            case 1: mods = 0x0002u | 0x0004u; break; // Ctrl+Shift
            case 2: mods = 0x0001u | 0x0004u; break; // Alt+Shift
            case 3: mods = 0x0002u; break; // Ctrl
            case 4: mods = 0x0001u; break; // Alt
            case 5: mods = 0x0004u; break; // Shift
        }

        var key = Keys.C;
        if (_keyCombo.SelectedItem is Keys k) key = k;

        Result = new AppSettings() { Hotkey = key, Modifiers = mods, RunAtStartup = _startupCheck.Checked };
        DialogResult = DialogResult.OK;
        Close();
    }
}
