# Happ Proxy Guard

<img src="assets/icon.png" width="112" align="right" alt="Happ Proxy Guard">

**Сторож локального прокси Happ для Windows и Codex.**  
Держит связку `Happ → системный прокси 127.0.0.1:10809 → Codex` рабочей и не даёт интернету пропасть, когда Happ выключен или переподключён.

[![Release](https://img.shields.io/github/v/release/segatop123top-sys/happ-proxy-guard?style=for-the-badge)](https://github.com/segatop123top-sys/happ-proxy-guard/releases)
[![License](https://img.shields.io/github/license/segatop123top-sys/happ-proxy-guard?style=for-the-badge)](LICENSE)
[![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?style=for-the-badge&logo=windows)](https://github.com/segatop123top-sys/happ-proxy-guard/releases)
[![C#](https://img.shields.io/badge/C%23-WinForms-512BD4?style=for-the-badge&logo=dotnet)](https://github.com/segatop123top-sys/happ-proxy-guard)

![Интерфейс Happ Proxy Guard](docs/screenshot.png)

## Что умеет

- **Проверяет Happ** каждые 15 секунд: порт `127.0.0.1:10809` и HTTPS-ответ `https://chatgpt.com/` через прокси.
- **Включает системный прокси**, когда Happ работает и отвечает.
- **Снимает системный прокси**, когда Happ недоступен — чтобы браузер и остальные приложения не остались без интернета.
- **Не трогает чужой прокси**: если активен Proton VPN, AdGuard, Planet VPN и т.п., приложение только предупредит.
- **Кнопка «Починить»**: запускает Happ, если он не запущен, ждёт восстановления прокси и показывает понятные шаги, если починка не удалась.
- **Открывает Codex** после проверки прокси.
- **Тёмный интерфейс**: большая статусная карточка, карточки Happ / системный прокси / Codex, пульсирующий индикатор, настройки и журнал.
- **Трей**: цвет иконки зависит от состояния, правый клик — меню, двойной клик — окно.
- **Автозапуск** в трее при входе в Windows (по желанию).
- **Автокоррекция** — можно выключить и оставить только наблюдение.
- **Лог и настройки** рядом с exe; при необходимости данные уходят в `%LOCALAPPDATA%\HappProxyGuard`.
- **Портативно**: без установки, без прав администратора, без телеметрии.

## Как это работает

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

Happ Proxy Guard не является VPN и не пересылает трафик сам. Он управляет **системным прокси Windows** через реестр (`HKCU\Software\Microsoft\Windows\CurrentVersion\Internet Settings`) и будит WinINET, чтобы приложения подхватили изменения.

### Статусы

| Статус | Что значит | Что делать |
|---|---|---|
| **Прокси активен** | Happ отвечает, системный прокси включён | Ничего, всё работает |
| **Happ недоступен** | Прокси не отвечает; если прокси был включён — он снят | Открыть Happ, подключиться, нажать **«Починить»** |
| **Прокси выключен** | Happ отвечает, но системный прокси не включён | Включить автокоррекцию или нажать **«Починить»** |
| **Активен другой прокси** | Системный прокси указывает на другой сервер | Закрыть другую VPN или не запускать Happ одновременно с ней |

## Скачать и запустить

1. Открой [Releases](https://github.com/segatop123top-sys/happ-proxy-guard/releases).
2. Скачай `HappProxyGuard-v1.0.0-win-x64.zip` (или `HappProxyGuard.exe`).
3. Распакуй в любую папку и запусти **`HappProxyGuard.exe`**.
4. Правый клик по иконке в трее — меню. Если иконка не видна, проверь скрытые значки.

> Сборка не подписана цифровой подписью, поэтому SmartScreen может показать предупреждение. Исходники полностью открыты — при желании собери exe сам по инструкции ниже.

## Кнопки и горячие клавиши

| Элемент | Действие |
|---|---|
| **Проверить сейчас** / `F5` | Принудительная проверка Happ и системного прокси |
| **Починить** / `F8` | Запустить Happ (если не запущен), дождаться прокси и исправить системные настройки |
| **Открыть Codex** | Запустить приложение Codex, если прокси жив |
| **Журнал** | Открыть `guard.log` в Блокноте |
| **Инструкция** | Открыть `docs/TROUBLESHOOTING.md` или страницу на GitHub |
| **Автокоррекция** | Автоматически включать/снимать системный прокси |
| **Автозапуск** | Запускать приложение в трее при входе в Windows |

Закрытие окна крестиком сворачивает приложение в трей. Полный выход — через меню в трее или `Выход`.

## Настройки

Файл `settings.ini` лежит рядом с `HappProxyGuard.exe`. Если папка недоступна для записи — в `%LOCALAPPDATA%\HappProxyGuard\settings.ini`.

```ini
AutoFix=1
MinimizeToTray=1
CheckIntervalSeconds=15
CodexFolder=C:\Users\user\Documents\Codex
```

| Ключ | Значение |
|---|---|
| `AutoFix` | `1` — автоматически управлять системным прокси; `0` — только показывать статус |
| `MinimizeToTray` | `1` — закрытие окна сворачивает в трей; `0` — закрывает приложение |
| `CheckIntervalSeconds` | Интервал проверки, от 5 до 300 секунд |
| `CodexFolder` | Папка, в которой открывать Codex |

Журнал: `guard.log` рядом с exe или в `%LOCALAPPDATA%\HappProxyGuard\guard.log`.

## Если что-то сломалось

Полная инструкция: **[docs/TROUBLESHOOTING.md](docs/TROUBLESHOOTING.md)**.

Коротко:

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

## Сборка из исходников

Нужны Windows 10/11 и .NET Framework 4.8 (на Windows 10/11 он уже есть). Node.js, Visual Studio и установка зависимостей не требуются.

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Результат:

- `dist\HappProxyGuard.exe`
- `dist\HappProxyGuard-v1.0.0-win-x64.zip`
- `dist\SHA256SUMS.txt`

`build.ps1` использует `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` напрямую, поэтому сборка воспроизводима и не тянет NuGet-пакеты. CI собирает проект на GitHub Actions (`.github/workflows/build.yml`).

## Структура репозитория

```text
src/
  Program.cs        точка входа, single-instance
  MainForm.cs       окно, трей, кнопки, потоки
  GuardEngine.cs    проверка Happ, реестр, починка, запуск Codex
  Controls.cs       RoundedPanel, RoundedButton, ToggleSwitch, StatusOrb
  Theme.cs          цвета и шрифты
  AppSettings.cs    settings.ini
  AppPaths.cs       пути к данным
  Logger.cs         guard.log с ротацией
  AutostartManager.cs  HKCU\...\Run
  AppIcon.cs        иконка трея
  app.manifest      DPI и asInvoker
assets/             иконка и логотип
docs/               инструкция, архитектура, release notes
scripts/            reset-system-proxy.ps1
build.ps1           сборка релиза
```

## Безопасность и ограничения

- Приложение не собирает телеметрию и не отправляет никуда твой профиль, логи или настройки.
- Единственный внешний запрос — `HEAD https://chatgpt.com/` **через локальный Happ**, чтобы проверить, что прокси действительно работает.
- Читаются и меняются только пользовательские настройки прокси Windows и `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` для автозапуска.
- Требуется установленный и запущенный Happ с локальным HTTP-прокси на `127.0.0.1:10809`.
- Приложение не заменяет VPN, не управляет подключением Happ и не работает на Linux/macOS.
- Сборка не подписана. Для распространения в интернете рекомендуется собрать самостоятельно или подписать своим сертификатом.

## Лицензия

[MIT](LICENSE). Используй, форкай, улучшай.

---

**English:** Happ Proxy Guard is a small Windows tray app that keeps the system proxy pointed at a local Happ/xray proxy when it is alive, removes it when Happ is down, and never touches another active proxy. Portable C# WinForms build, no installer, no telemetry. See [Releases](https://github.com/segatop123top-sys/happ-proxy-guard/releases) and [docs/TROUBLESHOOTING.md](docs/TROUBLESHOOTING.md).
