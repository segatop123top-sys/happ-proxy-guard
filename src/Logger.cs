using System;
using System.IO;
using System.Text;

namespace HappProxyGuard
{
    internal static class Logger
    {
        private static readonly object Sync = new object();

        public static string LogFile
        {
            get { return AppPaths.LogFile; }
        }

        public static void Write(string message)
        {
            lock (Sync)
            {
                try
                {
                    string line = string.Format(
                        "{0}  {1}{2}",
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        message,
                        Environment.NewLine
                    );
                    string directory = Path.GetDirectoryName(LogFile);
                    if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }
                    RotateIfNeeded();
                    File.AppendAllText(LogFile, line, new UTF8Encoding(true));
                }
                catch
                {
                }
            }
        }

        private static void RotateIfNeeded()
        {
            try
            {
                FileInfo info = new FileInfo(LogFile);
                if (info.Exists && info.Length > 1024 * 1024)
                {
                    string old = LogFile + ".old";
                    if (File.Exists(old)) File.Delete(old);
                    File.Move(LogFile, old);
                }
            }
            catch
            {
            }
        }
    }
}
