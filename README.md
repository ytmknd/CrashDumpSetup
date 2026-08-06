# CrashDumpSetup

A small Windows GUI tool to toggle manual crash dump (Ctrl+ScrollLock) and
complete memory dump (Startup and Recovery) registry settings.

## Features

- **Manual crash dump via keyboard** — enable/disable generating a crash
  dump (BSOD) from the keyboard. Applies the setting to both USB (`kbdhid`)
  and PS/2 (`i8042prt`) keyboard drivers. Two mutually exclusive trigger
  methods are available:
  - **Default** — hold the right **Ctrl** key and press **Scroll Lock**
    twice.
  - **Custom** — hold the right **Shift** key and press **Escape** twice.
    Intended for laptops that lack a dedicated Scroll Lock key (or where
    Fn-key behavior makes it unreliable).
- **Complete memory dump** — equivalent to the *Startup and Recovery*
  dialog reachable from `sysdm.cpl` → *Advanced* → *Settings*. Sets
  "Write debugging information" to *Complete memory dump*, writes to
  `%SystemRoot%\MEMORY.DMP`, overwrites any existing file, logs an event to
  the System log, and lets you choose whether Windows should automatically
  restart after a failure.
- Shows the current state of every setting on screen, with an on-screen
  notice that a restart is required for changes to take effect.
- UI and messages are localized: Japanese when Windows' display language is
  Japanese, English otherwise.

## Requirements

- Windows 10/11 (x64)
- Administrator privileges — the app requests elevation via UAC on launch,
  since it writes to `HKEY_LOCAL_MACHINE`.

## Usage

1. Run `CrashDumpSetup.exe` and approve the UAC prompt.
2. Use the **first section** to enable the keyboard-triggered manual crash
   dump, choosing either the default (Ctrl+Scroll Lock) or custom
   (Shift+Escape) key combination. Enabling one automatically disables the
   other.
3. Use the **second section** to enable/disable complete memory dump, and
   check/uncheck **Automatically restart** as needed (recommended off while
   testing).
4. Restart Windows for the changes to take effect.

## Registry values changed

| Setting | Key | Value |
|---|---|---|
| Manual crash dump, default (USB keyboard) | `HKLM\SYSTEM\CurrentControlSet\Services\kbdhid\Parameters` | `CrashOnCtrlScroll` (DWORD) |
| Manual crash dump, default (PS/2 keyboard) | `HKLM\SYSTEM\CurrentControlSet\Services\i8042prt\Parameters` | `CrashOnCtrlScroll` (DWORD) |
| Manual crash dump, custom trigger key (USB keyboard) | `HKLM\SYSTEM\CurrentControlSet\Services\kbdhid\crashdump` | `Dump1Keys` = `0x01` (right Shift), `Dump2Key` = `110` (Escape) — both DWORD |
| Manual crash dump, custom trigger key (PS/2 keyboard) | `HKLM\SYSTEM\CurrentControlSet\Services\i8042prt\crashdump` | `Dump1Keys` = `0x01` (right Shift), `Dump2Key` = `110` (Escape) — both DWORD |
| Debug information type | `HKLM\SYSTEM\CurrentControlSet\Control\CrashControl` | `CrashDumpEnabled` (DWORD) |
| Dump file path | `HKLM\SYSTEM\CurrentControlSet\Control\CrashControl` | `DumpFile` (REG_EXPAND_SZ) |
| Overwrite existing dump file | `HKLM\SYSTEM\CurrentControlSet\Control\CrashControl` | `Overwrite` (DWORD) |
| Log an event to the System log | `HKLM\SYSTEM\CurrentControlSet\Control\CrashControl` | `LogEvent` (DWORD) |
| Automatically restart | `HKLM\SYSTEM\CurrentControlSet\Control\CrashControl` | `AutoReboot` (DWORD) |

`Dump1Keys`/`Dump2Key` require `CrashOnCtrlScroll` to be disabled (`0`) to take
effect, so the app clears one trigger's registry values whenever the other is
enabled. `Dump2Key` is an index into the keyboard driver's internal
`keyToScanTbl` scan-code table; `110` is the entry for the Escape key. See
[Forcing a System Crash from the Keyboard](https://learn.microsoft.com/en-us/windows-hardware/drivers/debugger/forcing-a-system-crash-from-the-keyboard)
for the full key/value reference.

## Building from source

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/) on Windows.

```
dotnet publish -c Release -r win-x64 --self-contained true
```

The published, self-contained single-file executable is written to
`bin\Release\net10.0-windows\win-x64\publish\CrashDumpSetup.exe`.

## License

[MIT](LICENSE)
