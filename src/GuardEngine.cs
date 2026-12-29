using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32;

namespace HappProxyGuard
{
    internal enum GuardStatusKind
    {
        Ok,
        Attention,
        OtherProxy,
        Error
    }

    internal sealed class GuardCheckResult
    {
        public GuardStatusKind Kind { get; set; }
        public string Headline { get; set; }
        public string Description { get; set; }
        public bool HappHealthy { get; set; }
        public bool HappProcessRunning { get; set; }
        public bool SystemProxyEnabled { get; set; }
        public string SystemProxyServer { get; set; }
        public bool CodexRunning { get; set; }
        public DateTime CheckedAt { get; set; }
        public bool ProxyChanged { get; set; }
        public bool AutoHealStarted { get; set; }
        public int ConsecutiveFailures { get; set; }
    }

    internal sealed class RepairOutcome
    {
        public bool Success { get; set; }
        public bool StartedHapp { get; set; }
        public string Message { get; set; }
    }

    internal sealed class OperationOutcome
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    internal sealed class SystemProxyState
    {
        public bool Enabled { get; set; }
        public string Server { get; set; }
    }

    internal sealed class GuardEngine
    {
        public const string Version = "1.1.0";
        public const string ProxyHost = "127.0.0.1";
        public const int ProxyPort = 10809;
        public const string ProxyServer = "127.0.0.1:10809";
        public const string ProxyOverride = "localhost;127.0.0.1;<local>";
        public const string TestUrl = "https://chatgpt.com/";
        public const string HappExePath = @"C:\Program Files\FlyFrogLLC\Happ\Happ.exe";

        private const string RegPath = @"Software\Microsoft\Windows\CurrentVersion\Internet Settings";
        private const int InternetOptionSettingsChanged = 39;
        private const int InternetOptionRefresh = 37;
        private const int FailureThreshold = 2;

        [DllImport("wininet.dll", SetLastError = true)]
        private static extern bool InternetSetOption(IntPtr hInternet, int dwOption, IntPtr lpBuffer, int dwBufferLength);

        public bool AutoFix { get; set; }
        public bool AutoHealHapp { get; set; }
        public int ConsecutiveFailures { get { return _consecutiveFailures; } }

        private int _consecutiveFailures;
        private DateTime _lastHappLaunchUtc = DateTime.MinValue;

        public GuardEngine()
        {
            AutoFix = true;
            AutoHealHapp = true;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            }
            catch
            {
            }
        }

        public bool TestHappProxy()
        {
            if (!TestTcpPort())
            {
                return false;
            }

            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(TestUrl);
                request.Method = "HEAD";
                request.Proxy = new WebProxy(ProxyHost, ProxyPort);
                request.Timeout = 7000;
                request.ReadWriteTimeout = 7000;
                request.AllowAutoRedirect = false;
                request.UserAgent = "HappProxyGuard/" + Version;

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    int code = (int)response.StatusCode;
                    return code >= 200 && code < 400;
                }
            }
            catch (WebException exception)
            {
                try
                {
                    HttpWebResponse response = exception.Response as HttpWebResponse;
                    if (response != null)
                    {
                        int code = (int)response.StatusCode;
                        response.Close();
                        return code >= 200 && code < 400;
                    }
                }
                catch
                {
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        private bool TestTcpPort()
        {
            TcpClient client = null;
            IAsyncResult result = null;
            try
            {
                client = new TcpClient();
                result = client.BeginConnect(ProxyHost, ProxyPort, null, null);
                if (!result.AsyncWaitHandle.WaitOne(700, false))
                {
                    return false;
                }
                client.EndConnect(result);
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                if (result != null)
                {
                    try
                    {
                        result.AsyncWaitHandle.Close();
                    }
                    catch
                    {
                    }
                }
                if (client != null)
                {
                    client.Close();
                }
            }
        }

        public SystemProxyState GetSystemProxy()
        {
            SystemProxyState state = new SystemProxyState();
            state.Enabled = false;
            state.Server = "";
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegPath, false))
                {
                    if (key == null) return state;
                    object enableValue = key.GetValue("ProxyEnable", 0);
                    if (enableValue is int && (int)enableValue != 0)
                    {
                        state.Enabled = true;
                    }
                    else if (enableValue != null && enableValue.ToString() == "1")
                    {
                        state.Enabled = true;
                    }
                    object serverValue = key.GetValue("ProxyServer", "");
                    state.Server = serverValue == null ? "" : serverValue.ToString();
                }
            }
            catch
            {
            }
            return state;
        }

        public void SetSystemProxy(bool enabled)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RegPath))
            {
                if (key == null) return;
                if (enabled)
                {
                    key.SetValue("ProxyServer", ProxyServer, RegistryValueKind.String);
                    key.SetValue("ProxyOverride", ProxyOverride, RegistryValueKind.String);
                    key.SetValue("ProxyEnable", 1, RegistryValueKind.DWord);
                }
                else
                {
                    key.SetValue("ProxyEnable", 0, RegistryValueKind.DWord);
                }
            }

            try
            {
                InternetSetOption(IntPtr.Zero, InternetOptionSettingsChanged, IntPtr.Zero, 0);
                InternetSetOption(IntPtr.Zero, InternetOptionRefresh, IntPtr.Zero, 0);
            }
            catch
            {
            }
        }

        public bool IsHappProcessRunning()
        {
            return IsProcessRunning("Happ") || IsProcessRunning("xray");
        }

        public bool IsHappUiRunning()
        {
            return IsProcessRunning("Happ");
        }

        private static bool IsProcessRunning(string name)
        {
            Process[] processes = null;
            try
            {
                processes = Process.GetProcessesByName(name);
                return processes.Length > 0;
            }
            catch
            {
                return false;
            }
            finally
            {
                if (processes != null)
                {
                    foreach (Process process in processes)
                    {
                        try
                        {
                            process.Dispose();
                        }
                        catch
                        {
                        }
                    }
                }
            }
        }

        public bool IsCodexRunning()
        {
            Process[] processes = null;
            try
            {
                processes = Process.GetProcessesByName("ChatGPT");
                foreach (Process process in processes)
                {
                    try
                    {
                        string path = process.MainModule.FileName;
                        if (path.IndexOf("OpenAI.Codex", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            return true;
                        }
                    }
                    catch
                    {
                    }
                }
            }
            catch
            {
            }
            finally
            {
                if (processes != null)
                {
                    foreach (Process process in processes)
                    {
                        try
                        {
                            process.Dispose();
                        }
                        catch
                        {
                        }
                    }
                }
            }
            return false;
        }

        public GuardCheckResult Check(bool autoFix)
        {
            bool healthy = TestHappProxy();
            bool happUi = IsHappUiRunning();
            bool happRunning = happUi || IsProcessRunning("xray");
            SystemProxyState current = GetSystemProxy();
            bool changed = false;
            bool autoHealStarted = false;
            bool otherProxy = current.Enabled && !string.IsNullOrEmpty(current.Server) && current.Server != ProxyServer;
            GuardStatusKind kind;
            string headline;
            string description;

            if (healthy)
            {
                _consecutiveFailures = 0;
            }
            else if (_consecutiveFailures < 1000000)
            {
                _consecutiveFailures++;
            }

            if (!healthy && autoFix && AutoHealHapp && !otherProxy && !happUi &&
                DateTime.UtcNow - _lastHappLaunchUtc >= TimeSpan.FromSeconds(60))
            {
                _lastHappLaunchUtc = DateTime.UtcNow;
                if (TryStartHapp())
                {
                    autoHealStarted = true;
                    _consecutiveFailures = 0;
                    Logger.Write("Happ не запущен — запускаю автоматически");
                }
            }

            if (healthy)
            {
                if (current.Enabled && current.Server == ProxyServer)
                {
                    kind = GuardStatusKind.Ok;
                    headline = "Прокси активен";
                    description = "Happ отвечает, системный прокси 127.0.0.1:10809 включён. Codex и другие приложения могут работать.";
                }
                else if (otherProxy)
                {
                    kind = GuardStatusKind.OtherProxy;
                    headline = "Активен другой прокси";
                    description = "Системный прокси указывает на " + current.Server + ". Happ не вмешивается, чтобы не сломать другую VPN.";
                }
                else if (autoFix)
                {
                    SetSystemProxy(true);
                    current = GetSystemProxy();
                    changed = true;
                    Logger.Write("Включил системный прокси 127.0.0.1:10809 (Happ доступен)");
                    kind = GuardStatusKind.Ok;
                    headline = "Прокси активен";
                    description = "Happ отвечает, системный прокси 127.0.0.1:10809 включён. Codex и другие приложения могут работать.";
                }
                else
                {
                    kind = GuardStatusKind.Attention;
                    headline = "Прокси выключен";
                    description = "Happ отвечает, но системный прокси не включён. Включите автокоррекцию или нажмите «Починить».";
                }
            }
            else
            {
                if (current.Enabled && current.Server == ProxyServer)
                {
                    if (autoFix && _consecutiveFailures >= FailureThreshold)
                    {
                        SetSystemProxy(false);
                        current = GetSystemProxy();
                        changed = true;
                        Logger.Write("Выключил системный прокси: Happ недоступен после " + _consecutiveFailures + " проверок подряд");
                        kind = GuardStatusKind.Error;
                        headline = "Happ недоступен";
                        description = "Прокси не отвечает уже несколько проверок подряд. Системный прокси снят, чтобы интернет не пропал. Запустите Happ и нажмите «Починить».";
                    }
                    else if (autoFix)
                    {
                        kind = GuardStatusKind.Attention;
                        headline = autoHealStarted ? "Запускаю Happ" : "Happ временно не отвечает";
                        description = autoHealStarted
                            ? "Happ не запущен. Запускаю его автоматически; системный прокси пока оставлен, чтобы не рвать Codex."
                            : "Проверка не прошла (1 из 2). Системный прокси пока оставлен, чтобы не рвать Codex; следующая проверка повторится автоматически.";
                    }
                    else
                    {
                        kind = GuardStatusKind.Attention;
                        headline = "Happ недоступен";
                        description = "Happ не отвечает, а системный прокси всё ещё включён — интернет может не работать. Включите автокоррекцию или выключите прокси вручную.";
                    }
                }
                else if (otherProxy)
                {
                    kind = GuardStatusKind.OtherProxy;
                    headline = "Активен другой прокси";
                    description = "Happ не отвечает. Системный прокси " + current.Server + " оставлен без изменений.";
                }
                else if (autoHealStarted)
                {
                    kind = GuardStatusKind.Attention;
                    headline = "Запускаю Happ";
                    description = "Happ не запущен. Автоматически запускаю Happ; после подключения системный прокси включится сам.";
                }
                else
                {
                    kind = GuardStatusKind.Error;
                    headline = "Happ недоступен";
                    description = "Прокси не отвечает. Запустите Happ, подключитесь и нажмите «Починить».";
                }
            }

            return new GuardCheckResult
            {
                Kind = kind,
                Headline = headline,
                Description = description,
                HappHealthy = healthy,
                HappProcessRunning = happRunning,
                SystemProxyEnabled = current.Enabled,
                SystemProxyServer = current.Server,
                CodexRunning = IsCodexRunning(),
                CheckedAt = DateTime.Now,
                ProxyChanged = changed,
                AutoHealStarted = autoHealStarted,
                ConsecutiveFailures = _consecutiveFailures
            };
        }

        private bool TryStartHapp()
        {
            try
            {
                if (!File.Exists(HappExePath))
                {
                    Logger.Write("Автоподъём: Happ.exe не найден: " + HappExePath);
                    return false;
                }
                ProcessStartInfo info = new ProcessStartInfo();
                info.FileName = HappExePath;
                info.UseShellExecute = true;
                Process.Start(info);
                return true;
            }
            catch (Exception exception)
            {
                Logger.Write("Автоподъём Happ не удался: " + exception.Message);
                return false;
            }
        }

        public RepairOutcome Repair()
        {
            Logger.Write("Починка: проверяю прокси Happ...");
            if (TestHappProxy())
            {
                return new RepairOutcome
                {
                    Success = true,
                    StartedHapp = false,
                    Message = "Прокси Happ уже отвечает."
                };
            }

            bool started = false;
            if (!IsHappUiRunning())
            {
                if (!File.Exists(HappExePath))
                {
                    return new RepairOutcome
                    {
                        Success = false,
                        StartedHapp = false,
                        Message = "Happ не запущен, а файл не найден: " + HappExePath + ". Откройте Happ вручную и подключитесь."
                    };
                }

                try
                {
                    ProcessStartInfo info = new ProcessStartInfo();
                    info.FileName = HappExePath;
                    info.UseShellExecute = true;
                    Process.Start(info);
                    started = true;
                    Logger.Write("Починка: запустил Happ");
                }
                catch (Exception exception)
                {
                    Logger.Write("Починка: не удалось запустить Happ: " + exception.Message);
                    return new RepairOutcome
                    {
                        Success = false,
                        StartedHapp = false,
                        Message = "Не удалось запустить Happ: " + exception.Message + ". Откройте Happ вручную."
                    };
                }
            }

            int attempts = started ? 25 : 10;
            for (int i = 0; i < attempts; i++)
            {
                Thread.Sleep(1000);
                if (TestHappProxy())
                {
                    Logger.Write("Починка: прокси Happ отвечает");
                    return new RepairOutcome
                    {
                        Success = true,
                        StartedHapp = started,
                        Message = started ? "Happ запущен, прокси отвечает." : "Прокси Happ снова отвечает."
                    };
                }
            }

            Logger.Write("Починка: прокси Happ так и не ответил");
            return new RepairOutcome
            {
                Success = false,
                StartedHapp = started,
                Message = started
                    ? "Happ запущен, но прокси не отвечает. Откройте Happ, проверьте подключение и нажмите «Починить» ещё раз."
                    : "Happ не отвечает. Проверьте подключение в Happ и нажмите «Починить» ещё раз."
            };
        }

        public OperationOutcome OpenCodex()
        {
            if (!TestHappProxy())
            {
                return new OperationOutcome
                {
                    Success = false,
                    Message = "Прокси Happ не отвечает. Сначала нажмите «Починить»."
                };
            }

            try
            {
                // Codex is an MSIX/Store app. Opening its AUMID through the shell
                // activates the real ChatGPT.exe window without spawning a console
                // or the CLI (codex.exe app).
                ProcessStartInfo info = new ProcessStartInfo();
                info.FileName = "explorer.exe";
                info.Arguments = @"shell:AppsFolder\OpenAI.Codex_2p2nqsd0c76g0!App";
                info.UseShellExecute = true;
                Process.Start(info);
                Logger.Write("Открыл приложение Codex (AppsFolder)");
                return new OperationOutcome
                {
                    Success = true,
                    Message = "Приложение Codex открывается."
                };
            }
            catch (Exception exception)
            {
                Logger.Write("Не удалось открыть Codex: " + exception.Message);
                return new OperationOutcome
                {
                    Success = false,
                    Message = "Не удалось запустить Codex: " + exception.Message
                };
            }
        }
    }
}
