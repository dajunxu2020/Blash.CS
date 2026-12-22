using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace WPSNET.Utils
{
    public class WinUtils
    {
        public static object CreateObject(string ProgID)
        {
            Type? objectType = Type.GetTypeFromProgID(ProgID);

            if (objectType == null)
            {
                throw new NullReferenceException($"Failed to create {ProgID} object.");
            }

            object? obj = Activator.CreateInstance(objectType);

            if (obj == null)
            {
                throw new COMException($"Failed to create an object for {ProgID}");
            }

            return obj;
        }

        public static void KillProcess(string processName)
        {
            //if (!IsProcessRunning(processName))
                //return;
            foreach (var process in Process.GetProcessesByName(processName))
            {
                process.Kill();
            } 
        }

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern int GetWindowThreadProcessId(IntPtr hWnd, out int processId);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        public static bool IsProcessRunning(string processName)
        {
            bool found = false;
            EnumWindows((hWnd, _) =>
            {
                if (!IsWindowVisible(hWnd)) return true;
                GetWindowThreadProcessId(hWnd, out int pid);
                try
                {
                    var proc = Process.GetProcessById(pid);
                    if (proc.ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase))
                    {
                        var sb = new StringBuilder(256);
                        GetWindowText(hWnd, sb, sb.Capacity);
                        string title = sb.ToString();
                        //Debug.WriteLine($"  Found window: hWnd={hWnd}, PID={pid}, Title='{title}'");
                        if (!string.IsNullOrWhiteSpace(title))
                        {
                            found = true;
                            return false;
                        }
                    }
                }
                catch { }
                return true;
            }, IntPtr.Zero);
            return found;
        }

    }
}
