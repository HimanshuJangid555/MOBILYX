@echo off
title HJ MOBILYX Windows Setup Installer
echo ==========================================================
echo   HJ MOBILYX - Windows Forensics Setup Installer
echo   Created by Himanshu Sharma (HJ)
echo ==========================================================
if not exist "%~dp0Core_Engine" (
  if exist "%~dp0MOBILYX_Windows_Setup.zip" (
    echo Extracting MOBILYX_Windows_Setup.zip...
    powershell -NoProfile -Command "Expand-Archive -Path '%~dp0MOBILYX_Windows_Setup.zip' -DestinationPath '%~dp0' -Force"
  )
)
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install_MOBILYX_Windows.ps1"
pause
