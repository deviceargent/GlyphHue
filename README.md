![GlyphHue: your Windows accent color, in the places Windows forgot](docs/banner.png)

# GlyphHue

GlyphHue applies your Windows accent color to File Explorer icons and to the classic controls that Windows 11 leaves blue. It runs in the background and updates the colors when you change your accent.

It builds on the ideas and work of **[krlvm](https://github.com/krlvm)**, the author of [AccentColorizer](https://github.com/krlvm/AccentColorizer) and [AccentColorizer-E11](https://github.com/krlvm/AccentColorizer-E11). See [Credits](#credits).

<img src="docs/screenshot.png" width="504" alt="GlyphHue window with switches for File Explorer icons, classic Windows controls, progress bars and starting with Windows, plus a language list">

## Features

- **Custom accent color**: pick any color in the app instead of following the Windows accent, and switch back to the Windows color at any time.
- **File Explorer icons**: recolors the command bar and menu icons. Switch it off and the original icons come back.
- **Classic Windows controls**: recolors the buttons, fields, lists and menus of older apps, in memory only.
- **Progress bars**: optional and off by default, because it makes errors harder to tell from normal progress.
- **Starts with Windows** and stays in the background. Open GlyphHue again to bring its window back.
- **7 languages**: English, Polish, German, French, Spanish, Portuguese and Simplified Chinese. It follows your Windows language unless you pick one.

![GlyphHue next to the same File Explorer window with blue, green, orange and pink command bar icons](docs/colors.png)

![The File Explorer right-click menu with blue, green, yellow and pink icons](docs/menus.png)

## Install

You need Windows 11 (x64).

1. Download `GlyphHue-win-x64.zip` from the [latest release](https://github.com/pietruh00s/GlyphHue/releases/latest) and extract it to a folder you want to keep, such as `%LOCALAPPDATA%\Programs`.
2. Run `GlyphHue.exe`.
3. Switch on **Start with Windows** to keep the colors after a restart.

The app isn't code-signed, so Windows SmartScreen may warn you the first time. Select **More info**, then **Run anyway**.

To update, select **Quit** in GlyphHue and replace the folder with the new version.

> [!IMPORTANT]
> If you have used AccentColorizer-E11, quit it and run `AccentColorizer-E11.exe -Revert` first. Otherwise GlyphHue saves the already recolored icons as the originals.

### Permission

Windows protects the folder that holds the File Explorer icons. If GlyphHue can't change them, it shows a **Grant permission** button. An administrator has to approve it, and it lets your account replace files in the icon folders only.

## Good to know

- File Explorer windows that are already open may show the old icons until you reopen them.
- Classic controls keep their color until you sign in again, even after you switch the option off.
- GlyphHue changes system icon files, so `sfc /scannow` may report or restore them. Select **Apply now** to color them again.
- With a pure gray accent, classic controls keep their current color.
- Developed and tested on Windows 11 25H2. Other versions may keep the icons somewhere else.

## How it works

**File Explorer icons** are SVG files in the Windows `SystemApps` folder. GlyphHue saves each original in `%LOCALAPPDATA%\GlyphHue` and always recolors from that copy, so colors don't drift. If Windows Update replaces an icon, the new one becomes the original. Some of these files are hard links into the Windows component store, so GlyphHue swaps in a new file instead of writing over the old one. The store keeps its clean copy.

**Classic controls** are drawn from theme bitmaps that Windows keeps in memory. GlyphHue changes their hue and leaves the files on disk alone.

## Uninstall

1. Switch off **File Explorer icons** and **Start with Windows**, and wait for the message that the icons have their original colors.
2. Select **Quit**.
3. Delete the folder with the app, `%LOCALAPPDATA%\GlyphHue` and the Start menu shortcut if you have one.
4. Sign out and back in to reset the classic controls.

## Development

With the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), you can build and install GlyphHue from source:

```powershell
git clone https://github.com/pietruh00s/GlyphHue.git
cd GlyphHue
.\install.ps1
```

The script installs to `%LOCALAPPDATA%\Programs\GlyphHue`, adds a Start menu shortcut, turns on autostart and opens the window. If PowerShell refuses to run scripts, use `powershell -ExecutionPolicy Bypass -File .\install.ps1`.

Run the tests with:

```powershell
dotnet run --project tests
```

The tests work on temporary copies and never touch Windows files. To add a language, add an entry to [`GlyphHue/Strings.cs`](GlyphHue/Strings.cs); the build fails if a text is missing.

## Credits

GlyphHue exists because of two projects by **[krlvm](https://github.com/krlvm)**:

- **[AccentColorizer-E11](https://github.com/krlvm/AccentColorizer-E11)** is where the idea of recoloring the File Explorer icons comes from. GlyphHue has its own implementation.
- **[AccentColorizer](https://github.com/krlvm/AccentColorizer)** is the source of the classic controls code, which GlyphHue ports from C++ to C#. It is used under the MIT License; see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

GlyphHue is an independent project. It is not affiliated with krlvm or Microsoft.

## License

[MIT](LICENSE)
