# Privacy Screen

A Windows app that covers every monitor with a black screen, and blocks the mouse and keyboard, until you type **unlock**. It works through remote desktop connections too. The caption and the unlock word can be changed.

## Download

[Latest release](https://github.com/TheoGibbons/privacy-screen/releases/latest) — `PrivacyScreen-Windows-x64.exe`, a single file with nothing to install

## Repo

https://github.com/TheoGibbons/privacy-screen

## What it does

Launch `PrivacyScreen.exe` to immediately cover all monitors with the same black screen and small centered **type unlock** caption as the Remote Desktop app.

Type **unlock** locally or through a remote desktop connection to restore the desktop and close the app. No Enter is needed; capitalization does not matter. Type the letters consecutively, with less than five seconds between letters. Other local and remote keyboard and mouse input is suppressed, and standard Windows cursors are hidden until privacy ends. Remote virtual key events and Unicode text input are both supported.

The executable is self-contained for Windows x64: copy just the `.exe` to another PC; no .NET installation is needed. It requires Windows 10 version 2004 or newer, or Windows 11. A second launch exits silently if privacy is already running. Releases aren't signed, so Windows SmartScreen may warn the first time you run one: choose **More info**, then **Run anyway**.

The app adapts to monitor changes and exits when Windows locks or logs off. It reapplies hidden cursors when Windows settings change and once a second to recover from silent cursor scheme reloads. A hidden helper process, launched from the same executable, restores the cursor scheme if the main process crashes. No networking, remote desktop setup, installation, or startup registration is involved.

The black screen and caption are included in desktop capture, so remote desktop viewers see the privacy screen until they type **unlock**. The Remote Desktop app's input tag does not grant access to the covered desktop. This is a visual privacy cover, not a password lock: secure desktops such as Ctrl+Alt+Del and UAC, other topmost windows, separate Windows sessions, and applications using raw input are outside its normal desktop coverage or input hooks.

## Choosing the caption and the unlock word

```powershell
PrivacyScreen.exe --caption "Back in 5 minutes" --unlock open
```

| Argument | Default | What it does |
|---|---|---|
| `--caption "<text>"` | `type unlock` | The text in the middle of each monitor. `--caption ""` leaves the screen plain black. |
| `--unlock <word>` | `unlock` | The word that removes the screen. Letters A–Z and digits 0–9 only, up to 32, any case; number pad digits count. With `--unlock` alone, the caption becomes `type <word>`. |

Both are optional. An unknown argument or an invalid word shows an error, and the screen isn't covered.

### From a shortcut

1. Right-click the desktop and choose **New > Shortcut**.
2. For the location, enter the path to the `.exe` in quotes, followed by the arguments:

   ```text
   "C:\Tools\PrivacyScreen-Windows-x64.exe" --caption "Back in 5 minutes" --unlock open
   ```

3. Name the shortcut and choose **Finish**.

To start it with a key combination, right-click the shortcut, choose **Properties**, click in **Shortcut key** and press the keys, such as Ctrl+Alt+P. Windows only honours a shortcut key for shortcuts on the desktop or in the Start menu.

## Build

With the .NET 10 SDK installed on Windows:

```powershell
./build.ps1
```

The only published file is `dist\PrivacyScreen.exe`. `./build.ps1 -Version 1.2.3` also stamps the version. The privacy overlay, input policy, input hooks, and cursor restoration implementation were adapted from `remote-desktop\windows\RemoteDesktopWin`.

The executable includes a monitor-and-lock icon for Windows Explorer and shortcuts. To regenerate the icon, run `./tools/generate-icon.ps1`, then rebuild with `./build.ps1`.

## Verify

```powershell
dotnet run --project tests/PrivacyScreen.Tests
dotnet run --project tests/PrivacyScreen.Tests -- --native-smoke
dotnet run --project tests/PrivacyScreen.Tests -- --published-smoke dist/PrivacyScreen.exe
```

The first command checks local and remote Unicode unlock recognition, custom unlock words and the command-line options, without covering the desktop. The optional native check briefly covers the monitors, suppresses input, and hides the cursor. It verifies that capture shows the privacy screen, all tagged and untagged input is blocked, local and remote unlock work, and cursors are restored after normal or abrupt exits. The published check launches the actual single-file executable, verifies captured monitor coverage and duplicate-launch rejection, terminates it to check the bundled cursor recovery helper, then launches it again and types **unlock** using the same Unicode input format as the Remote Desktop app.

## Releasing

Push a tag such as `v1.2.3`. The [release workflow](.github/workflows/release.yml) runs the unit tests, builds the executable and publishes `PrivacyScreen-Windows-x64.exe` with a `SHA256SUMS.txt` to a GitHub release:

```bash
git tag v1.2.3
git push origin v1.2.3
```

Running the workflow by hand from the Actions tab tests and builds a branch without publishing anything.
