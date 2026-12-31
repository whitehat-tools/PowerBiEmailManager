using System;
using System.IO;
using System.Text;
using PowerBiEmailManager.Models;

namespace PowerBiEmailManager.Helpers
{
    /// <summary>
    /// Thread-safe logger implementation writing structured entries to local disk and broadcasting log events.
    /// </summary>
    public class Logger : ILoggerService
    {
        private readonly object _lock = new();
        private readonly string _logFilePath;

        public event EventHandler<LogEventArgs>? LogRecorded;

        public string LogFilePath => _logFilePath;

        public Logger(AppSettings settings)
        {
            Directory.CreateDirectory(settings.LogDir);
            _logFilePath = Path.Combine(settings.LogDir, $"app_{DateTime.Now:yyyyMMdd}.log");
        }

        public void LogInfo(string message)
        {
            WriteEntry(message, LogLevel.Info);
        }

        public void LogWarning(string message)
        {
            WriteEntry(message, LogLevel.Warning);
        }

        public void LogError(string message, Exception? ex = null)
        {
            string fullMessage = ex != null ? $"{message} | Exception: {ex.Message} | StackTrace: {ex.StackTrace}" : message;
            WriteEntry(fullMessage, LogLevel.Error);
        }

        public void LogSuccess(string message)
        {
            WriteEntry(message, LogLevel.Success);
        }

        private void WriteEntry(string message, LogLevel level)
        {
            var args = new LogEventArgs(message, level);
            string formattedLine = $"[{args.Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{level.ToString().ToUpper()}] {message}";

            lock (_lock)
            {
                try
                {
                    File.AppendAllText(_logFilePath, formattedLine + Environment.NewLine, Encoding.UTF8);
                }
                catch
                {
                    // Fail-safe: do not crash application if disk logging fails
                }
            }

            LogRecorded?.Invoke(this, args);
        }
    }
}
