# Безопасно выключает системный прокси, только если он указывает на Happ (127.0.0.1:10809).
# Запуск: powershell -ExecutionPolicy Bypass -File .\scripts\reset-system-proxy.ps1

$key = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Internet Settings"
$current = Get-ItemProperty -Path $key -ErrorAction SilentlyContinue

if ($null -eq $current) {
    Write-Host "Не удалось прочитать настройки прокси." -ForegroundColor Red
    exit 1
}

$enabled = ($current.ProxyEnable -eq 1)
$server = [string]$current.ProxyServer

if ($enabled -and $server -eq "127.0.0.1:10809") {
    Set-ItemProperty -Path $key -Name ProxyEnable -Value 0 -Type DWord

    Add-Type @'
using System;
using System.Runtime.InteropServices;
public class HappProxyResetWinInet {
    [DllImport("wininet.dll", SetLastError = true)]
    public static extern bool InternetSetOption(IntPtr hInternet, int dwOption, IntPtr lpBuffer, int dwBufferLength);
}
'@

    [HappProxyResetWinInet]::InternetSetOption([IntPtr]::Zero, 39, [IntPtr]::Zero, 0) | Out-Null
    [HappProxyResetWinInet]::InternetSetOption([IntPtr]::Zero, 37, [IntPtr]::Zero, 0) | Out-Null
    Write-Host "Системный прокси Happ выключен." -ForegroundColor Green
    Write-Host "Если Happ снова понадобится, запустите Happ Proxy Guard — он включит прокси сам."
}
else {
    Write-Host "Системный прокси не указывает на Happ — ничего не меняю." -ForegroundColor Yellow
    Write-Host "ProxyEnable=$($current.ProxyEnable) ProxyServer=$server"
}
