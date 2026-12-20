# DeskSwitch

A lightweight Windows system-tray utility that lets you switch virtual desktops by holding the **middle mouse button** and dragging left or right — just like a four-finger swipe on a trackpad.

## Features

- **Natural / Swipe gesture (default)**: Drag **left** to switch to the right desktop, drag **right** to switch to the left desktop (can be switched to directional mode in Settings).
- **Vertical gestures (enabled by default)**: Drag **up** to open **Task View** (`Win + Tab`), drag **down** to **Show Desktop** (`Win + D`). Can be toggled off in Settings.
- **Normal middle-click preserved**: Quick middle-clicks (opening/closing browser tabs, taskbar new window, etc.) still work normally.
- **Drag threshold**: Configurable horizontal distance (`20–300 px`, default `80 px`).
- **System tray icon**: Shows active (blue) or paused (gray) status with quick **Enabled** toggle, **Settings...**, and **Exit**.
- **Saved settings**: Automatically persisted in `%AppData%\DeskSwitch\settings.xml`.
- **Single-instance & zero external dependencies**: Tiny standalone `.exe` compiled using Windows' built-in .NET Framework compiler.

## Running

Double-click `DeskSwitch.exe`. A blue icon will appear in your Windows system tray (click the `^` overflow chevron in the taskbar if hidden).

- **Right-click** the tray icon to toggle **Enabled**, open **Settings...**, or **Exit**.
- **Double-click** the tray icon to open **Settings...** directly.

## Rebuilding

Run from PowerShell in this directory:

```powershell
.\build.ps1
```

## Notes

- Make sure you have at least two Windows virtual desktops created (`Win + Tab` → **New desktop**) to see switching in action.
- Due to Windows UIPI security rules, if the currently focused window is running as Administrator (e.g., Task Manager), Windows blocks synthetic `Ctrl + Win + Left/Right` hotkeys sent from a non-elevated app. Running `DeskSwitch.exe` as Administrator resolves that if needed.
