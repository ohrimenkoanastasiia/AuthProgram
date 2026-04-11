using System;
using System.Windows.Forms;
using System.IO;

namespace PasswordAuthSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Глобальна обробка помилок
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Критична помилка:\n{ex.Message}\n\n{ex.StackTrace}",
                    "Помилка запуску",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            LogError(e.Exception);
            MessageBox.Show(
                $"Помилка потоку:\n{e.Exception.Message}",
                "Помилка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            LogError(ex);
            MessageBox.Show(
                $"Необроблена помилка:\n{ex?.Message}",
                "Критична помилка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private static void LogError(Exception ex)
        {
            try
            {
                string logPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "PasswordAuthSystem",
                    "error.log");

                Directory.CreateDirectory(Path.GetDirectoryName(logPath));

                File.AppendAllText(logPath,
                    $"\n[{DateTime.Now}]\n{ex?.ToString()}\n");
            }
            catch { }
        }
    }
}