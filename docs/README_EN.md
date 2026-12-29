<p align="center">
  <a href="https://github.com/segatop123top-sys/happ-proxy-guard/releases/latest">
    <img src="../assets/banner.png" alt="Happ Proxy Guard" width="100%">
  </a>
</p>

<p align="center">
  <a href="https://github.com/segatop123top-sys/happ-proxy-guard/releases/latest"><img src="https://img.shields.io/github/v/release/segatop123top-sys/happ-proxy-guard?style=flat-square&label=release" alt="Release"></a>
  <a href="https://github.com/segatop123top-sys/happ-proxy-guard/actions/workflows/build.yml"><img src="https://img.shields.io/github/actions/workflow/status/segatop123top-sys/happ-proxy-guard/build.yml?branch=main&style=flat-square&label=build" alt="Build"></a>
  <a href="../LICENSE"><img src="https://img.shields.io/github/license/segatop123top-sys/happ-proxy-guard?style=flat-square&label=license" alt="License"></a>
  <a href="https://github.com/segatop123top-sys/happ-proxy-guard/releases"><img src="https://img.shields.io/github/downloads/segatop123top-sys/happ-proxy-guard/total?style=flat-square&label=downloads" alt="Downloads"></a>
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?style=flat-square&logo=windows&logoColor=white" alt="Windows 10/11">
  <img src="https://img.shields.io/badge/C%23-WinForms-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt="C# WinForms">
  <img src="https://img.shields.io/badge/telemetry-none-22C55E?style=flat-square" alt="No telemetry">
</p>

<h1 align="center">Happ Proxy Guard</h1>

<p align="center">
  <strong>Keeps the Happ system proxy alive and Codex working.</strong><br>
  A tiny Windows tray app that enables <code>127.0.0.1:10809</code> while Happ is reachable<br>
  and removes it when Happ goes away, so the internet never gets stuck behind a dead proxy.
</p>

<p align="center">
  <a href="#-features">Features</a> ·
  <a href="#-interface">Interface</a> ·
  <a href="#-installation">Installation</a> ·
  <a href="#-how-it-works">How it works</a> ·
  <a href="#-troubleshooting">Troubleshooting</a> ·
  <a href="#-faq">FAQ</a> ·
  <a href="#-build-from-source">Build</a> ·
  <a href="../README.md">Русский</a>
</p>

Happ Proxy Guard is a portable Windows 10/11 utility that watches the local Happ proxy and manages the Windows system proxy. It is not a VPN and does not tunnel traffic itself. Its job is to remove the manual routine that makes Codex fail with `403` and `workspace routing discovery failed` after Happ reconnects.

> [!TIP]
> **Just want the ready build?** Open [Releases](https://github.com/segatop123top-sys/happ-proxy-guard/releases/latest), download `HappProxyGuard.exe` or the zip archive, and run it. No installer or administrator rights required.

## 💡 Why Happ Proxy Guard?

- **Codex works again.** OpenAI returns `403` on direct connections from this network; Happ provides a working route, and the guard keeps the system proxy pointed at it.
- **The internet keeps working.** When Happ is stopped or reconnecting, the guard removes the stale system proxy.
- **Nothing extra.** One portable exe, a tray icon, zero telemetry, zero background services, zero admin rights.

## ✨ Features

| | |
|---|---|
| 🔄 **Auto-check** | Every 15 seconds it checks TCP port `127.0.0.1:10809` and an HTTPS response from `https://chatgpt.com/` through Happ. |
| 🧹 **Safe proxy cleanup** | Removes the system proxy only after two failed checks in a row — a short glitch does not break Codex. |
| 🩺 **Automatic Happ launch** | If Happ is closed and the proxy is down, the guard starts Happ automatically (when auto-fix is enabled). |
| 🛡️ **Never touches another proxy** | Proton VPN, AdGuard VPN, Planet VPN and similar tools are left alone. |
| 🩺 **Repair button** | Starts Happ if it is not running, waits for the proxy, and shows clear steps if it cannot recover. |
| 🚀 **Open Codex** | Activates the OpenAI Codex desktop app through AppsFolder, without the CLI or a terminal, only after the proxy has been verified. |
| 🎛️ **Tray and notifications** | The tray icon colour reflects the state; right-click opens the menu, double-click opens the window. |
| ⚙️ **Flexible settings** | Auto-fix, automatic Happ launch, autostart, minimise to tray and check interval. |
| 📜 **Log and diagnostics** | Rotating `guard.log` and human-readable messages for every action. |
| 🪶 **Portable** | No installer, no UAC, no dependencies and no telemetry. |

## 🖼️ Interface

<p align="center">
  <img src="screenshot.png" alt="Happ Proxy Guard window" width="100%">
</p>

| Element | Action |
|---|---|
| **Check now** / `F5` | Force a Happ and system proxy check |
| **Repair** / `F8` | Start Happ if needed, wait for the proxy and fix Windows proxy settings |
| **Open Codex** | Activate the OpenAI Codex desktop app if the proxy is alive |
| **Log** | Open `guard.log` in Notepad |
| **Instructions** | Open `docs/TROUBLESHOOTING.md` or the GitHub page |
| **Auto-fix** | Automatically enable/remove the system proxy |
| **Automatic Happ launch** | Start Happ if it is closed and keep Codex connected |
| **Autostart** | Launch the app in the tray at Windows sign-in |

Closing the window hides the app to the tray. Use the tray menu or **Exit** to quit completely.

## 📦 Installation

<details open>
<summary><strong>Ready build (recommended)</strong></summary>

1. Open [Releases](https://github.com/segatop123top-sys/happ-proxy-guard/releases/latest).
2. Download `HappProxyGuard-v1.1.0-win-x64.zip` or `HappProxyGuard.exe`.
3. Extract it anywhere, for example `C:\Tools\HappProxyGuard`.
4. Run **`HappProxyGuard.exe`**.
5. Right-click the tray icon to open the menu. If the icon is hidden, check the overflow area.

</details>

<details>
<summary><strong>Single exe</strong></summary>

You can download just [`HappProxyGuard.exe`](https://github.com/segatop123top-sys/happ-proxy-guard/releases/latest/download/HappProxyGuard.exe). It is self-contained; `guard.log` and `settings.ini` appear next to it (or in `%LOCALAPPDATA%\HappProxyGuard` if the folder is read-only).

</details>

<details>
<summary><strong>Build from source</strong></summary>

You need Windows 10/11 and .NET Framework 4.8. See [Build from source](#-build-from-source).

</details>

> [!WARNING]
> The build is not code-signed, so SmartScreen may show a warning. The source is fully open — you can build the exe yourself or sign it with your own certificate.

| Requirement | Value |
|---|---|
| OS | Windows 10 / 11 x64 |
| .NET Framework | 4.8 (included in Windows) |
| Happ | running, local HTTP proxy at `127.0.0.1:10809` |
| Administrator rights | not required |
| Installation | none, portable |
| Telemetry | none |

## 🧠 How it works

```text
Codex / browser / other app
                │
                ▼
   Windows system proxy
        127.0.0.1:10809
                │
                ▼
          Happ (xray)
                │
                ▼
        chatgpt.com / OpenAI
```

Happ Proxy Guard manages the **Windows system proxy** through `HKCU\Software\Microsoft\Windows\CurrentVersion\Internet Settings` and notifies WinINET (`InternetSetOption`) so applications pick up changes. It is not a VPN and does not forward traffic.

### 🚦 Statuses

| Status | Meaning | What to do |
|---|---|---|
| 🟢 **Proxy active** | Happ responds, system proxy is enabled | Nothing, everything works |
| 🟡 **Happ temporarily unavailable** | One check failed; the proxy is kept so Codex is not interrupted | Wait for the next check or press **Check now** |
| 🟡 **Starting Happ** | Happ is closed; the guard is starting it automatically | Wait for Happ to connect |
| 🔴 **Happ unavailable** | The proxy does not respond; if it was enabled, it is removed | Open Happ, connect, press **Repair** |
| 🟡 **Proxy disabled** | Happ responds, but the system proxy is off | Enable auto-fix or press **Repair** |
| 🟠 **Another proxy is active** | The system proxy points to a different server | Close the other VPN or do not run Happ alongside it |

## ⚙️ Settings

`settings.ini` lives next to `HappProxyGuard.exe` (or in `%LOCALAPPDATA%\HappProxyGuard\settings.ini` if the exe folder is not writable).

```ini
AutoFix=1
AutoHealHapp=1
MinimizeToTray=1
CheckIntervalSeconds=15
```

| Key | Meaning |
|---|---|
| `AutoFix` | `1` — manage the system proxy automatically; `0` — observe only |
| `AutoHealHapp` | `1` — start Happ automatically when it is closed (with auto-fix on); `0` — never start it |
| `MinimizeToTray` | `1` — closing the window hides it to the tray; `0` — exits |
| `CheckIntervalSeconds` | Check interval, 5 to 300 seconds |

Log: `guard.log` next to the exe or in `%LOCALAPPDATA%\HappProxyGuard\guard.log`.

## 🩺 Troubleshooting

Full guide: **[docs/TROUBLESHOOTING.md](TROUBLESHOOTING.md)**.

| Symptom | Fix |
|---|---|
| Codex says `workspace routing discovery failed` | Check the guard status, press **Repair**, restart Codex |
| Happ is open but status says “Happ unavailable” | Reconnect in Happ or restart Happ, then press **Repair** |
| Internet disappeared after closing Happ | The guard should remove the proxy automatically. If it did not, run `scripts\reset-system-proxy.ps1` |
| Status says “Another proxy is active” | Close Proton VPN / AdGuard / the other proxy or disable its system proxy |
| Autostart does not work | Check the toggle in the window and `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, value `HappProxyGuard` |
| Window does not open | The app is in the tray — right-click the icon → “Open Happ Proxy Guard” |

Reset the system proxy manually (only if it points to Happ):

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\reset-system-proxy.ps1
```

> [!NOTE]
> Manual checks, restoring old proxy settings and detailed status explanations are in [docs/TROUBLESHOOTING.md](TROUBLESHOOTING.md).

## ❓ FAQ

<details>
<summary><strong>Is this a VPN?</strong></summary>

No. Happ Proxy Guard does not create a tunnel or forward traffic. It only checks the local Happ proxy and toggles the Windows system proxy. Happ provides the VPN connection itself.

</details>

<details>
<summary><strong>Can I use it without Happ?</strong></summary>

Not without any VPN/proxy: OpenAI returns `403` from this network. You can replace Happ with another VPN/proxy. If another VPN works as a regular TUN VPN, Codex connects through it directly and the guard is unnecessary. If another VPN exposes a local HTTP proxy on a different port, this build will not pick it up because port `10809` is hard-coded.

</details>

<details>
<summary><strong>Why does Codex say <code>workspace routing discovery failed</code>?</strong></summary>

It means Codex cannot reach OpenAI. Make sure Happ is connected and the guard shows a green status, then restart Codex. If that does not help, test the proxy with `curl.exe -I --proxy http://127.0.0.1:10809 https://chatgpt.com/`.

</details>

<details>
<summary><strong>Why the system proxy and not TUN?</strong></summary>

Codex and browsers on Windows use the system proxy. Happ Proxy Guard manages exactly that without requiring administrator rights or creating a virtual network adapter.

</details>

<details>
<summary><strong>Is it safe?</strong></summary>

The app is MIT-licensed, collects no telemetry and sends no profile or logs anywhere. The only external request is `HEAD https://chatgpt.com/` through the local Happ proxy to verify connectivity. It only reads and writes the current user's proxy settings and the autostart value in `HKCU`.

</details>

<details>
<summary><strong>Why does SmartScreen warn?</strong></summary>

The build is not digitally signed. That is normal for small open-source Windows utilities. You can choose “More info → Run anyway” or build the exe yourself from source.

</details>

<details>
<summary><strong>Where are the logs and how do I uninstall it?</strong></summary>

Logs are in `guard.log` next to the exe (or in `%LOCALAPPDATA%\HappProxyGuard`). To uninstall: exit from the tray and delete the folder. If autostart is enabled, turn it off first.

</details>

## 🛠️ Build from source

Requirements: Windows 10/11 and .NET Framework 4.8. Node.js, Visual Studio and NuGet packages are not required.

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Output:

- `dist\HappProxyGuard.exe`
- `dist\HappProxyGuard-v1.1.0-win-x64.zip`
- `dist\SHA256SUMS.txt`

`build.ps1` calls `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` directly, so the build is reproducible and dependency-free. CI builds on GitHub Actions: [`.github/workflows/build.yml`](../.github/workflows/build.yml).

## 🗺️ Roadmap

- [x] Dark visual UI and tray
- [x] Repair button that starts Happ
- [x] Auto-fix and autostart
- [x] Automatic Happ launch and failure grace period
- [x] Portable build and CI
- [ ] Configurable local proxy host/port
- [ ] Light theme
- [ ] Signed release builds
- [ ] English UI localization

## 📁 Repository structure

```text
src/
  Program.cs           entry point, single-instance
  MainForm.cs          window, tray, buttons, threads
  GuardEngine.cs       Happ check, registry, repair, Codex launch
  Controls.cs          RoundedPanel, RoundedButton, ToggleSwitch, StatusOrb
  Theme.cs             colours and fonts
  AppSettings.cs       settings.ini
  AppPaths.cs          data paths
  Logger.cs            rotating guard.log
  AutostartManager.cs  HKCU\...\Run
  AppIcon.cs           tray icons
  app.manifest         DPI and asInvoker
assets/                banner, icon, logo
docs/                  troubleshooting, architecture, release notes
scripts/               reset-system-proxy.ps1
build.ps1              release build
```

More details: [docs/ARCHITECTURE.md](ARCHITECTURE.md).

## 🔐 Security and limitations

- No telemetry, no profile or log uploads.
- The only external request is `HEAD https://chatgpt.com/` through local Happ.
- Only `HKCU\...\Internet Settings` and `HKCU\...\Run` are modified.
- Requires a running Happ with an HTTP proxy at `127.0.0.1:10809`.
- It is not a VPN, does not reconnect the VPN inside Happ (it only starts Happ when needed) and does not run on Linux/macOS.
- The build is unsigned. For public distribution, build it yourself or sign it with your certificate.

## 🤝 Contributing

Issues and pull requests are welcome. When reporting a bug, attach the last lines of `guard.log` and your Windows/Happ versions. See [CONTRIBUTING.md](../CONTRIBUTING.md) and [SECURITY.md](../SECURITY.md).

If Happ Proxy Guard helped you, give it a ⭐ — it helps the project get noticed.

## 📄 License

[MIT](../LICENSE). Use it, fork it, improve it.

---

<p align="center">
  <a href="https://github.com/segatop123top-sys/happ-proxy-guard">GitHub</a> ·
  <a href="https://github.com/segatop123top-sys/happ-proxy-guard/releases">Releases</a> ·
  <a href="https://github.com/segatop123top-sys/happ-proxy-guard/issues">Issues</a> ·
  <a href="../README.md">Русский</a>
</p>
