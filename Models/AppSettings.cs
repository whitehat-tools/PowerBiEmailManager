using System;
using System.IO;

namespace PowerBiEmailManager.Models
{
    /// <summary>
    /// Holds application configuration and user preference settings.
    /// Configured for 100% Portable Mode: all browser profiles, logs, and saved file data are stored directly next to the executable.
    /// </summary>
    public class AppSettings
    {
        /// <summary>
        /// Gets or sets the target Power BI service URL.
        /// Default: https://app.powerbi.com/groups/me/list?experience=power-bi
        /// </summary>
        public string PowerBiUrl { get; set; } = "https://app.powerbi.com/groups/me/list?experience=power-bi";

        /// <summary>
        /// Gets or sets the custom persistent browser profile directory path (Portable Mode: adjacent to EXE).
        /// </summary>
        public string UserDataDir { get; set; } = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "EdgeUserData"
        );

        /// <summary>
        /// Gets or sets the log file directory path (Portable Mode: adjacent to EXE).
        /// </summary>
        public string LogDir { get; set; } = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Logs"
        );

        /// <summary>
        /// Gets or sets whether Dark Mode UI is enabled.
        /// </summary>
        public bool IsDarkModeEnabled { get; set; } = false;

        /// <summary>
        /// Gets or sets the selected Power BI workspace ID or name.
        /// </summary>
        public string SelectedWorkspace { get; set; } = "me";
    }
}
