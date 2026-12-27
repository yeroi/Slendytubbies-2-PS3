# Slendytubbies II

**[Download latest version](https://github.com/yeroi/Slendytubbies-2-PS3/releases/latest)** · [Changelog](CHANGELOG.md)

Community project for PlayStation 3 and Windows x64. This is an experimental port, not an official release.

## Play

Choose **Win64.zip** in Releases and extract the entire folder before launching the executable. The **Unity-PS3.pkg** asset is the Unity export. A separately signed package, if available, is listed separately. Installing the same title ID can replace an existing installation. Console startup and cross-platform play still need verification.

## Open in Unity

1. Download **Source code (zip)** from the release or clone the repository.
2. Extract it and open the directory containing **Assets** and **ProjectSettings** with Unity **5.4.0b3**. Let Unity rebuild its Library on the first launch.
3. In Build Settings, open the first enabled scene and switch to the Windows standalone target for local play. Preserve the scene order and the included .meta files.
4. PS3 builds require your own compatible platform module, SDK and local packaging configuration. Place your own DLCconfig.txt under Assets/PS3 Submission Package before exporting. Build output, temporary data and local credentials are excluded from the project.

### Photon

Use one Photon Realtime application for all editions. Matchmaking separates different game versions. For an online session, use the same edition and version, select Europe and compare the short channel code on each device. Private rooms may require a code.

Copy `SL1.CFG.example` to `SL1.CFG` next to the executable on Windows or at the root of a USB drive on PS3. Enter your own App ID. The optional player name accepts up to 16 letters, numbers, underscores or hyphens. The checked-in source leaves the default App ID blank.

## Credits

Slendytubbies belongs to its respective owners. Controller prompts come from [Gamepad Prompt Asset Pack](https://github.com/AL2009man/Gamepad-Prompt-Asset-Pack) by Al. Lopez. The [MIT license](Assets/DS3-LICENSE.txt) applies to the icons only.
