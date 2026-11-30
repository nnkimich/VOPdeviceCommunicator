using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SerialPortTest;
using E1000Communicator;

namespace ZirconMasterS_Communicator
{
   
    static class ZMSCommunicator
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            SerialPortTest.SerialPortTest.furnaceType = SerialPortTest.FurnaceType.ZMS;
            E1000CommunicatorData.isE1000 = false;
            E1000Communicator.Form1 ZMSForm1= new E1000Communicator.Form1();
            ZMSForm1.Text = "ZirconMaster S - Com Port Select";
            Application.Run(ZMSForm1);
            if (E1000CommunicatorData.port != null)
            {
                E1000Communicator.Form2 ZMSForm2 = new E1000Communicator.Form2();
                ZMSForm2.Text = "Zircon Master S Communication via Serial Port " + E1000CommunicatorData.port;
                ZMSForm2.disableUnusedControls();
                Application.Run(ZMSForm2);
            }
        }
    }
}
