using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Blash
{
    public class SystemMenu
    {
        private IntPtr m_SystemMenuHandle;

        // Win32 API references:
        //   GetSystemMenu:  https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-getsystemmenu
        //   AppendMenu:     https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-appendmenua
        //   RemoveMenu:     https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-removemenu

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hwnd, bool bRevert);

        [DllImport("user32.dll", EntryPoint = "AppendMenuA")]
        private static extern bool AppendMenu(IntPtr hMenu, int wFlags, int wIDNewItem, string lpNewItem);

        [DllImport("user32.dll")]
        private static extern bool RemoveMenu(IntPtr hMenu, int nPosition, int wFlags);

        private const int MF_BYPOSITION = 0x0400;
        private const int MF_SEPARATOR  = 0x0800;
        private const int MF_REMOVE     = 0x1000;
        private const int WM_SYSCOMMAND = 0x0112;

        /// <summary>Returns the system menu handle for the given window handle.</summary>
        public IntPtr GetSysMenuHandle(IntPtr frmHandle) => GetSystemMenu(frmHandle, false);

        /// <summary>Removes the menu item at the given zero-based position.</summary>
        public bool RemoveSysMenu(int mnuPosition) => RemoveMenu(m_SystemMenuHandle, mnuPosition, MF_REMOVE);

        /// <summary>Appends a menu item with the given ID and display text.</summary>
        public bool AppendSysMenu(int menuID, string mnuText) => AppendMenu(m_SystemMenuHandle, 0, menuID, mnuText);

        /// <summary>Appends a separator bar to the end of the system menu.</summary>
        public bool AppendSeparator() => AppendMenu(m_SystemMenuHandle, MF_SEPARATOR, 0, null);

        /// <summary>
        /// Returns the WParam command ID when the message is WM_SYSCOMMAND, otherwise 0.
        /// Override WndProc in the host form and call this to dispatch custom menu events:
        /// <code>
        ///   protected override void WndProc(ref Message m)
        ///   {
        ///       int cmd = _sysMenu.GetWParam(ref m);
        ///       if (cmd == MY_MENU_ID) { /* handle */ }
        ///       base.WndProc(ref m);
        ///   }
        /// </code>
        /// </summary>
        public int GetWParam(ref Message messg)
            => messg.Msg == WM_SYSCOMMAND ? messg.WParam.ToInt32() : 0;

        public SystemMenu(IntPtr winHandle)
        {
            m_SystemMenuHandle = GetSysMenuHandle(winHandle);
        }
    }
}
