using System;
using System.Threading;
using System.Windows.Forms;

namespace DeskSwitch
{
    internal static class Program
    {
        private const string MutexName = "Local\\DeskSwitch_SingleInstance_Mutex";

        [STAThread]
        private static void Main()
        {
            EnableDpiAwareness();

            bool createdNew;
            using (Mutex mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew)
                {
                    MessageBox.Show(
                        "DeskSwitch is already running in the system tray.",
                        "DeskSwitch",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                try
                {
                    Application.Run(new TrayApplication());
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "DeskSwitch encountered an error and had to close:\n" + ex.Message,
                        "DeskSwitch",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private static void EnableDpiAwareness()
        {
            try
            {
                if (!NativeMethods.SetProcessDpiAwarenessContext(
                    NativeMethods.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2))
                {
                    NativeMethods.SetProcessDPIAware();
                }
            }
            catch
            {
                try
                {
                    NativeMethods.SetProcessDPIAware();
                }
                catch
                {
                }
            }
        }
    }
}
