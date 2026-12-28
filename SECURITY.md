# Security Policy

## Supported versions

| Version | Supported |
|---|---|
| 1.0.x | ✅ |
| < 1.0 | ❌ |

## Reporting a vulnerability

Пожалуйста, **не открывай публичный issue** для уязвимостей. Используй приватный отчёт через GitHub Security Advisories:

<https://github.com/segatop123top-sys/happ-proxy-guard/security/advisories/new>

В отчёте опиши:

- версию Happ Proxy Guard и Windows;
- шаги воспроизведения;
- возможные последствия;
- при необходимости — минимальный PoC.

## Scope

Интерес представляют:

- некорректная работа с системным прокси, которая может сломать сеть пользователя;
- проблемы автозапуска через `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`;
- запуск сторонних процессов (`Happ.exe`, `codex.exe`) неожиданным образом;
- утечка данных из логов или настроек.

Приложение не является VPN и не обрабатывает учётные данные Happ или OpenAI. Токены и пароли не должны попадать в `guard.log` или issue.
