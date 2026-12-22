using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.ServiceProcess;

namespace Blash
{
    public enum ComputerControl
    {
        Suspend   = 0,
        Hibernate = 1,
        Reboot    = 2,
        Shutdown  = 3
    }

    public class InternetHost : UdpClient
    {
        [DllImport("user32.dll")]
        public static extern int ExitWindowsEx(int uFlags, int dwReason);

        // this is needed to send broadcast packet
        public void SetClientToBrodcastMode()
        {
            if (Active)
                Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Broadcast, 0);
        }

        public static void WakeUp(string macAddress)
        {
            var client = new InternetHost();
            client.Connect(new IPAddress(4294967295L), 12287);
            client.SetClientToBrodcastMode();

            int counter = 0;
            byte[] bytes = new byte[1024];

            for (int y = 0; y < 6; y++)
                bytes[counter++] = 0xFF;

            for (int y = 0; y < 16; y++)
            {
                int i = 0;
                for (int z = 0; z < 6; z++)
                {
                    bytes[counter++] = byte.Parse(macAddress.Substring(i, 2), NumberStyles.HexNumber);
                    i += 2;
                }
            }

            client.Send(bytes, 1024);
        }

        public static int StopServies(params string[] serviceNames) => StopServies(serviceNames, ".");

        public static int StopServies(string[] serviceNames, string hostName)
        {
            int count = 0;
            var controller = new ServiceController();

            foreach (string name in serviceNames)
            {
                controller.MachineName = hostName;
                controller.ServiceName = name;
                controller.Refresh();

                if (controller.Status == ServiceControllerStatus.Stopped)
                {
                    count++;
                }
                else
                {
                    try
                    {
                        controller.Stop();
                        int timeout = 15;
                        do
                        {
                            timeout--;
                            Thread.Sleep(1000);
                            controller.Refresh();
                        }
                        while (controller.Status != ServiceControllerStatus.Stopped && timeout > 0);
                    }
                    catch { }

                    if (controller.Status == ServiceControllerStatus.Stopped)
                        count++;
                }
            }
            return count;
        }

        public static int CheckRunningPrograms(params string[] programNames)
        {
            int count = 0;
            foreach (string name in programNames)
            {
                if (Process.GetProcessesByName(name).Length > 0)
                    count++;
            }
            return count;
        }

        public static void Shutdown() => Process.Start("ShutDown", "/s /f");
        public static void Reboot()   => Process.Start("ShutDown", "/r /f");

        public static void LogOff(bool force) => ExitWindowsEx(force ? 4 : 0, 0);
    }
}
