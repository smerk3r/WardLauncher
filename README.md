# WardLauncher

Windows Minecraft launcher built with C# and WPF.

## Foundation 0.1.0
- Dark WPF interface with purple accent.
- Persistent settings under %AppData%/WardLauncher.
- User-selectable game directory.
- Russian, English and Estonian UI language choices.
- Home, versions, mods, settings and Ely.by account navigation.

**Important:** Minecraft downloading/launching, Java provisioning, mod-loader installation, Ely.by OAuth and self-updating are not yet implemented. The Play button currently reports this status rather than pretending the game launched.

## Requirements
- Windows 10/11 x64
- .NET 8 SDK

## Build
Run dotnet restore, then dotnet build -c Release.

## Planned
1. Minecraft manifest, assets/libraries and Java runtime provisioning.
2. Vanilla, Fabric, Forge and NeoForge profiles.
3. Ely.by OAuth using a registered OAuth client; do not commit secrets.
4. Per-profile mods, resource packs, shaders and separate game directories.
5. Safe self-update with rollback and preserved user data.
6. Per-user Windows Setup installer and desktop shortcut.
