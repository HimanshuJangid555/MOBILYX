# HJ MOBILYX — Mobile Forensics & Compromise Detection Suite

<p align="center">
  <img src="hj_logo.png" alt="HJ MOBILYX Logo" width="120" />
</p>

<p align="center">
  <strong>Official Closed-Source Distribution Packages</strong><br/>
  Created by <strong>Himanshu Sharma (HJ)</strong> • macOS Apple Silicon (`.dmg`) • macOS Intel (`.dmg`) • Windows Setup • Linux Installer (`.run`) • Android APK &amp; iOS PWA
</p>

---

## Overview

**HJ MOBILYX** is an offline-first, read-only mobile forensics and security investigation platform. It detects connected phones and micro-devices, checks device legitimacy and compromise status ("Is my phone hacked?"), preserves evidence with `SHA-256` immutability, recovers deleted/hidden/related artifacts, opens any file type directly inside the app, and generates court-ready multilingual reports (with marked/bookmarked evidence files bundled automatically).

> **Distribution Notice:** This repository hosts **official compiled installers and setup packages only** (source code is proprietary and sealed with an **HJ** HMAC-SHA256 integrity guard).

---

## Download & Installation Process

### 1. macOS (Apple Silicon M1 / M2 / M3 / M4)
- **Download:** [`Mac_Apple_Silicon/MOBILYX_Apple_Silicon.dmg`](Mac_Apple_Silicon/MOBILYX_Apple_Silicon.dmg)
- **Install Steps:**
  1. Download `MOBILYX_Apple_Silicon.dmg` and double-click to mount it.
  2. Drag **`MOBILYX.app`** into the **Applications** folder.
  3. On first launch, right-click **`MOBILYX.app`** → **Open** (or run `xattr -cr /Applications/MOBILYX.app` if macOS Gatekeeper prompts for unsigned/ad-hoc apps).
  4. Evidence vault, database, and reports are automatically saved in `~/Library/Application Support/MOBILYX_HJ/`.

### 2. macOS (Intel `x86_64`)
- **Download:** [`Mac_Intel/MOBILYX_Intel.dmg`](Mac_Intel/MOBILYX_Intel.dmg)
- **Install Steps:** Same as above — mount `MOBILYX_Intel.dmg` and drag `MOBILYX.app` into **Applications**.

### 3. Windows 10 / 11
- **Download:** [`Windows/`](Windows/) (`MOBILYX_Windows_Setup.zip`, `Setup_MOBILYX_Windows.bat`, `Install_MOBILYX_Windows.ps1`, `MobilyxWindowsNative.cs`, `AppIcon.ico`)
- **Install Steps:**
  1. Download all files from the **`Windows/`** folder into one folder (or clone/download ZIP from GitHub).
  2. Double-click **`Setup_MOBILYX_Windows.bat`**.
  3. The setup extracts `MOBILYX_Windows_Setup.zip` into `%LocalAppData%\MOBILYX_HJ`, compiles **`MOBILYX.exe`** locally using Windows' built-in `.NET csc.exe` (with the **HJ** icon), and creates **Desktop** and **Start Menu** shortcuts (`MOBILYX (HJ)`).
  4. *Optional Zero-Install Device Scanner:* Double-click **`Launch_Windows_Device_Scanner.bat`** to scan connected USB/iOS/Android/Bluetooth devices immediately without Python or compilation.

### 4. Linux (Ubuntu / Debian / Kali / Fedora / Arch)
- **Download:** [`Linux/MOBILYX_Linux_Setup.run`](Linux/MOBILYX_Linux_Setup.run)
- **Install & Run Steps:**
  ```bash
  chmod +x MOBILYX_Linux_Setup.run
  ./MOBILYX_Linux_Setup.run
  ```
  - Installs the sealed MOBILYX package to `~/.local/share/mobilyx-hj`, creates the `mobilyx` command in `~/.local/bin/mobilyx`, adds an application menu launcher (`MOBILYX (HJ)`), and launches the Forensic Lab (`http://127.0.0.1:18742/`). *(Requires `python3` installed on Linux.)*

### 5. Android Phone & iPhone (iOS)
- **Android APK Download:** [`Phone/MOBILYX.apk`](Phone/MOBILYX.apk)
  1. Download `MOBILYX.apk` onto your Android phone (or install from PC via `adb install -r MOBILYX.apk`).
  2. Allow *"Install unknown apps"* when prompted and open **MOBILYX (HJ)**.
- **iPhone / iPad & Offline Mobile Web App:** [`Phone/MOBILYX_Mobile_App.html`](Phone/MOBILYX_Mobile_App.html)
  - Open in Safari/Chrome for on-device hardware/telemetry audit, file & folder scanning, WebCrypto `SHA-256` hashing, and watermarked HTML report export.

---

## Core Features & Forensic Capabilities

1. **Pure Black OLED Dark Mode & Light Mode (`🌓 Theme`)**
   - Switch instantly between `#000000` Pure Black forensic mode and high-contrast Light Mode across both the Desktop Lab and Phone App.
2. **5 Investigation Modes (`⚡ Quick Triage`, `🔬 Deep Recovery`, `🛡️ Threat Hunt`, `💬 Comms & Timeline`, `⚖️ Courtroom Lock`)**
   - Tailored workflows for rapid device screening, deep carving, spyware hunting, chat/timeline review, and courtroom validation.
3. **Precision Device Differentiator & Legitimacy Triage**
   - Combines USB (`IOReg` / `system_profiler` / WMI), `ADB`, `USBMux` (`ideviceinfo` / `iPhone USB`), Bluetooth/BLE, mounted storage, and LAN ARP.
   - Accurately separates **Apple iPhones/iPads**, **Android Smartphones**, **Smartwatches/Earbuds**, **BLE Trackers**, **Input Peripherals (Mouse/Keyboard)**, **SD/USB Storage**, **Microcontrollers**, and **USB Hubs**, assigning `LEGITIMATE & AUTHORIZED`, `LEGITIMATE OEM — AUTH NEEDED`, or `NON-MOBILE PERIPHERAL` with a **3-Stage Diagnostic Retry**.
4. **"Is My Phone Hacked?" — MVT Compromise & Spyware Engine**
   - Scans case artifacts, installed packages, hidden no-launcher apps, Accessibility services, MDM profiles, user-installed Root CA certificates, root/`su` binaries, and suspicious C2 domains to output **`CLEAN`**, **`LOW RISK`**, **`SUSPICIOUS`**, or **`COMPROMISED`** (`0–100` risk score).
5. **Deleted, Hidden & Related Data Recovery**
   - **Visual Forensic Markers:** Red **`✕ deleted`** cross badges for deleted rows/WAL/carved items and light-grey **`✕ hidden`** badges for hidden dotfiles/caches/no-launcher apps.
   - **Deep Carving & Correlation:** Carves SQLite WAL/unallocated strings and embedded file signatures (`JPEG`, `PNG`, `PDF`, `ZIP`, `MP4`), and automatically discovers **Related Correlated Artifacts** sharing numbers, contacts, domains, or source files.
6. **Universal Built-In File Viewer & In-App Report Reader / Importer**
   - Open **any** vaulted file inside MOBILYX (images, video, audio, PDF, SQLite table browser, Apple PLIST JSON, text/logs, or Hex + ASCII dump).
   - View generated reports directly inside the app (with Print/PDF), and **import previously exported MOBILYX `.json`, `.zip`, or `.html` reports** back into the suite.
7. **Marked Evidence Package Export & 19-Type Multilingual Reports**
   - Bookmark/mark key artifacts so they appear in a dedicated **`05B. Marked & Bookmarked Key Evidence`** section AND their original vaulted files are automatically bundled into **`Marked_Evidence_Files/`** inside the exported ZIP package.
   - Supports **English & Hindi** across **HTML**, **PDF (Print)**, **DOCX**, **XLSX**, **CSV**, **JSON**, and **ZIP**.
8. **HJ Anti-Tamper Brand Seal & Write-Blocker**
   - Vaulted originals are locked read-only (`0444`), verified via `H_original == H_working` (`SHA-256`), tracked in a hash-chained **Chain of Custody**, guarded against reconnect edits, and protected by an HMAC-SHA256 brand seal + non-removable **HJ** watermark.

---

## Lawful Forensics Policy
MOBILYX inspects unlocked, user-authorized devices and lawful backups/exports only. It does **not** bypass device passcodes, lockscreens, or OS permissions; locked or unauthorized devices are reported transparently so the rightful owner or examiner can authorize access.
