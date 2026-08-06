using Microsoft.Win32;

namespace CrashDumpSetup;

public partial class Form1 : Form
{
    // 手動クラッシュダンプを有効化するレジストリ設定。
    // 既定: 右Ctrl+ScrollLock x2 (CrashOnCtrlScroll)
    // カスタム: crashdump サブキーの Dump1Keys/Dump2Key で任意のキーに変更可能
    // USB キーボードと PS/2 キーボードの両方のドライバーに書き込む。
    // 参照: https://learn.microsoft.com/windows-hardware/drivers/debugger/forcing-a-system-crash-from-the-keyboard
    private static readonly (string ParametersPath, string CrashdumpPath, Func<string> Label)[] KeyboardCrashKeys =
    {
        (@"SYSTEM\CurrentControlSet\Services\kbdhid\Parameters", @"SYSTEM\CurrentControlSet\Services\kbdhid\crashdump", () => Loc.KeyboardUsbLabel),
        (@"SYSTEM\CurrentControlSet\Services\i8042prt\Parameters", @"SYSTEM\CurrentControlSet\Services\i8042prt\crashdump", () => Loc.KeyboardPs2Label),
    };

    private const string CrashOnCtrlScrollValueName = "CrashOnCtrlScroll";
    private const string Dump1KeysValueName = "Dump1Keys";
    private const string Dump2KeyValueName = "Dump2Key";

    // Dump1Keys のビットマップ値: 0x01 = 右 Shift キー。
    private const int CustomDump1Keys = 0x01;
    // Dump2Key はキーボードドライバの keyToScanTbl 上のインデックス。
    // インデックス 110 のスキャンコードは 0x01 (Escape キー) に対応する。
    private const int CustomDump2Key = 110;

    private enum KeyboardCrashMode { Disabled, Default, Custom }

    // sysdm.cpl の [起動と回復] の [システムエラー] に相当するレジストリ設定。
    private const string CrashControlPath = @"SYSTEM\CurrentControlSet\Control\CrashControl";
    private const string DumpFileDefault = @"%SystemRoot%\MEMORY.DMP";

    private const int CrashDumpNone = 0;
    private const int CrashDumpComplete = 1;
    private const int CrashDumpKernel = 2;
    private const int CrashDumpSmall = 3;
    private const int CrashDumpAutomatic = 7;

    // RefreshDumpStatus() がレジストリの値をチェックボックスに反映する際、
    // AutoRebootCheckBox_CheckedChanged による書き込みが再発火しないようにする。
    private bool _suppressAutoRebootEvent;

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
        KeyboardCrashMode mode = GetOverallKeyboardCrashMode(out _);
        bool turnOn = mode != KeyboardCrashMode.Default;

        try
        {
            foreach (var (parametersPath, crashdumpPath, _) in KeyboardCrashKeys)
            {
                using RegistryKey paramsKey = Registry.LocalMachine.CreateSubKey(parametersPath, writable: true)
                    ?? throw new InvalidOperationException($"Unable to open registry key: {parametersPath}");
                paramsKey.SetValue(CrashOnCtrlScrollValueName, turnOn ? 1 : 0, RegistryValueKind.DWord);

                if (turnOn)
                {
                    // 既定キーとカスタムキーは併用できないため、カスタム設定が残っていれば消しておく。
                    using RegistryKey? dumpKey = Registry.LocalMachine.OpenSubKey(crashdumpPath, writable: true);
                    dumpKey?.DeleteValue(Dump1KeysValueName, throwOnMissingValue: false);
                    dumpKey?.DeleteValue(Dump2KeyValueName, throwOnMissingValue: false);
                }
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

    private void CustomToggleButton_Click(object? sender, EventArgs e)
    {
        KeyboardCrashMode mode = GetOverallKeyboardCrashMode(out _);
        bool turnOn = mode != KeyboardCrashMode.Custom;

        try
        {
            foreach (var (parametersPath, crashdumpPath, _) in KeyboardCrashKeys)
            {
                // Dump1Keys/Dump2Key によるカスタムキーを使う場合、
                // CrashOnCtrlScroll は無効化する必要がある (Microsoft公式ドキュメントの要件)。
                using RegistryKey paramsKey = Registry.LocalMachine.CreateSubKey(parametersPath, writable: true)
                    ?? throw new InvalidOperationException($"Unable to open registry key: {parametersPath}");
                paramsKey.SetValue(CrashOnCtrlScrollValueName, 0, RegistryValueKind.DWord);

                using RegistryKey dumpKey = Registry.LocalMachine.CreateSubKey(crashdumpPath, writable: true)
                    ?? throw new InvalidOperationException($"Unable to open registry key: {crashdumpPath}");

                if (turnOn)
                {
                    dumpKey.SetValue(Dump1KeysValueName, CustomDump1Keys, RegistryValueKind.DWord);
                    dumpKey.SetValue(Dump2KeyValueName, CustomDump2Key, RegistryValueKind.DWord);
                }
                else
                {
                    dumpKey.DeleteValue(Dump1KeysValueName, throwOnMissingValue: false);
                    dumpKey.DeleteValue(Dump2KeyValueName, throwOnMissingValue: false);
                }
            }

            MessageBox.Show(
                turnOn ? Loc.CustomEnabledMessage : Loc.CustomDisabledMessage,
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

    private static KeyboardCrashMode GetDriverKeyboardCrashMode(string parametersPath, string crashdumpPath)
    {
        using RegistryKey? paramsKey = Registry.LocalMachine.OpenSubKey(parametersPath, writable: false);
        int crashOnCtrlScroll = paramsKey?.GetValue(CrashOnCtrlScrollValueName) as int? ?? 0;
        if (crashOnCtrlScroll != 0) return KeyboardCrashMode.Default;

        using RegistryKey? dumpKey = Registry.LocalMachine.OpenSubKey(crashdumpPath, writable: false);
        int dump1 = dumpKey?.GetValue(Dump1KeysValueName) as int? ?? 0;
        int dump2 = dumpKey?.GetValue(Dump2KeyValueName) as int? ?? 0;
        return dump1 == CustomDump1Keys && dump2 == CustomDump2Key
            ? KeyboardCrashMode.Custom
            : KeyboardCrashMode.Disabled;
    }

    private static string KeyboardCrashModeText(KeyboardCrashMode mode) => mode switch
    {
        KeyboardCrashMode.Default => Loc.ModeDefault,
        KeyboardCrashMode.Custom => Loc.ModeCustom,
        _ => Loc.Disabled,
    };

    private static KeyboardCrashMode GetOverallKeyboardCrashMode(out string detail)
    {
        var states = new List<string>();
        KeyboardCrashMode overall = KeyboardCrashMode.Disabled;

        foreach (var (parametersPath, crashdumpPath, label) in KeyboardCrashKeys)
        {
            KeyboardCrashMode mode = GetDriverKeyboardCrashMode(parametersPath, crashdumpPath);
            states.Add($"{label()}: {KeyboardCrashModeText(mode)}");

            if (mode == KeyboardCrashMode.Default)
            {
                overall = KeyboardCrashMode.Default;
            }
            else if (mode == KeyboardCrashMode.Custom && overall != KeyboardCrashMode.Default)
            {
                overall = KeyboardCrashMode.Custom;
            }
        }

        detail = string.Join("\r\n", states);
        return overall;
    }

    private void RefreshStatus()
    {
        KeyboardCrashMode mode = GetOverallKeyboardCrashMode(out string detail);

        statusLabel.Text = Loc.StatusPrefix + KeyboardCrashModeText(mode);
        statusLabel.ForeColor = mode == KeyboardCrashMode.Disabled ? Color.DimGray : Color.SeaGreen;

        detailLabel.Text = detail;
        toggleButton.Text = mode == KeyboardCrashMode.Default ? Loc.ToggleDefaultDisableButton : Loc.ToggleDefaultEnableButton;
        customToggleButton.Text = mode == KeyboardCrashMode.Custom ? Loc.ToggleCustomDisableButton : Loc.ToggleCustomEnableButton;
    }

    // ----- 完全メモリダンプ (起動と回復) -----

    private void DumpToggleButton_Click(object? sender, EventArgs e)
    {
        int currentDumpType = GetCrashDumpEnabled();
        bool turnOn = currentDumpType != CrashDumpComplete;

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

    private void AutoRebootCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        if (_suppressAutoRebootEvent) return;

        try
        {
            using RegistryKey key = Registry.LocalMachine.CreateSubKey(CrashControlPath, writable: true)
                ?? throw new InvalidOperationException($"Unable to open registry key: {CrashControlPath}");
            key.SetValue("AutoReboot", autoRebootCheckBox.Checked ? 1 : 0, RegistryValueKind.DWord);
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

        _suppressAutoRebootEvent = true;
        autoRebootCheckBox.Checked = autoReboot;
        _suppressAutoRebootEvent = false;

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
