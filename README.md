# Slendytubbies II

<!-- sl-downloads -->
## Download latest version · v1.0.1

**[PC · Windows x64 (ZIP)](https://github.com/yeroi/Slendytubbies-2-PS3/releases/download/v1.0.1/Slendytubbies-2-PS3-v1.0.1-Win64.zip)**  |  **[PS3 · Signed PKG](https://github.com/yeroi/Slendytubbies-2-PS3/releases/download/v1.0.1/Slendytubbies-2-PS3-v1.0.1-Unity-PS3_SIGNED.pkg)**

[All release files](https://github.com/yeroi/Slendytubbies-2-PS3/releases/latest) · [Changelog](CHANGELOG.md)
<!-- /sl-downloads -->

Community project for PlayStation 3 and Windows x64. This is an experimental port, not an official release.

## Play

Extract the entire Windows ZIP before launching the game. On PS3, installing a package with the same title ID may replace an existing installation. Console startup and cross-platform play still need verification.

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
