GlyphHue applies your accent color to File Explorer icons and classic Windows controls.

## What's new in this fork (based on upstream v1.0.0)

- **Custom accent color**: select **Choose color…** next to the accent color to pick any color from the built-in color picker. GlyphHue applies it to the File Explorer icons and classic controls right away.
- The dark-theme icons get a derived light tint of the chosen color, similar to Windows' own light accent.
- Select **Use Windows color** in the picker to go back to following the Windows accent.
- The chosen color is stored in `HKCU\Software\GlyphHue\CustomAccent`.
- New texts translated in all 7 languages.

## Install

1. Download `GlyphHue-win-x64.zip` and extract it to a folder you want to keep, such as `%LOCALAPPDATA%\Programs`.
2. Run `GlyphHue.exe`. You don't need to install .NET.
3. If GlyphHue asks for permission to change the File Explorer icons, select **Grant permission**.
4. Switch on **Start with Windows** to keep the colors after a restart.

The app isn't code-signed, so Windows SmartScreen may warn you the first time. Select **More info**, then **Run anyway**.

If you have used AccentColorizer-E11, quit it and run `AccentColorizer-E11.exe -Revert` before you start GlyphHue.

Requires Windows 11 (x64). Developed and tested on 25H2.

## Credits

Based on the ideas and work of [krlvm](https://github.com/krlvm): [AccentColorizer](https://github.com/krlvm/AccentColorizer) and [AccentColorizer-E11](https://github.com/krlvm/AccentColorizer-E11).
