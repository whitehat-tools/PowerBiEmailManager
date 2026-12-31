using System;

namespace PowerBiEmailManager.Helpers
{
    /// <summary>
    /// Log entry severity levels.
    /// </summary>
    public enum LogLevel
    {
        Info,
        Warning,
        Error,
        Success
    }

    /// <summary>
    /// Event arguments for log notification.
    /// </summary>
    public class LogEventArgs : EventArgs
    {
        public string Message { get; }
        public LogLevel Level { get; }
        public DateTime Timestamp { get; }

        public LogEventArgs(string message, LogLevel level)
        {
            Message = message;
            Level = level;
            Timestamp = DateTime.Now;
        }
    }

    /// <summary>
    /// Interface for application logging service.
    /// </summary>
    public interface ILoggerService
    {
        /// <summary>
        /// Event fired whenever a new log message is recorded.
        /// </summary>
        event EventHandler<LogEventArgs>? LogRecorded;

        /// <summary>
        /// Logs an informational message.
        /// </summary>
        void LogInfo(string message);

        /// <summary>
        /// Logs a warning message.
        /// </summary>
        void LogWarning(string message);

        /// <summary>
        /// Logs an error message with optional exception details.
        /// </summary>
        void LogError(string message, Exception? ex = null);

        /// <summary>
        /// Logs a success operation message.
        /// </summary>
        void LogSuccess(string message);

        /// <summary>
        /// Gets the absolute path to the active log file.
        /// </summary>
        string LogFilePath { get; }
    }
}
