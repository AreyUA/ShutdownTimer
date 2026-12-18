<div align="center">

# ⏱ ShutdownTimer

**Your PC. Your schedule.**

A lightweight, portable Windows utility that lets you shut down your computer automatically — on your terms.

Four visual themes · English & Ukrainian · GUI & CMD · No installation

[**Download v0.2.1 (ZIP)**](downloads/ShutdownTimer_v0.2.1.zip?raw=true) · [Desktop EXE](downloads/ShutdownTimer.exe?raw=true) · [Console CMD](ShutdownTimer.cmd?raw=true)

</div>

## Choose your look

Switch between four distinctly styled countdown displays without restarting the app.

| Midnight | Cyber | Fluent | Gaming |
| :---: | :---: | :---: | :---: |
| <img src="screenshots/midnight.png" width="210" alt="Midnight theme"> | <img src="screenshots/cyber.png" width="210" alt="Cyber theme"> | <img src="screenshots/fluent.png" width="210" alt="Fluent theme"> | <img src="screenshots/gaming.png" width="210" alt="Gaming theme"> |
| Dark blue · circular progress | Neon green · digital countdown | Light violet · circular progress | Amber · segmented gauge |

## Features

- **Set your own countdown:** choose hours and minutes, or select a 30-minute, 1-hour, 2-hour or 4-hour preset.
- **See the remaining time:** a clear countdown with a visual progress indicator.
- **Choose your language:** English and Ukrainian are supported. System mode detects the Windows interface language automatically; other languages fall back to English. The desktop app also offers manual language selection.
- **Make it yours:** save the selected theme and language between sessions.
- **Close the app without stopping the timer:** Windows manages the scheduled shutdown.
- **Cancel when plans change:** cancel the scheduled shutdown before the countdown ends.
- **Two editions:** use the portable graphical application or the standalone command-line script.

## Quick start

1. Download [ShutdownTimer_v0.2.1.zip](downloads/ShutdownTimer_v0.2.1.zip?raw=true) and extract it.
2. Open `ShutdownTimer.exe` for the graphical application, or `ShutdownTimer.cmd` for the console version.
3. Choose a duration, select **Start timer**, and confirm.
4. To stop a scheduled shutdown, select **Cancel shutdown** before the timer expires.

| Edition | Requirements |
| --- | --- |
| Desktop EXE | Windows 10/11, .NET Framework 4.x |
| Console CMD | Windows 10/11, Windows PowerShell |

No installer or internet connection is required.

> **Important:** Windows' native shutdown command with a positive timeout can force running applications to close. Save your work before starting the timer. ShutdownTimer asks for confirmation before scheduling. External cancellation can leave the GUI's displayed countdown stale; use Cancel to clear it.

## Windows SmartScreen notice

ShutdownTimer is currently unsigned and is a new application with limited download reputation. Microsoft Defender SmartScreen may display “Windows protected your PC” or identify the executable as an unrecognized application. This reputation warning alone is not a malware verdict.

Download only from this repository, review the source, and scan the file with your security software. Do not disable Microsoft Defender or SmartScreen. If you are confident you have verified the file and trust its source, Windows may offer **More info → Run anyway**.

A trusted code-signing certificate may reduce warnings as publisher reputation builds; it does not guarantee that a new download will be warning-free. Microsoft explains this in its [SmartScreen reputation guidance](https://learn.microsoft.com/windows/apps/package-and-deploy/smartscreen-reputation).

## Build from source

Run `build.cmd` from the repository root. The script compiles `ShutdownTimer.cs` and runs safe timer calculation and menu-switching tests. These tests never trigger an actual shutdown.

## What's new in v0.2.1

- Fixed a context menu exception when switching themes or languages.
- Tested 21 consecutive theme and language selections without the exception.
- Updated the console's system language detection.

## Feedback

Found a bug or have an idea? Open an [issue](https://github.com/AreyUA/ShutdownTimer/issues) and describe what happened, including your Windows version and selected theme.


