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
        public const string Version = "1.0.0";
        public const string ProxyHost = "127.0.0.1";
        public const int ProxyPort = 10809;
        public const string ProxyServer = "127.0.0.1:10809";
        public const string ProxyOverride = "localhost;127.0.0.1;<local>";
        public const string TestUrl = "https://chatgpt.com/";
        public const string HappExePath = @"C:\Program Files\FlyFrogLLC\Happ\Happ.exe";

        private const string RegPath = @"Software\Microsoft\Windows\CurrentVersion\Internet Settings";
        private const int InternetOptionSettingsChanged = 39;
        private const int InternetOptionRefresh = 37;

        [DllImport("wininet.dll", SetLastError = true)]
        private static extern bool InternetSetOption(IntPtr hInternet, int dwOption, IntPtr lpBuffer, int dwBufferLength);

        public bool AutoFix { get; set; }
        public string CodexFolder { get; set; }

        public GuardEngine(string codexFolder)
        {
            CodexFolder = codexFolder;
            AutoFix = true;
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
            try
            {
                client = new TcpClient();
                IAsyncResult result = client.BeginConnect(ProxyHost, ProxyPort, null, null);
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
            try
            {
                if (Process.GetProcessesByName("Happ").Length > 0) return true;
                if (Process.GetProcessesByName("xray").Length > 0) return true;
            }
            catch
            {
            }
            return false;
        }

        public bool IsCodexRunning()
        {
            try
            {
                Process[] processes = Process.GetProcessesByName("ChatGPT");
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
            return false;
        }

        public GuardCheckResult Check(bool autoFix)
        {
            bool healthy = TestHappProxy();
            bool happRunning = IsHappProcessRunning();
            SystemProxyState current = GetSystemProxy();
            bool changed = false;
            GuardStatusKind kind;
            string headline;
            string description;

            if (healthy)
            {
                if (current.Enabled && current.Server == ProxyServer)
                {
                    kind = GuardStatusKind.Ok;
                    headline = "Прокси активен";
                    description = "Happ отвечает, системный прокси 127.0.0.1:10809 включён. Codex и другие приложения могут работать.";
                }
                else if (current.Enabled && !string.IsNullOrEmpty(current.Server) && current.Server != ProxyServer)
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
                    if (autoFix)
                    {
                        SetSystemProxy(false);
                        current = GetSystemProxy();
                        changed = true;
                        Logger.Write("Выключил системный прокси: Happ недоступен");
                        kind = GuardStatusKind.Error;
                        headline = "Happ недоступен";
                        description = "Прокси не отвечает. Системный прокси снят, чтобы интернет не пропал. Запустите Happ и нажмите «Починить».";
                    }
                    else
                    {
                        kind = GuardStatusKind.Attention;
                        headline = "Happ недоступен";
                        description = "Happ не отвечает, а системный прокси всё ещё включён — интернет может не работать. Включите автокоррекцию или выключите прокси вручную.";
                    }
                }
                else if (current.Enabled && !string.IsNullOrEmpty(current.Server) && current.Server != ProxyServer)
                {
                    kind = GuardStatusKind.OtherProxy;
                    headline = "Активен другой прокси";
                    description = "Happ не отвечает. Системный прокси " + current.Server + " оставлен без изменений.";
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
                ProxyChanged = changed
            };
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
            if (!IsHappProcessRunning())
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
                    : "Happ запущен, но прокси не отвечает. Проверьте подключение в Happ и нажмите «Починить» ещё раз."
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

            string codexExe = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Programs\OpenAI\Codex\bin\codex.exe"
            );
            if (!File.Exists(codexExe))
            {
                return new OperationOutcome
                {
                    Success = false,
                    Message = "Не найден Codex: " + codexExe
                };
            }

            try
            {
                ProcessStartInfo info = new ProcessStartInfo();
                info.FileName = codexExe;
                info.Arguments = "app \"" + CodexFolder + "\"";
                info.WorkingDirectory = CodexFolder;
                info.UseShellExecute = false;
                Process.Start(info);
                Logger.Write("Открыл приложение Codex");
                return new OperationOutcome
                {
                    Success = true,
                    Message = "Codex запускается."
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
