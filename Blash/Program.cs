using System.Diagnostics.CodeAnalysis;

namespace Blash
{
    internal static class Program
    {

        private static Mutex _singleInstanceMutex;

        [STAThread]
        [MemberNotNull("_singleInstanceMutex")]
        static void Main(string[] args)
        {
            _singleInstanceMutex = new Mutex(true, "BLASH_APP_MUTEX", out bool createdNew);
            if (!createdNew)
            {
                throw new ApplicationException("BLASH is already running");
            }

            string iniPath = string.Empty;
            if (args.Length == 1 && File.Exists(args[0]))
            {
                //var ini = new WinINI { FilePath = iniPath };
                //if (ini.GetString("System", "ServerPort") != "7761")
                //iniPath = string.Empty;
                iniPath = args[0];
            }

            MBlash.MainEntry(iniPath);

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
