# Packaging

ECWP Winch Data is built with Avalonia on .NET 10 and runs on Windows, macOS and Linux.
The program keeps its settings (`ecwp_dataconf.txt`, `ProcessConfig.txt`) and crash log
(`ECWPDataCrashLog.txt`) in the user's application data folder, since the program's own
folder can't be written once installed:

| System | Folder |
| --- | --- |
| Windows | `%LOCALAPPDATA%\ECWP Winch Data` |
| macOS | `~/Library/Application Support/ECWP Winch Data` |
| Linux | `~/.local/share/ECWP Winch Data` |

Settings left in the program's folder by an earlier version are copied there on first use.
Winch logs go where each winch's configuration says; when no folder has been chosen, in
`ECWP Winch Data` in the user's Documents folder.

## macOS

From the repository's root, with the .NET 10 SDK:

    packaging/macos/build-app.sh            # Apple silicon, into dist/
    packaging/macos/build-app.sh osx-x64    # Intel

This makes `dist/ECWP Winch Data.app`, self-contained and signed ad hoc: it runs on the Mac
that built it. Other Macs' Gatekeeper will refuse it until it is signed with an Apple
Developer ID and notarized (the script's header has the commands).

## Linux

    dotnet publish ECWP_Winch_Data_Program.Desktop -c Release -r linux-x64 --self-contained true -o out
    sudo cp -R out /opt/ecwp-winch-data
    sudo cp packaging/linux/ecwp-winch-data.desktop /usr/share/applications/
    sudo cp packaging/linux/ecwp-winch-data.png /usr/share/icons/hicolor/256x256/apps/

Use `linux-arm64` on ARM computers. Serial ports (`/dev/ttyUSB0`, `/dev/ttyS0`) need the user
in the `dialout` group: `sudo usermod -aG dialout $USER`, then log in again.
