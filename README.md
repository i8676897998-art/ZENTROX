# ZENTROX

Windows 11 desktop launcher built with WinUI 3.

## Current prototype
- Settings saved as JSON in `%LOCALAPPDATA%\\ZENTROX\\settings.json`.
- FPS counter counts rendered frames of the ZENTROX UI. It does **not** measure FPS inside external games.
- Key-binding capture and a draggable control-layout canvas are available under **Управление**.
- FPS limit and resolution are currently saved profile settings; they do not impose a frame cap or change an external application's display mode.

## Build
Requires Windows 11, .NET 8 SDK, and Visual Studio 2022 with the Windows App SDK / WinUI 3 workload.
