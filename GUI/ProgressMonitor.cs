using System.Threading;
using System.Windows.Forms;

namespace Blash
{

    public interface IProgressMon
    {
        void SetRange(float MinVal, float MaxVal, int Index = 0);
        void SetStart(int Index = 0);
        void Advance(int Index = 0);
        void Skip(int StepSize, int Index = 0);
        void SetValue(float Val, int Index = 0);
        void SetFinish(int Index = 0);
        void SetMsg(string Msg, int Index = 0);

        bool AutoClose { set; }
        bool Abortable { set; }
        bool IsAborting { get; }

        void SetAbort();
        void LogMsg(string Msg);
    }

    public struct ProgressMonArg
    {
        public IProgressMon ProgressMon;
        public int TaskLevel;
        public object[] Arguments;
    }

    public class ProgressMonitor
    {

        public static Form OwnerWin = null;
        public static int TaskLevel = 0;
        public static bool LogPrompt = false;

        public static void Create(string Title, WaitCallback ThreadProc, params object[] Args)
        {
            var progressWin = new FProgressDialog
            {
                LogPrompt = LogPrompt,
                Text = Title
            };

            var pa = new ProgressMonArg
            {
                ProgressMon = progressWin,
                TaskLevel = TaskLevel,
                Arguments = Args
            };

            ThreadPool.QueueUserWorkItem(ThreadProc, pa);

            // reset to defaults
            TaskLevel = 0;
            LogPrompt = false;

            // Show must be called on the primary thread
            if (OwnerWin is null)
            {
                if (MBlash.g_BlashWin.Visible)
                    progressWin.Show(MBlash.g_BlashWin);
                else if (MBlash.g_BlashServer.Visible)
                    progressWin.Show(MBlash.g_BlashServer);
                else
                    progressWin.Show();
            }
            else
            {
                progressWin.Show(OwnerWin);
                OwnerWin = null;
            }
        }
    }
}
