using Microsoft.Win32;

namespace CrashDumpSetup;

public partial class Form1 : Form
{
    // 手動クラッシュダンプ (Ctrl+ScrollLock x2) を有効化するレジストリ設定。
    // USB キーボードと PS/2 キーボードの両方のドライバーに書き込む。
    // 参照: https://learn.microsoft.com/windows-hardware/drivers/debugger/generating-a-manual-crash-dump-file-from-a-keyboard
    private static readonly (string Path, Func<string> Label)[] KeyboardCrashKeys =
    {
        (@"SYSTEM\CurrentControlSet\Services\kbdhid\Parameters", () => Loc.KeyboardUsbLabel),
        (@"SYSTEM\CurrentControlSet\Services\i8042prt\Parameters", () => Loc.KeyboardPs2Label),
    };

    private const string CrashOnCtrlScrollValueName = "CrashOnCtrlScroll";

    // sysdm.cpl の [起動と回復] の [システムエラー] に相当するレジストリ設定。
    private const string CrashControlPath = @"SYSTEM\CurrentControlSet\Control\CrashControl";
    private const string DumpFileDefault = @"%SystemRoot%\MEMORY.DMP";

    private const int CrashDumpNone = 0;
    private const int CrashDumpComplete = 1;
    private const int CrashDumpKernel = 2;
    private const int CrashDumpSmall = 3;
    private const int CrashDumpAutomatic = 7;

    public Form1()
    {
        InitializeComponent();
        ApplyLocalization();
    }

    private void ApplyLocalization()
    {
        Text = Loc.FormTitle;

        titleLabel.Text = Loc.Title1;
        descriptionLabel.Text = Loc.Description1;
        statusLabel.Text = Loc.StatusChecking;
        restartNoticeLabel1.Text = Loc.RestartNotice;

        dumpTitleLabel.Text = Loc.Title2;
        dumpDescriptionLabel.Text = Loc.Description2;
        dumpStatusLabel.Text = Loc.StatusChecking;
        autoRebootCheckBox.Text = Loc.AutoRebootCheckboxText;
        restartNoticeLabel2.Text = Loc.RestartNotice;
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        RefreshStatus();
        RefreshDumpStatus();
    }

    // ----- 手動クラッシュダンプ (キーボード) -----

    private void ToggleButton_Click(object? sender, EventArgs e)
    {
        bool currentlyEnabled = IsKeyboardCrashEnabled(out _);
        bool turnOn = !currentlyEnabled;

        try
        {
            foreach (var (path, _) in KeyboardCrashKeys)
            {
                using RegistryKey key = Registry.LocalMachine.CreateSubKey(path, writable: true)
                    ?? throw new InvalidOperationException($"Unable to open registry key: {path}");
                key.SetValue(CrashOnCtrlScrollValueName, turnOn ? 1 : 0, RegistryValueKind.DWord);
            }

            MessageBox.Show(
                turnOn ? Loc.KeyboardEnabledMessage : Loc.KeyboardDisabledMessage,
                Loc.SettingsChangedTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (UnauthorizedAccessException)
        {
            ShowPermissionError();
        }
        catch (Exception ex)
        {
            ShowGenericError(ex);
        }

        RefreshStatus();
    }

    private static bool IsKeyboardCrashEnabled(out string detail)
    {
        var states = new List<string>();
        bool anyEnabled = false;

        foreach (var (path, label) in KeyboardCrashKeys)
        {
            using RegistryKey? key = Registry.LocalMachine.OpenSubKey(path, writable: false);
            object? value = key?.GetValue(CrashOnCtrlScrollValueName);
            int intValue = value is int i ? i : 0;
            bool enabled = value != null && intValue != 0;

            states.Add($"{label()}: {(enabled ? Loc.Enabled : Loc.Disabled)}");

            if (enabled) anyEnabled = true;
        }

        detail = string.Join("\r\n", states);
        return anyEnabled;
    }

    private void RefreshStatus()
    {
        bool enabled = IsKeyboardCrashEnabled(out string detail);

        statusLabel.Text = Loc.StatusPrefix + (enabled ? Loc.Enabled : Loc.Disabled);
        statusLabel.ForeColor = enabled ? Color.SeaGreen : Color.DimGray;

        detailLabel.Text = detail;
        toggleButton.Text = enabled ? Loc.ToggleDisableButton : Loc.ToggleEnableButton;
    }

    // ----- 完全メモリダンプ (起動と回復) -----

    private void DumpToggleButton_Click(object? sender, EventArgs e)
    {
        int currentDumpType = GetCrashDumpEnabled();
        bool turnOn = currentDumpType != CrashDumpComplete;
        bool autoReboot = autoRebootCheckBox.Checked;

        try
        {
            using RegistryKey key = Registry.LocalMachine.CreateSubKey(CrashControlPath, writable: true)
                ?? throw new InvalidOperationException($"Unable to open registry key: {CrashControlPath}");

            if (turnOn)
            {
                key.SetValue("CrashDumpEnabled", CrashDumpComplete, RegistryValueKind.DWord);
                key.SetValue("DumpFile", DumpFileDefault, RegistryValueKind.ExpandString);
                key.SetValue("Overwrite", 1, RegistryValueKind.DWord);
                key.SetValue("LogEvent", 1, RegistryValueKind.DWord);
            }
            else
            {
                key.SetValue("CrashDumpEnabled", CrashDumpAutomatic, RegistryValueKind.DWord);
            }

            key.SetValue("AutoReboot", autoReboot ? 1 : 0, RegistryValueKind.DWord);

            MessageBox.Show(
                turnOn ? Loc.DumpEnabledMessage : Loc.DumpDisabledMessage,
                Loc.SettingsChangedTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (UnauthorizedAccessException)
        {
            ShowPermissionError();
        }
        catch (Exception ex)
        {
            ShowGenericError(ex);
        }

        RefreshDumpStatus();
    }

    private static int GetCrashDumpEnabled()
    {
        using RegistryKey? key = Registry.LocalMachine.OpenSubKey(CrashControlPath, writable: false);
        object? value = key?.GetValue("CrashDumpEnabled");
        return value is int i ? i : CrashDumpNone;
    }

    private static string GetDumpTypeText(int value) => value switch
    {
        CrashDumpNone => Loc.DumpTypeNone,
        CrashDumpComplete => Loc.DumpTypeComplete,
        CrashDumpKernel => Loc.DumpTypeKernel,
        CrashDumpSmall => Loc.DumpTypeSmall,
        CrashDumpAutomatic => Loc.DumpTypeAutomatic,
        _ => Loc.DumpTypeUnknown(value),
    };

    private void RefreshDumpStatus()
    {
        using RegistryKey? key = Registry.LocalMachine.OpenSubKey(CrashControlPath, writable: false);

        int dumpType = GetCrashDumpEnabled();
        bool logEvent = (key?.GetValue("LogEvent") as int?) != 0;
        // AutoReboot が未設定の場合は Windows の既定値 (有効) とみなす。
        bool autoReboot = (key?.GetValue("AutoReboot") as int? ?? 1) != 0;
        bool overwrite = (key?.GetValue("Overwrite") as int?) != 0;
        string dumpFile = key?.GetValue("DumpFile") as string ?? Loc.DumpFileUnset;

        bool enabled = dumpType == CrashDumpComplete;

        dumpStatusLabel.Text = Loc.DumpStatusPrefix + GetDumpTypeText(dumpType);
        dumpStatusLabel.ForeColor = enabled ? Color.SeaGreen : Color.DimGray;

        dumpDetailLabel.Text =
            $"{Loc.LogEventLabel}{(logEvent ? Loc.Enabled : Loc.Disabled)}\r\n" +
            $"{Loc.AutoRebootLabel}{(autoReboot ? Loc.Enabled : Loc.Disabled)}\r\n" +
            $"{Loc.OverwriteLabel}{(overwrite ? Loc.Enabled : Loc.Disabled)}\r\n" +
            $"{Loc.DumpFileLabel}{dumpFile}";

        autoRebootCheckBox.Checked = autoReboot;
        dumpToggleButton.Text = enabled ? Loc.ToggleDisableButton : Loc.ToggleEnableButton;
    }

    private static void ShowPermissionError()
    {
        MessageBox.Show(
            Loc.PermissionErrorMessage,
            Loc.PermissionErrorTitle,
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private static void ShowGenericError(Exception ex)
    {
        MessageBox.Show(
            Loc.ErrorMessagePrefix + ex.Message,
            Loc.ErrorTitle,
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
