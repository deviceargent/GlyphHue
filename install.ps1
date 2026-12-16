# Builds GlyphHue, installs it for the current user, adds a Start menu shortcut and autostart, and starts it.
$ErrorActionPreference = 'Stop'
$app = "$env:LOCALAPPDATA\Programs\GlyphHue"
$firstInstall = -not (Test-Path "$app\GlyphHue.exe")
$build = "$env:TEMP\glyphhue-build" # short path: the XAML compiler fails past 260 characters

robocopy "$PSScriptRoot\GlyphHue" "$build\src" /MIR /XD bin obj /NJH /NJS /NFL /NDL | Out-Null
dotnet publish "$build\src" -c Release -p:Platform=x64 -o "$build\out" --nologo -v quiet
if ($LASTEXITCODE) { throw 'Build failed' }

Get-Process GlyphHue -ErrorAction SilentlyContinue | Where-Object Path -eq "$app\GlyphHue.exe" | ForEach-Object { $_ | Stop-Process; $_.WaitForExit() }
robocopy "$build\out" $app /MIR /NJH /NJS /NFL /NDL | Out-Null
if ($LASTEXITCODE -ge 8) { throw 'Copy failed' }
Remove-Item $build -Recurse -Force

$shortcut = (New-Object -ComObject WScript.Shell).CreateShortcut("$([Environment]::GetFolderPath('Programs'))\GlyphHue.lnk")
$shortcut.TargetPath = "$app\GlyphHue.exe"
$shortcut.Save()
# An update must not turn autostart back on if the user switched it off.
if ($firstInstall) { Set-ItemProperty HKCU:\Software\Microsoft\Windows\CurrentVersion\Run GlyphHue "`"$app\GlyphHue.exe`" --background" }
Start-Process "$app\GlyphHue.exe"
"Installed: $app"
