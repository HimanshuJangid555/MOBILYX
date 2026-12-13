@echo off
cd /d "%~dp0"
echo Starting HJ MOBILYX Windows Device Scanner (No Python Required)...
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0MobilyxDeviceScanner.ps1"
