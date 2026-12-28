using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace HappProxyGuard
{
    internal sealed class AppSettings
    {
        public bool AutoFix { get; set; }
        public bool MinimizeToTray { get; set; }
        public int CheckIntervalSeconds { get; set; }
        public string CodexFolder { get; set; }

        public AppSettings()
        {
            AutoFix = true;
            MinimizeToTray = true;
            CheckIntervalSeconds = 15;
            CodexFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Documents",
                "Codex"
            );
        }

        public static AppSettings Load()
        {
            AppSettings settings = new AppSettings();
            try
            {
                if (!File.Exists(AppPaths.SettingsFile))
                {
                    return settings;
                }
                string[] lines = File.ReadAllLines(AppPaths.SettingsFile);
                foreach (string raw in lines)
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith("#")) continue;
                    int index = line.IndexOf('=');
                    if (index <= 0) continue;
                    string key = line.Substring(0, index).Trim();
                    string value = line.Substring(index + 1).Trim();
                    if (key.Equals("AutoFix", StringComparison.OrdinalIgnoreCase))
                    {
                        settings.AutoFix = ParseBool(value, settings.AutoFix);
                    }
                    else if (key.Equals("MinimizeToTray", StringComparison.OrdinalIgnoreCase))
                    {
                        settings.MinimizeToTray = ParseBool(value, settings.MinimizeToTray);
                    }
                    else if (key.Equals("CheckIntervalSeconds", StringComparison.OrdinalIgnoreCase))
                    {
                        int seconds;
                        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out seconds))
                        {
                            settings.CheckIntervalSeconds = Math.Max(5, Math.Min(300, seconds));
                        }
                    }
                    else if (key.Equals("CodexFolder", StringComparison.OrdinalIgnoreCase))
                    {
                        if (value.Length > 0) settings.CodexFolder = value;
                    }
                }
            }
            catch
            {
            }
            return settings;
        }

        public void Save()
        {
            try
            {
                StringBuilder builder = new StringBuilder();
                builder.AppendLine("# Happ Proxy Guard settings");
                builder.AppendLine("AutoFix=" + (AutoFix ? "1" : "0"));
                builder.AppendLine("MinimizeToTray=" + (MinimizeToTray ? "1" : "0"));
                builder.AppendLine("CheckIntervalSeconds=" + CheckIntervalSeconds.ToString(CultureInfo.InvariantCulture));
                builder.AppendLine("CodexFolder=" + CodexFolder);
                File.WriteAllText(AppPaths.SettingsFile, builder.ToString(), new UTF8Encoding(true));
            }
            catch
            {
            }
        }

        private static bool ParseBool(string value, bool fallback)
        {
            if (value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase) || value.Equals("yes", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            if (value == "0" || value.Equals("false", StringComparison.OrdinalIgnoreCase) || value.Equals("no", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            return fallback;
        }
    }
}
