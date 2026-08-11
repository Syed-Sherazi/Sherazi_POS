using SuperStorePOS.Forms;

namespace SuperStorePOS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Safety net: show any unexpected error instead of letting the app
            // silently close/disappear.
            Application.ThreadException += (s, e) =>
                MessageBox.Show("Unexpected error:\n" + e.Exception.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                MessageBox.Show("Unexpected error:\n" + (e.ExceptionObject as Exception)?.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            Application.Run(new LoginForm());
        }
    }
}
