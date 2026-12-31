using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PowerBiEmailManager.Forms;
using PowerBiEmailManager.Helpers;
using PowerBiEmailManager.Models;
using PowerBiEmailManager.Services;

namespace PowerBiEmailManager
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the Power BI Email Manager application.
        /// Configures High DPI rendering, unhandled exception handlers, and Dependency Injection container.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            try
            {
                if (args != null && args.Length > 0 && args[0] == "--generate-icon")
                {
                    string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "app_logo.jpg");
                    string icoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "app_icon.ico");

                    if (File.Exists(logoPath))
                    {
                        using Bitmap bmp = new Bitmap(logoPath);
                        using Bitmap resized = new Bitmap(bmp, new Size(64, 64));
                        IntPtr hIcon = resized.GetHicon();
                        using Icon icon = Icon.FromHandle(hIcon);
                        using FileStream fs = new FileStream(icoPath, FileMode.Create);
                        icon.Save(fs);
                    }
                    return;
                }

                if (args != null && args.Length > 0 && args[0].Equals("--test", StringComparison.OrdinalIgnoreCase))
                {
                    Tests.TestProgram.ExecuteVerificationAsync().GetAwaiter().GetResult();
                    return;
                }

                // Configure High DPI support for clean visual rendering across modern high-resolution displays
                Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                // Register global exception handlers to prevent silent crashes
                Application.ThreadException += (s, e) =>
                {
                    MessageBox.Show($"Unhandled Application Exception:\n{e.Exception.Message}", "Power BI Email Manager Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                };

                AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                {
                    if (e.ExceptionObject is Exception ex)
                    {
                        MessageBox.Show($"Unhandled System Exception:\n{ex.Message}", "Power BI Email Manager Fatal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                // Build Dependency Injection Service Container
                IServiceProvider serviceProvider = ConfigureServices();

                var logger = serviceProvider.GetRequiredService<ILoggerService>();
                logger.LogInfo("==================================================");
                logger.LogInfo("Power BI Email Manager application started.");
                logger.LogInfo("==================================================");

                // Launch Main Application Form
                var mainForm = serviceProvider.GetRequiredService<MainForm>();
                Application.Run(mainForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Application Launch Exception:\n{ex.Message}\n\n{ex.StackTrace}", "Power BI Email Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Configures and registers application services for Dependency Injection.
        /// </summary>
        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // Configuration & Settings
            var appSettings = new AppSettings();
            services.AddSingleton(appSettings);

            // Services & Helpers
            services.AddSingleton<Logger>();
            services.AddSingleton<ILoggerService>(sp => sp.GetRequiredService<Logger>());
            services.AddSingleton<IEmailLoaderService, EmailLoaderService>();
            services.AddSingleton<IBrowserService, BrowserService>();
            services.AddSingleton<IExportImportService, ExportImportService>();

            // Forms
            services.AddTransient<MainForm>();

            return services.BuildServiceProvider();
        }
    }
}