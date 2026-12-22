# HJ MOBILYX Windows Setup Installer (Compiles native MOBILYX.exe & creates Desktop/Start Menu shortcuts)
$ErrorActionPreference = "Stop"
$srcRoot = Split-Path -Parent $PSScriptRoot
$installDir = Join-Path $env:LOCALAPPDATA "MOBILYX_HJ"

Write-Host "[1/4] Installing MOBILYX files to $installDir ..." -ForegroundColor Cyan
New-Item -ItemType Directory -Force -Path $installDir | Out-Null
Copy-Item -Path (Join-Path $PSScriptRoot "*") -Destination $installDir -Recurse -Force
if (Test-Path (Join-Path $srcRoot "Core_Engine")) {
    Copy-Item -Path (Join-Path $srcRoot "Core_Engine") -Destination (Join-Path $installDir "Core_Engine") -Recurse -Force
}

Write-Host "[2/4] Compiling native Windows MOBILYX.exe with HJ AppIcon..." -ForegroundColor Cyan
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { $csc = "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe" }
$exeOut = Join-Path $installDir "MOBILYX.exe"
$csFile = Join-Path $installDir "MobilyxWindowsNative.cs"
$icoFile = Join-Path $installDir "AppIcon.ico"

if (Test-Path $csc) {
    & $csc /nologo /target:winexe /win32icon:"$icoFile" /reference:System.Management.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /out:"$exeOut" "$csFile"
    Write-Host "      Compiled $exeOut successfully!" -ForegroundColor Green
} else {
    Write-Host "      .NET csc.exe not found; using PowerShell/Python launchers." -ForegroundColor Yellow
}

Write-Host "[3/4] Creating Desktop & Start Menu shortcuts..." -ForegroundColor Cyan
$wsh = New-Object -ComObject WScript.Shell
$target = if (Test-Path $exeOut) { $exeOut } else { Join-Path $installDir "Launch_Windows_Device_Scanner.bat" }

$desktopLnk = $wsh.CreateShortcut((Join-Path ([Environment]::GetFolderPath("Desktop")) "MOBILYX (HJ).lnk"))
$desktopLnk.TargetPath = $target
$desktopLnk.IconLocation = $icoFile
$desktopLnk.WorkingDirectory = $installDir
$desktopLnk.Save()

$startDir = Join-Path ([Environment]::GetFolderPath("Programs")) "MOBILYX (HJ)"
New-Item -ItemType Directory -Force -Path $startDir | Out-Null
$startLnk = $wsh.CreateShortcut((Join-Path $startDir "MOBILYX.lnk"))
$startLnk.TargetPath = $target
$startLnk.IconLocation = $icoFile
$startLnk.WorkingDirectory = $installDir
$startLnk.Save()

# Create 1-click Uninstaller
$uninst = @"
@echo off
echo Removing HJ MOBILYX from this PC...
del /f /q "%USERPROFILE%\Desktop\MOBILYX (HJ).lnk" 2>nul
rmdir /s /q "$startDir" 2>nul
rmdir /s /q "$installDir" 2>nul
echo MOBILYX removed cleanly.
pause
"@
Set-Content -Path (Join-Path $installDir "Uninstall_MOBILYX.bat") -Value $uninst -Encoding ASCII

Write-Host "[4/4] MOBILYX Windows Setup complete! Launching MOBILYX (HJ)..." -ForegroundColor Green
Start-Process -FilePath $target -WorkingDirectory $installDir
