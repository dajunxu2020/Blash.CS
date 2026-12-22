using System.Drawing;
using WPSNET.UI;
 
namespace WPSNET.Common
{
    public class WPSAlert
    {
        private const string WPSNet_Title = "WPSNet";

        public static DialogResult Show(
            string message,
            string title = "Message",
            MessageBoxButtons buttons = MessageBoxButtons.OK,
            MessageBoxIcon icon = MessageBoxIcon.None,
            string? details = null,
            string? errorMessage = null,
            Image? customIcon = null,
            int timeoutSeconds = 0,
            DialogResult timeoutResult = DialogResult.Cancel)
        {
            using AlertMessageBox form = new AlertMessageBox(message, title, buttons, icon, details, errorMessage, customIcon, timeoutSeconds, timeoutResult);
            return form.ShowDialog();
        }

        public static DialogResult ShowWithTimeout(
            string message,
            int timeoutSeconds,
            string title = "Message",
            MessageBoxButtons buttons = MessageBoxButtons.OK,
            MessageBoxIcon icon = MessageBoxIcon.None,
            DialogResult timeoutResult = DialogResult.Cancel)
        {
            return Show(message, title, buttons, icon, timeoutSeconds: timeoutSeconds, timeoutResult: timeoutResult);
        }

        public static DialogResult Confirm(string message)
        {
            return Show(message, $"{WPSNet_Title} - Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        }

        public static DialogResult Proceed(string message)
        {
            return Show(message, $"{WPSNet_Title} - Proceed", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
        }

        public static DialogResult Info(string message)
        {
            return Show(message, $"{WPSNet_Title}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static DialogResult Remind(string message, int countDownSeconds = 5)
        {
            return Show(message, $"{WPSNet_Title} - Reminder", MessageBoxButtons.OK, MessageBoxIcon.Information, timeoutSeconds: countDownSeconds, timeoutResult: DialogResult.OK);
        }

        public static DialogResult Succeed(string message)
        {
            return Show(message, $"{WPSNet_Title}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static DialogResult Warn(string message)
        {
            return Show(message, $"{WPSNet_Title} - Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static DialogResult Error(Exception e)
        {
            return Show(e.Message, $"{WPSNet_Title} - Error", MessageBoxButtons.OK, MessageBoxIcon.Error,
                details: e.ToString());
        }

        public static DialogResult Error(string message)
        {
            return Show(message, $"{WPSNet_Title} - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static DialogResult Error(string message, Exception ex)
        {
            return Show(message, $"{WPSNet_Title} - Error", MessageBoxButtons.OK, MessageBoxIcon.Error,
                details: ex.ToString(), errorMessage: ex.Message);
        }
    }
}
