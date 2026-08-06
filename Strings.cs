using System.Globalization;

namespace CrashDumpSetup;

/// <summary>
/// Windows の表示言語 (CurrentUICulture) が日本語かどうかで、
/// 日本語 / 英語のメッセージを出し分けるための文字列定義。
/// </summary>
internal static class Loc
{
    public static readonly bool Ja =
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("ja", StringComparison.OrdinalIgnoreCase);

    public static string FormTitle => Ja ? "手動クラッシュダンプ設定" : "Manual Crash Dump Settings";

    // ----- セクション1: キーボードによる手動クラッシュダンプ -----

    public static string Title1 => Ja
        ? "手動クラッシュダンプ生成の設定"
        : "Manual Crash Dump Generation Settings";

    public static string Description1 => Ja
        ? "右 Ctrl キーを押しながら Scroll Lock キーを 2 回押すことで、\r\nクラッシュダンプ(青画面)を手動生成できるようにします。\r\n(レジストリ CrashOnCtrlScroll を設定します。要管理者権限)"
        : "Hold the right Ctrl key and press Scroll Lock twice to\r\nmanually trigger a crash dump (blue screen).\r\n(Sets the CrashOnCtrlScroll registry value. Requires admin rights.)";

    public static string StatusChecking => Ja ? "現在の状態を確認中..." : "Checking current status...";
    public static string StatusPrefix => Ja ? "現在の状態: " : "Current status: ";
    public static string Enabled => Ja ? "有効" : "Enabled";
    public static string Disabled => Ja ? "無効" : "Disabled";
    public static string ToggleEnableButton => Ja ? "有効にする" : "Enable";
    public static string ToggleDisableButton => Ja ? "無効にする" : "Disable";

    public static string KeyboardUsbLabel => Ja ? "USB キーボード (kbdhid)" : "USB keyboard (kbdhid)";
    public static string KeyboardPs2Label => Ja ? "PS/2 キーボード (i8042prt)" : "PS/2 keyboard (i8042prt)";

    public static string RestartNotice => Ja
        ? "※ 設定を反映するには Windows の再起動が必要です"
        : "* A Windows restart is required to apply this setting.";

    // ----- セクション2: 完全メモリダンプ (起動と回復) -----

    public static string Title2 => Ja
        ? "完全メモリダンプの設定(起動と回復)"
        : "Complete Memory Dump Settings (Startup and Recovery)";

    public static string Description2 => Ja
        ? "sysdm.cpl の [起動と回復] と同等の設定です。\r\nデバッグ情報の書き込みを「完全メモリダンプ」にし、\r\n%SystemRoot%\\MEMORY.DMP に上書き保存します。\r\n(ページファイルが物理メモリ+1MB以上必要です)"
        : "Equivalent to the [Startup and Recovery] settings in sysdm.cpl.\r\nSets 'Write debugging information' to Complete memory dump\r\nand overwrites %SystemRoot%\\MEMORY.DMP.\r\n(Requires a page file at least as large as physical RAM + 1MB.)";

    public static string DumpStatusPrefix => Ja ? "デバッグ情報の書き込み: " : "Write debugging information: ";

    public static string DumpTypeNone => Ja ? "なし" : "None";
    public static string DumpTypeComplete => Ja ? "完全メモリダンプ" : "Complete memory dump";
    public static string DumpTypeKernel => Ja ? "カーネルメモリダンプ" : "Kernel memory dump";
    public static string DumpTypeSmall => Ja ? "小メモリダンプ" : "Small memory dump";
    public static string DumpTypeAutomatic => Ja ? "自動メモリダンプ" : "Automatic memory dump";
    public static string DumpTypeUnknown(int value) => Ja ? $"不明 ({value})" : $"Unknown ({value})";

    public static string LogEventLabel => Ja ? "システムログにイベントを書き込む: " : "Write an event to the system log: ";
    public static string AutoRebootLabel => Ja ? "自動的に再起動する: " : "Automatically restart: ";
    public static string OverwriteLabel => Ja ? "既存のファイルに上書きする: " : "Overwrite any existing file: ";
    public static string DumpFileLabel => Ja ? "ダンプファイル: " : "Dump file: ";
    public static string DumpFileUnset => Ja ? "(未設定)" : "(not set)";

    public static string AutoRebootCheckboxText => Ja
        ? "自動的に再起動する (検証時は無効を推奨)"
        : "Automatically restart (recommended: off while testing)";

    // ----- ダイアログ -----

    public static string SettingsChangedTitle => Ja ? "設定を変更しました" : "Settings changed";

    public static string KeyboardEnabledMessage => Ja
        ? "手動クラッシュダンプ生成を有効にしました。\n設定を反映するには再起動してください。"
        : "Manual crash dump generation has been enabled.\nPlease restart to apply the setting.";

    public static string KeyboardDisabledMessage => Ja
        ? "手動クラッシュダンプ生成を無効にしました。\n設定を反映するには再起動してください。"
        : "Manual crash dump generation has been disabled.\nPlease restart to apply the setting.";

    public static string DumpEnabledMessage => Ja
        ? "完全メモリダンプを有効にしました。\n設定を反映するには再起動してください。"
        : "Complete memory dump has been enabled.\nPlease restart to apply the setting.";

    public static string DumpDisabledMessage => Ja
        ? "完全メモリダンプを無効にし、自動メモリダンプ(既定)に戻しました。\n設定を反映するには再起動してください。"
        : "Complete memory dump has been disabled and reverted to Automatic memory dump (default).\nPlease restart to apply the setting.";

    public static string PermissionErrorTitle => Ja ? "権限エラー" : "Permission error";

    public static string PermissionErrorMessage => Ja
        ? "レジストリを変更する権限がありません。管理者として実行してください。"
        : "You do not have permission to modify the registry. Please run as administrator.";

    public static string ErrorTitle => Ja ? "エラー" : "Error";

    public static string ErrorMessagePrefix => Ja
        ? "設定の変更に失敗しました。\n"
        : "Failed to change the setting.\n";
}
