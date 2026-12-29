# Если что-то сломалось

## 1. Сначала посмотри статус

Открой Happ Proxy Guard (правый клик по иконке в трее → «Открыть Happ Proxy Guard») и посмотри большую карточку:

- **Прокси активен** — всё в порядке.
- **Happ временно не отвечает** — одна проверка не прошла; прокси пока оставлен, чтобы не рвать Codex.
- **Запускаю Happ** — Happ закрыт; сторож автоматически запускает его.
- **Happ недоступен** — прокси не отвечает.
- **Прокси выключен** — Happ отвечает, но системный прокси не включён.
- **Активен другой прокси** — системный прокси указывает не на Happ.

## 2. Кнопка «Починить»

Нажми **«Починить»**:

1. Если Happ не запущен, сторож попробует открыть `C:\Program Files\FlyFrogLLC\Happ\Happ.exe`. При включённой автокоррекции и `AutoHealHapp=1` это происходит автоматически.
2. Подождёт до 25 секунд восстановления локального прокси.
3. Если прокси ожил — включит системный прокси и покажет зелёный статус.
4. Если нет — покажет шаги, что проверить.

## 3. Codex пишет `workspace routing discovery failed`

Это значит, что Codex не может пробиться к OpenAI напрямую из сети. Нужен Happ.

Проверь:

1. Happ открыт и VPN подключён.
2. В Happ Proxy Guard статус **«Прокси активен»**.
3. Нажми в Codex **Перезапустить** или закрой и снова открой приложение Codex.
4. Если не помогло — проверь прокси вручную:

```powershell
curl.exe -I --proxy http://127.0.0.1:10809 https://chatgpt.com/
```

Ожидаемый ответ: `HTTP/1.1 200` или другой `2xx/3xx`. Если ошибка — проблема в Happ/подключении, а не в Codex.

## 4. Happ запущен, но статус «Happ недоступен»

1. Открой Happ и проверь, что VPN реально подключён, а не «подключается».
2. Переподключись в Happ.
3. Если не помогло — закрой Happ полностью (через трей → Выход) и запусти снова.
4. Проверь, что порт слушается:

```powershell
Get-NetTCPConnection -State Listen -LocalPort 10809,10808 -ErrorAction SilentlyContinue |
  Select-Object LocalAddress,LocalPort,OwningProcess
```

5. Нажми **«Починить»** ещё раз.

Если в Happ изменён локальный порт и он больше не `10809`, сторож нужно пересобрать с другим портом или вернуть порт `10809` в Happ. По умолчанию Happ слушает HTTP на `10809` и SOCKS на `10808`.

## 5. Пропал интернет после выключения Happ

Сторож должен сам снять системный прокси, когда Happ перестал отвечать. Если он не успел (например, ПК выключили), запусти:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\reset-system-proxy.ps1
```

Скрипт выключит системный прокси **только** если он указывает на `127.0.0.1:10809`. Чужой прокси он не тронет.

Вручную проверить настройки:

```powershell
Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Internet Settings' |
  Select-Object ProxyEnable,ProxyServer,ProxyOverride
```

Если `ProxyEnable = 1` и `ProxyServer = 127.0.0.1:10809`, значит включён прокси Happ. Если `ProxyServer` другой — это другая VPN.

## 6. Статус «Активен другой прокси»

Сторож увидел, что системный прокси занят другим приложением (Proton VPN, AdGuard VPN, Planet VPN и т.п.), и не стал его перезаписывать. Это сделано специально.

Варианты:

- закрыть/отключить другую VPN и запустить Happ;
- использовать Happ как единственный прокси;
- если другое приложение — это старый мёртвый прокси, сними его в настройках приложения.

## 7. Настройки прокси сбросились или не применяются

Проверь:

1. Запущен ли сторож (иконка в трее, процесс `HappProxyGuard.exe`).
2. Не отключена ли автокоррекция в окне/меню.
3. Не перехватывает ли прокси другая программа.
4. Если Happ активен — нажми **«Проверить сейчас»**.

Ручное включение (если очень нужно):

```powershell
$key = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Internet Settings'
Set-ItemProperty $key ProxyServer '127.0.0.1:10809' -Type String
Set-ItemProperty $key ProxyOverride 'localhost;127.0.0.1;<local>' -Type String
Set-ItemProperty $key ProxyEnable 1 -Type DWord
```

После ручного изменения перезапусти браузер и Codex, чтобы они перечитали прокси.

Если раньше были сохранены старые настройки прокси (например, в `C:\Users\user\Documents\Codex\proxy-backup.json`), восстанови из него `ProxyEnable`, `ProxyServer`, `ProxyOverride`, `AutoConfigURL` и перезапусти приложения.

## 8. Автозапуск

Проверить:

```powershell
(Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -ErrorAction SilentlyContinue).HappProxyGuard
```

Должно быть примерно:

```text
"C:\путь\к\HappProxyGuard.exe" --tray
```

Если пусто — включи переключатель «Автозапуск при входе в Windows» в окне или одноимённый пункт в меню трея.

## 9. Окно не открывается

- Приложение уже работает в трее: правый клик по иконке → «Открыть Happ Proxy Guard».
- Если иконка в скрытых значках — нажми стрелку `^` слева от часов.
- Если приложение реально не запущено — запусти `HappProxyGuard.exe`.

## 10. Где логи и настройки

1. Сначала папка рядом с `HappProxyGuard.exe`:
   - `guard.log`
   - `settings.ini`
2. Если exe лежит в защищённой папке, используется:
   - `%LOCALAPPDATA%\HappProxyGuard\guard.log`
   - `%LOCALAPPDATA%\HappProxyGuard\settings.ini`

В `guard.log` ищи строки:

- `=== Happ Proxy Guard v1.1.0 запущен ===`
- `STATUS: ...`
- `Починка: ...`
- `ERROR ...`

## 11. Если ничего не помогло

Открой issue в репозитории: <https://github.com/segatop123top-sys/happ-proxy-guard/issues>

Приложи:

- последние 20–30 строк `guard.log`;
- вывод `Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Internet Settings' | Select ProxyEnable,ProxyServer,ProxyOverride`;
- версию Windows и Happ;
- запущен ли VPN в Happ.
