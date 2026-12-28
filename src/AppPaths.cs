using System;
using System.IO;

namespace HappProxyGuard
{
    internal static class AppPaths
    {
        private static string _dataDirectory;

        static AppPaths()
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            try
            {
                string test = Path.Combine(exeDir, ".write-test");
                using (FileStream stream = new FileStream(test, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                }
                File.Delete(test);
                _dataDirectory = exeDir;
            }
            catch
            {
                _dataDirectory = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "HappProxyGuard"
                );
                try
                {
                    Directory.CreateDirectory(_dataDirectory);
                }
                catch
                {
                }
            }
        }

        public static string DataDirectory
        {
            get { return _dataDirectory; }
        }

        public static string SettingsFile
        {
            get { return Path.Combine(_dataDirectory, "settings.ini"); }
        }

        public static string LogFile
        {
            get { return Path.Combine(_dataDirectory, "guard.log"); }
        }
    }
}
