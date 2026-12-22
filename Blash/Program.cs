using WPSNET.Common;

namespace Blash
{
    internal static class Program
    {
        private static Mutex _singleInstanceMutex;

        [STAThread]
        static void Main(string[] args)
        {
            _singleInstanceMutex = new Mutex(true, "BLASH_APP_MUTEX", out bool createdNew);
            if (!createdNew)
            {
                MessageBox.Show("Blash is already running");
                return;
            }

            string iniPath = null;
            if (args.Length == 1)
            {
                iniPath = args[0];
                if (File.Exists(iniPath))
                {
                    var ini = new WinINI { FilePath = iniPath };
                    if (ini.GetString("System", "ServerPort") != "7761")
                        iniPath = null;
                }
                else
                {
                    iniPath = null;
                }
            }

            bool canceled = false;
            MBlash.MainEntry(iniPath, ref canceled);
            if (canceled) return;

            ApplicationConfiguration.Initialize();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => { /* suppress unhandled exceptions */ };
            var mainForm = new mdiBLASH();
            mainForm.FormClosed += (s, e) => MBlash.ExitProgram();
            Application.Run(mainForm);

            _singleInstanceMutex.ReleaseMutex();
        }
    }
}
