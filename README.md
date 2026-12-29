<p align="center">
  <a href="https://github.com/segatop123top-sys/happ-proxy-guard/releases/latest">
    <img src="assets/banner.png" alt="Happ Proxy Guard" width="100%">
  </a>
</p>

<p align="center">
  <a href="https://github.com/segatop123top-sys/happ-proxy-guard/releases/latest"><img src="https://img.shields.io/github/v/release/segatop123top-sys/happ-proxy-guard?style=flat-square&label=release" alt="Release"></a>
  <a href="https://github.com/segatop123top-sys/happ-proxy-guard/actions/workflows/build.yml"><img src="https://img.shields.io/github/actions/workflow/status/segatop123top-sys/happ-proxy-guard/build.yml?branch=main&style=flat-square&label=build" alt="Build"></a>
  <a href="LICENSE"><img src="https://img.shields.io/github/license/segatop123top-sys/happ-proxy-guard?style=flat-square&label=license" alt="License"></a>
  <a href="https://github.com/segatop123top-sys/happ-proxy-guard/releases"><img src="https://img.shields.io/github/downloads/segatop123top-sys/happ-proxy-guard/total?style=flat-square&label=downloads" alt="Downloads"></a>
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?style=flat-square&logo=windows&logoColor=white" alt="Windows 10/11">
  <img src="https://img.shields.io/badge/C%23-WinForms-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt="C# WinForms">
  <img src="https://img.shields.io/badge/telemetry-none-22C55E?style=flat-square" alt="No telemetry">
</p>

<h1 align="center">Happ Proxy Guard</h1>

<p align="center">
  <strong>Держит системный прокси Happ живым, а Codex — рабочим.</strong><br>
  Лёгкий сторож для Windows, который включает <code>127.0.0.1:10809</code>, когда Happ доступен,<br>
  и снимает его, когда Happ пропал — чтобы интернет не остался за «залипшим» прокси.
</p>

<p align="center">
  <a href="#-возможности">Возможности</a> ·
  <a href="#-интерфейс">Интерфейс</a> ·
  <a href="#-установка">Установка</a> ·
  <a href="#-как-это-работает">Как это работает</a> ·
  <a href="#-если-что-то-сломалось">Если что-то сломалось</a> ·
  <a href="#-faq">FAQ</a> ·
  <a href="#-сборка-из-исходников">Сборка</a> ·
  <a href="docs/README_EN.md">English</a>
</p>

Happ Proxy Guard — портативное приложение для Windows 10/11, которое следит за локальным прокси Happ и системным прокси Windows. Оно не заменяет VPN и не пересылает трафик само: его задача — убрать ручную рутину, из-за которой Codex после переподключения Happ снова получает `403` и падает с ошибкой `workspace routing discovery failed`.

> [!TIP]
> **Нужна только готовая сборка?** Открой [Releases](https://github.com/segatop123top-sys/happ-proxy-guard/releases/latest), скачай `HappProxyGuard.exe` или zip-архив и запусти. Установка и права администратора не нужны.

## 💡 Зачем это нужно

- **Codex снова работает.** Из этой сети OpenAI отвечает `403` напрямую; Happ даёт рабочий выход, а сторож держит системный прокси включённым.
- **Интернет не пропадает.** Если Happ выключен или переподключён, сторож снимает системный прокси, и браузер с остальными приложениями продолжают работать.
- **Ничего лишнего.** Один exe, трей, ноль телеметрии, ноль фоновых служб и никаких прав администратора.

## ✨ Возможности

| | |
|---|---|
| 🔄 **Автопроверка** | Каждые 15 секунд проверяет порт `127.0.0.1:10809` и HTTPS-ответ `https://chatgpt.com/` через Happ. |
| 🧹 **Умное снятие прокси** | Снимает прокси только после двух неудачных проверок подряд — короткий сбой не рвёт Codex. |
| 🩺 **Автоподъём Happ** | Если Happ закрыт, а прокси не отвечает, сторож сам запускает Happ (при включённой автокоррекции). |
| 🛡️ **Чужой прокси не трогается** | Если активен Proton VPN, AdGuard VPN, Planet VPN и т.п., приложение только предупредит. |
| 🩺 **Кнопка «Починить»** | Запускает Happ, если он не запущен, ждёт восстановления прокси и показывает понятные шаги, если не помогло. |
| 🚀 **Открыть Codex** | Открывает приложение OpenAI Codex через AppsFolder, без CLI и лишнего терминала, только после проверки прокси. |
| 🎛️ **Трей и уведомления** | Цвет иконки зависит от состояния, правый клик — меню, двойной клик — окно. |
| ⚙️ **Гибкие настройки** | Автокоррекция, автоподъём Happ, автозапуск, сворачивание в трей и интервал проверки. |
| 📜 **Журнал и диагностика** | `guard.log` с ротацией и понятные сообщения о каждом действии. |
| 🪶 **Портативность** | Без установки, без UAC, без зависимостей и без телеметрии. |

## 🖼️ Интерфейс

<p align="center">
  <img src="docs/screenshot.png" alt="Окно Happ Proxy Guard" width="100%">
</p>

| Элемент | Действие |
|---|---|
| **Проверить сейчас** / `F5` | Принудительная проверка Happ и системного прокси |
| **Починить** / `F8` | Запустить Happ (если не запущен), дождаться прокси и исправить системные настройки |
| **Открыть Codex** | Активировать приложение OpenAI Codex, если прокси жив |
| **Журнал** | Открыть `guard.log` в Блокноте |
| **Инструкция** | Открыть `docs/TROUBLESHOOTING.md` или страницу на GitHub |
| **Автокоррекция** | Автоматически включать/снимать системный прокси |
| **Автоподъём Happ** | Запускать Happ, если он закрыт, и не рвать Codex |
| **Автозапуск** | Запускать приложение в трее при входе в Windows |

Закрытие окна крестиком сворачивает приложение в трей. Полный выход — через меню в трее или `Выход`.

## 📦 Установка

<details open>
<summary><strong>Готовая сборка (рекомендуется)</strong></summary>

1. Открой [Releases](https://github.com/segatop123top-sys/happ-proxy-guard/releases/latest).
2. Скачай `HappProxyGuard-v1.1.0-win-x64.zip` (или `HappProxyGuard.exe`).
3. Распакуй в любую папку, например `C:\Tools\HappProxyGuard`.
4. Запусти **`HappProxyGuard.exe`**.
5. Правый клик по иконке в трее — меню. Если иконка не видна, проверь скрытые значки.

</details>

<details>
<summary><strong>Только exe</strong></summary>

Можно скачать один файл: [`HappProxyGuard.exe`](https://github.com/segatop123top-sys/happ-proxy-guard/releases/latest/download/HappProxyGuard.exe). Он самодостаточен; `guard.log` и `settings.ini` появятся рядом с ним (или в `%LOCALAPPDATA%\HappProxyGuard`, если папка защищена).

</details>

<details>
<summary><strong>Сборка из исходников</strong></summary>

Нужны Windows 10/11 и .NET Framework 4.8 (уже входит в систему). Подробности — в разделе [Сборка из исходников](#-сборка-из-исходников).

</details>

> [!WARNING]
> Сборка не подписана цифровой подписью, поэтому SmartScreen может показать предупреждение. Исходники полностью открыты — при желании собери exe сам по инструкции ниже.

| Требование | Значение |
|---|---|
| ОС | Windows 10 / 11 x64 |
| .NET Framework | 4.8 (входит в Windows) |
| Happ | запущен, локальный HTTP-прокси `127.0.0.1:10809` |
| Права администратора | не нужны |
| Установка | не требуется, portable |
| Телеметрия | отсутствует |

## 🧠 Как это работает

```text
Codex / браузер / другое приложение
                │
                ▼
   системный прокси Windows
        127.0.0.1:10809
                │
                ▼
          Happ (xray)
                │
                ▼
        chatgpt.com / OpenAI
```

Happ Proxy Guard управляет **системным прокси Windows** через реестр `HKCU\Software\Microsoft\Windows\CurrentVersion\Internet Settings` и будит WinINET (`InternetSetOption`), чтобы приложения подхватили изменения. Он не является VPN и не пересылает трафик сам.

### 🚦 Статусы

| Статус | Что значит | Что делать |
|---|---|---|
| 🟢 **Прокси активен** | Happ отвечает, системный прокси включён | Ничего, всё работает |
| 🟡 **Happ временно не отвечает** | Одна проверка не прошла; прокси пока оставлен, чтобы не рвать Codex | Подождать следующую проверку или нажать **«Проверить сейчас»** |
| 🟡 **Запускаю Happ** | Happ закрыт; сторож автоматически поднимает его | Подождать подключения Happ |
| 🔴 **Happ недоступен** | Прокси не отвечает; если прокси был включён — он снят | Открыть Happ, подключиться, нажать **«Починить»** |
| 🟡 **Прокси выключен** | Happ отвечает, но системный прокси не включён | Включить автокоррекцию или нажать **«Починить»** |
| 🟠 **Активен другой прокси** | Системный прокси указывает на другой сервер | Закрыть другую VPN или не запускать Happ одновременно с ней |

## ⚙️ Настройки

`settings.ini` лежит рядом с `HappProxyGuard.exe`. Если папка недоступна для записи — в `%LOCALAPPDATA%\HappProxyGuard\settings.ini`.

```ini
AutoFix=1
AutoHealHapp=1
MinimizeToTray=1
CheckIntervalSeconds=15
```

| Ключ | Значение |
|---|---|
| `AutoFix` | `1` — автоматически управлять системным прокси; `0` — только показывать статус |
| `AutoHealHapp` | `1` — автоматически запускать Happ, если он закрыт (при включённой автокоррекции); `0` — не запускать |
| `MinimizeToTray` | `1` — закрытие окна сворачивает в трей; `0` — закрывает приложение |
| `CheckIntervalSeconds` | Интервал проверки, от 5 до 300 секунд |

Журнал: `guard.log` рядом с exe или в `%LOCALAPPDATA%\HappProxyGuard\guard.log`.

## 🩺 Если что-то сломалось

Полная инструкция: **[docs/TROUBLESHOOTING.md](docs/TROUBLESHOOTING.md)**.

| Симптом | Решение |
|---|---|
| Codex пишет `workspace routing discovery failed` | Проверь статус в сторожe; нажми **«Починить»**; перезапусти Codex |
| Happ открыт, но статус «Happ недоступен» | Переподключиться в Happ или перезапустить Happ; нажать **«Починить»** |
| Пропал интернет после выключения Happ | Сторож должен сам снять прокси. Если не успел — запусти `scripts\reset-system-proxy.ps1` |
| Статус «Активен другой прокси» | Закрой Proton VPN / AdGuard / другой прокси или отключи его системный прокси |
| Автозапуск не работает | Проверь переключатель в окне и ветку `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, значение `HappProxyGuard` |
| Окно не открывается | Приложение уже в трее — правый клик по иконке → «Открыть Happ Proxy Guard» |

Сбросить системный прокси вручную (только если он указывает на Happ):

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\reset-system-proxy.ps1
```

> [!NOTE]
> Подробный разбор каждого статуса, ручные команды проверки и восстановление старых настроек — в [docs/TROUBLESHOOTING.md](docs/TROUBLESHOOTING.md).

## ❓ FAQ

<details>
<summary><strong>Это VPN?</strong></summary>

Нет. Happ Proxy Guard не создаёт туннель и не пересылает трафик. Он только проверяет локальный прокси Happ и переключает системный прокси Windows. VPN-соединение обеспечивает сам Happ.

</details>

<details>
<summary><strong>Можно ли обойтись без Happ?</strong></summary>

Полностью без VPN/прокси — нет: из этой сети OpenAI отвечает `403`. Но Happ можно заменить другим VPN/прокси. Если другой VPN работает как обычный TUN-VPN, Codex пойдёт через него напрямую, и сторож не нужен. Если другой VPN поднимает локальный HTTP-прокси на другом порту, текущая сборка его не подхватит: порт `10809` зашит в коде.

</details>

<details>
<summary><strong>Почему Codex пишет <code>workspace routing discovery failed</code>?</strong></summary>

Это значит, что Codex не может достучаться до OpenAI. Проверь, что Happ подключён, статус в сторожe зелёный, а затем перезапусти Codex. Если не помогло — проверь прокси командой `curl.exe -I --proxy http://127.0.0.1:10809 https://chatgpt.com/`.

</details>

<details>
<summary><strong>Почему системный прокси, а не TUN?</strong></summary>

Codex и браузеры на Windows используют системный прокси. Happ Proxy Guard управляет именно им, не требуя прав администратора и не создавая виртуальный сетевой адаптер.

</details>

<details>
<summary><strong>Это безопасно?</strong></summary>

Приложение открыто под MIT, не собирает телеметрию и не отправляет никуда твой профиль или логи. Единственный внешний запрос — `HEAD https://chatgpt.com/` через локальный Happ для проверки соединения. Читаются и меняются только пользовательские настройки прокси и ключ автозапуска в `HKCU`.

</details>

<details>
<summary><strong>Почему SmartScreen предупреждает?</strong></summary>

У сборки нет цифровой подписи. Это обычная ситуация для небольших открытых Windows-утилит. Можно нажать «Подробнее → Выполнить в любом случае» или собрать exe самостоятельно из исходников.

</details>

<details>
<summary><strong>Где логи и как удалить приложение?</strong></summary>

Лог — `guard.log` рядом с exe (или в `%LOCALAPPDATA%\HappProxyGuard`). Для удаления: выйди из трея, удали папку с exe. Если был включён автозапуск — сначала выключи его в окне или меню.

</details>

## 🛠️ Сборка из исходников

Нужны Windows 10/11 и .NET Framework 4.8. Node.js, Visual Studio и NuGet-пакеты не требуются.

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Результат:

- `dist\HappProxyGuard.exe`
- `dist\HappProxyGuard-v1.1.0-win-x64.zip`
- `dist\SHA256SUMS.txt`

`build.ps1` использует `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` напрямую, поэтому сборка воспроизводима и не тянет зависимости. CI собирает проект на GitHub Actions: [`.github/workflows/build.yml`](.github/workflows/build.yml).

## 🗺️ Планы

- [x] Тёмный визуальный интерфейс и трей
- [x] Кнопка «Починить» с запуском Happ
- [x] Автокоррекция и автозапуск
- [x] Автоподъём Happ и пауза перед снятием прокси
- [x] Портативная сборка и CI
- [ ] Настраиваемый адрес и порт локального прокси
- [ ] Светлая тема интерфейса
- [ ] Подпись релизных сборок
- [ ] Английская локализация самого приложения

## 📁 Структура репозитория

```text
src/
  Program.cs           точка входа, single-instance
  MainForm.cs          окно, трей, кнопки, потоки
  GuardEngine.cs       проверка Happ, реестр, починка, запуск Codex
  Controls.cs          RoundedPanel, RoundedButton, ToggleSwitch, StatusOrb
  Theme.cs             цвета и шрифты
  AppSettings.cs       settings.ini
  AppPaths.cs          пути к данным
  Logger.cs            guard.log с ротацией
  AutostartManager.cs  HKCU\...\Run
  AppIcon.cs           иконка трея
  app.manifest         DPI и asInvoker
assets/                баннер, иконка, логотип
docs/                  инструкция, архитектура, release notes
scripts/               reset-system-proxy.ps1
build.ps1              сборка релиза
```

Подробнее об устройстве — в [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## 🔐 Безопасность и ограничения

- Никакой телеметрии и отправки профиля/логов.
- Единственный внешний запрос — `HEAD https://chatgpt.com/` **через локальный Happ**.
- Читаются и меняются только `HKCU\...\Internet Settings` и `HKCU\...\Run` для автозапуска.
- Требуется установленный и запущенный Happ с HTTP-прокси на `127.0.0.1:10809`.
- Приложение не заменяет VPN, не переподключает VPN внутри Happ (только запускает Happ при необходимости) и не работает на Linux/macOS.
- Сборка не подписана. Для публичного распространения рекомендуется собрать самостоятельно или подписать своим сертификатом.

## 🤝 Участие

Issues и pull requests приветствуются. Если нашёл баг — приложи последние строки `guard.log` и версию Windows/Happ. Правила и чек-лист — в [CONTRIBUTING.md](CONTRIBUTING.md). О проблемах безопасности — в [SECURITY.md](SECURITY.md).

Если Happ Proxy Guard помог, поставь ⭐ — это помогает заметить проект.

## 📄 Лицензия

[MIT](LICENSE). Используй, форкай, улучшай.

---

<p align="center">
  <a href="https://github.com/segatop123top-sys/happ-proxy-guard">GitHub</a> ·
  <a href="https://github.com/segatop123top-sys/happ-proxy-guard/releases">Releases</a> ·
  <a href="https://github.com/segatop123top-sys/happ-proxy-guard/issues">Issues</a> ·
  <a href="docs/README_EN.md">English</a>
</p>
