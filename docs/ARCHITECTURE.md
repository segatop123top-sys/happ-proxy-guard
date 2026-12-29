# Архитектура

Happ Proxy Guard — один процесс C# WinForms (.NET Framework 4.8), без внешних NuGet-зависимостей. Сборка выполняется `csc.exe` из состава Windows.

## Компоненты

### `Program.cs`

- Включает TLS 1.2 для `WebRequest`.
- Разбирает `--tray` / `--minimized`.
- Через именованный mutex `Local\HappProxyGuard.SingleInstance` не даёт запустить второй экземпляр.
- Второй экземпляр сигналит событию `Local\HappProxyGuard.Show`, и первый разворачивает окно из трея.

### `GuardEngine.cs`

Вся логика, независимая от UI:

- `TestHappProxy()` — TCP-проверка `127.0.0.1:10809`, затем `HEAD https://chatgpt.com/` через `WebProxy`.
- `GetSystemProxy()` / `SetSystemProxy()` — чтение и запись `HKCU\...\Internet Settings`, плюс `InternetSetOption(39/37)`.
- `Check(autoFix)` — итоговый статус, описание и безопасное автоматическое включение/снятие прокси. Прокси снимается только после двух неудачных проверок подряд; при `AutoHealHapp` и закрытом Happ сторож сам запускает Happ.
- `IsHappProcessRunning()` — процессы `Happ` или `xray`; `IsHappUiRunning()` — именно окно `Happ`.
- `IsCodexRunning()` — процессы `ChatGPT`, у которых путь содержит `OpenAI.Codex`.
- `Repair()` — запуск `Happ.exe`, ожидание прокси до 25 секунд, понятный результат.
- `OpenCodex()` — активация приложения OpenAI Codex через `explorer.exe shell:AppsFolder\OpenAI.Codex_2p2nqsd0c76g0!App`, если прокси жив. CLI и терминал не используются.

Важное правило: чужой системный прокси не перезаписывается. Если `ProxyEnable=1` и `ProxyServer` не равен `127.0.0.1:10809`, автоматика не вмешивается.

### `MainForm.cs`

Окно и трей:

- строит UI вручную (фиксированная тёмная панель 900×660);
- держит `NotifyIcon`, контекстное меню и иконки состояний;
- выполняет проверки/починку в `ThreadPool`, результат возвращает в UI через `BeginInvoke`;
- таймер раз в 15 секунд запускает фоновую проверку;
- закрытие окна прячет приложение в трей, «Выход» завершает процесс;
- синхронизирует переключатели `AutoFix`, `AutoHealHapp` и автозапуска с `settings.ini` и `AutostartManager`.

### `Controls.cs`

Кастомные элементы, чтобы не тащить дизайнер:

- `RoundedPanel` — скруглённая карточка;
- `RoundedButton` — кнопка с hover/pressed/disabled и доступным `Invoke` для UIA;
- `ToggleSwitch` — переключатель с `TogglePattern` и состоянием `Checked`;
- `StatusOrb` — пульсирующий индикатор на `PathGradientBrush`;
- `DarkMenuRenderer` / `DarkMenuColorTable` — тёмное контекстное меню трея.

### Остальное

- `Theme.cs` — палитра и скруглённые пути.
- `AppSettings.cs` — парсинг/сохранение `settings.ini` (`AutoFix`, `AutoHealHapp`, `MinimizeToTray`, `CheckIntervalSeconds`).
- `AppPaths.cs` — выбор папки данных (рядом с exe или `%LOCALAPPDATA%`).
- `Logger.cs` — запись `guard.log` с UTF-8 BOM и ротацией после 1 МБ.
- `AutostartManager.cs` — `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, значение `HappProxyGuard`.
- `AppIcon.cs` — генерация иконок состояний (зелёный/жёлтый/красный) в памяти.

## Потоки данных

```text
Timer / кнопка / меню
        │
        ▼
   BeginCheck / BeginRepair
        │  ThreadPool
        ▼
   GuardEngine
   ├─ TCP 127.0.0.1:10809
   ├─ HEAD https://chatgpt.com/ через WebProxy
   ├─ HKCU\...\Internet Settings
   └─ Happ.exe / AppsFolder OpenAI.Codex
        │
        ▼
 BeginInvoke → ApplyResult → UI + NotifyIcon + лог
```

## Безопасность

- Запросы только на `https://chatgpt.com/` через локальный прокси.
- Никаких сетевых запросов к аналитике, обновлению или GitHub из самого приложения.
- Запись только в пользовательский реестр (`HKCU`) и папку приложения/`%LOCALAPPDATA%`.
- Уровень запуска `asInvoker`, без UAC и без службы.
