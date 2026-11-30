using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SerialPortTest;
using E1000Communicator;

namespace E10Communicator
{
    static class E10Communicator
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            SerialPortTest.SerialPortTest.isE1000 = false;
            SerialPortTest.SerialPortTest.furnaceType = SerialPortTest.FurnaceType.E10;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Form1 xxx=new Form1();
            xxx.Text="E10 Com Port Select";
         //   xxx.Update();
         //   Application.Run(xxx);
            xxx.ShowDialog();   
            if (E1000Communicator.E1000CommunicatorData.port != null)
            {
                Form2 yyy = new Form2();
                yyy.Text = "E10 Communicator via serial port " + E1000CommunicatorData.port;
                Application.Run(yyy);
            }
        }
    }
}
