using System;
using System.Windows.Forms;

namespace E3000Communicator
{
    public class E1000CommunicatorData
    {
        public static string port;
        internal static OvenSerialConnection Connection;
        public static bool isE1000 = true;
    }

    static class E1000Communicator
    {
        [STAThread]
        static void Main()
        {
            SerialPortTest.SerialPortTest.furnaceType = SerialPortTest.FurnaceType.E1000;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ProgramModeSelect());
        }
    }
}
