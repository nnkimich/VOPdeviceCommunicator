using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SerialPortTest;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

namespace E3000Communicator
{
   
 
    public class E1000CommunicatorData
    {
        public static string[] devIn = Win32DeviceMgmt.GetAllComPortsList();
        public static string port = null;
        public static bool isE1000 = true;

    }
    static class E1000Communicator
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// 

        [STAThread]
        static void Main()
        {
            SerialPortTest.SerialPortTest.furnaceType = SerialPortTest.FurnaceType.E1000;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SelectComPortForm());
            if (E1000CommunicatorData.port != null)
            {
                Application.Run(new MainE15CommForm());
                //SerialPortTest.SerialPortTest.myPort.PortName = "xxx";
            }
        }
    }
}
