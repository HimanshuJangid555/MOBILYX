# HJ MOBILYX — Mobile Forensics, Spyware Check & Compromise Detection Suite

<p align="center">
  <img src="hj_logo.png" alt="HJ MOBILYX Logo" width="120" />
</p>

<p align="center">
  <strong>Android Forensics • Apple iOS Forensics • MVT Spyware &amp; Hack Detection • Read-Only Evidence Vault • Multilingual Reports</strong><br/>
  Created by <strong>Himanshu Sharma (HJ)</strong> • macOS (Apple Silicon &amp; Intel) • Windows 10/11 • Linux • Android APK &amp; iOS PWA
</p>

<p align="center">
  <img alt="Version" src="https://img.shields.io/badge/Version-2.0.0-06b6d4?style=for-the-badge" />
  <img alt="Platforms" src="https://img.shields.io/badge/Platforms-macOS%20%7C%20Windows%20%7C%20Linux%20%7C%20Android%20%7C%20iOS-6366f1?style=for-the-badge" />
  <img alt="Integrity" src="https://img.shields.io/badge/Vault-SHA--256%20Read--Only-10b981?style=for-the-badge" />
  <img alt="Offline" src="https://img.shields.io/badge/Mode-100%25%20Offline--First-0f172a?style=for-the-badge" />
</p>

---

## Quick Download Table (Official Releases & Installers)

> **Direct 1-Click Downloads:** Grab the installer for your OS directly from the [**Releases v2.0.0**](https://github.com/HimanshuJangid555/MOBILYX/releases/latest) page or from the folders below:

| Platform | Direct Installer | Quick Install Command / Steps |
| :--- | :--- | :--- |
| **macOS (M1 / M2 / M3 / M4)** | [`MOBILYX_Apple_Silicon.dmg`](Mac_Apple_Silicon/MOBILYX_Apple_Silicon.dmg) | Mount `.dmg` → Drag `MOBILYX.app` to `Applications` → Right-click → **Open** |
| **macOS (Intel `x86_64`)** | [`MOBILYX_Intel.dmg`](Mac_Intel/MOBILYX_Intel.dmg) | Mount `.dmg` → Drag `MOBILYX.app` to `Applications` → Right-click → **Open** |
| **Windows 10 / 11** | [`Windows/Setup_MOBILYX_Windows.bat`](Windows/) | Download `Windows/` folder → Double-click `Setup_MOBILYX_Windows.bat` (auto-builds `MOBILYX.exe` + shortcuts) |
| **Linux (Ubuntu/Debian/Kali/Fedora)** | [`MOBILYX_Linux_Setup.run`](Linux/MOBILYX_Linux_Setup.run) | `chmod +x MOBILYX_Linux_Setup.run && ./MOBILYX_Linux_Setup.run` |
| **Android Phone** | [`Phone/MOBILYX.apk`](Phone/MOBILYX.apk) | Transfer & install APK (or `adb install -r MOBILYX.apk`) |
| **iPhone / iPad / Any Mobile** | [`Phone/MOBILYX_Mobile_App.html`](Phone/MOBILYX_Mobile_App.html) | Open in Safari/Chrome for offline hardware, permission, file & hack check |

> **Distribution Notice:** This repository publishes **compiled installers and sealed runtime packages only** protected by an **HJ** HMAC-SHA256 integrity seal.

---

## Detailed Setup & Usage Instructions

### 1. macOS (Apple Silicon & Intel)
1. Download [`MOBILYX_Apple_Silicon.dmg`](Mac_Apple_Silicon/MOBILYX_Apple_Silicon.dmg) (M-series Macs) or [`MOBILYX_Intel.dmg`](Mac_Intel/MOBILYX_Intel.dmg) (Intel Macs).
2. Double-click the `.dmg` and drag **`MOBILYX.app`** into **Applications**.
3. On first launch, right-click **`MOBILYX.app`** → **Open** (or run `xattr -cr /Applications/MOBILYX.app` in Terminal if macOS Gatekeeper asks).
4. Vaulted evidence, SQLite FTS5 databases, and reports are stored safely in `~/Library/Application Support/MOBILYX_HJ/`.

### 2. Windows 10 / 11
1. Download the **`Windows/`** folder (or download `MOBILYX_Windows_Setup.zip` + `Setup_MOBILYX_Windows.bat` from Releases).
2. Double-click **`Setup_MOBILYX_Windows.bat`**.
3. It extracts into `%LocalAppData%\MOBILYX_HJ`, compiles native **`MOBILYX.exe`** with the **HJ** icon using built-in Windows `.NET csc.exe`, creates Desktop & Start Menu shortcuts (`MOBILYX (HJ)`), adds `Uninstall_MOBILYX.bat`, and launches automatically.
4. *Zero-Install Scanner:* Double-click **`Launch_Windows_Device_Scanner.bat`** anytime to detect connected USB, Apple iOS, Android, Bluetooth, and Micro-devices without Python.

### 3. Linux (Ubuntu / Debian / Kali / Fedora / Arch)
```bash
wget https://github.com/HimanshuJangid555/MOBILYX/releases/latest/download/MOBILYX_Linux_Setup.run
chmod +x MOBILYX_Linux_Setup.run
./MOBILYX_Linux_Setup.run
```
- Installs to `~/.local/share/mobilyx-hj`, creates the `mobilyx` terminal command and Desktop Menu entry, and launches `http://127.0.0.1:18742/`.
- To uninstall anytime: `mobilyx --uninstall` or `./MOBILYX_Linux_Setup.run --uninstall`.

### 4. Android (`MOBILYX.apk`) & iPhone (`MOBILYX_Mobile_App.html`)
- **Android:** Install [`Phone/MOBILYX.apk`](Phone/MOBILYX.apk) to scan all third-party packages, hidden no-launcher apps, Accessibility services, dangerous permissions, Root CA certs, `su` binaries, and local folders with WebCrypto `SHA-256`.
- **iOS / Safari:** Open [`Phone/MOBILYX_Mobile_App.html`](Phone/MOBILYX_Mobile_App.html) to audit device telemetry, scan exported backups/logs, and export watermarked HTML reports.

---

## Key Forensics & Security Features

- **Pure Black OLED (`#000000`) & Light Mode (`🌓 Theme`):** Instant switch across Desktop Lab and Phone App with animated **HJ** fingerprint startup splash and non-removable **HJ** anti-copy watermark.
- **5 Investigation Modes:** `⚡ Quick Triage`, `🔬 Deep Recovery`, `🛡️ Threat Hunt`, `💬 Comms & Timeline`, and `⚖️ Courtroom Lock`.
- **Precision Device Differentiator & Legitimacy Triage:** Detects USB (`IOReg` / `system_profiler` / WMI), `ADB`, `USBMux` (`ideviceinfo` / `iPhone USB`), Bluetooth/BLE, removable volumes, and LAN ARP — separating phones from watches, earbuds, mice, trackers, storage, and USB hubs with **3-Stage Diagnostic Retry**.
- **"Is My Phone Hacked?" (MVT Compromise Engine):** Scores device artifacts, installed packages, Accessibility/MDM profiles, Root CA certs, and C2 domains into **`CLEAN`**, **`LOW RISK`**, **`SUSPICIOUS`**, or **`COMPROMISED`** (`0–100`).
- **Deleted, Hidden & Related Data Recovery:** Deep-carves SQLite/WAL deleted strings and embedded binary signatures (`JPEG`/`PNG`/`PDF`/`ZIP`/`MP4`) with red **`✕ deleted`** and light-grey **`✕ hidden`** markers, plus automatic **Related Correlated Data** linking.
- **Universal In-App File & Report Viewer + Report Import:** Open images, video, audio, PDF, SQLite tables, Apple PLISTs, logs, or Hex/ASCII dumps inside the app; preview/print reports in-app or re-import exported `.json`, `.zip`, and `.html` reports.
- **Marked Evidence Export (19 Report Types, English & Hindi):** Bookmarked artifacts appear in **`05B. Marked & Bookmarked Key Evidence`** and their original vaulted files are bundled into **`Marked_Evidence_Files/`** inside the ZIP export alongside HTML, PDF-Print, DOCX, XLSX, CSV, and JSON.
- **Read-Only Vault & Chain of Custody:** Originals are locked `0444`, verified via `H_original == H_working` (`SHA-256`), tracked in a hash-chained custody log, and guarded against reconnect edits.

---

## Lawful Forensics Policy
MOBILYX operates strictly on unlocked, user-authorized devices and lawful backups/exports. It never bypasses device passcodes, lockscreens, or OS permissions; locked or unauthorized devices are reported transparently for owner authorization.

---

## Author
**Himanshu Sharma (`HJ`)** — [GitHub @HimanshuJangid555](https://github.com/HimanshuJangid555)
