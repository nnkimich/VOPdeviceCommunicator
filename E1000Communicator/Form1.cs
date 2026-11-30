using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.IO;

namespace E1000Communicator
{
    public partial class Form1 : Form
    {
        public  int baudRate = 9600;
        public Form1()
        {
            InitializeComponent();
            this.Name = "E1000 Communicator - Select COM Port";
            this.ComPortListBox.Items.AddRange(E1000CommunicatorData.devIn);
            
        }

      

        private void button1_MouseClick(object sender, MouseEventArgs e)
        {
            if (ComPortListBox.SelectedIndex < 0)
            {
                MessageBox.Show("Not selected Com Port  " );
                return;
            }
            String butonText = (string)ComPortListBox.Items[ComPortListBox.SelectedIndex];
            E1000CommunicatorData.port = butonText.Split(' ')[0];
            SerialPortTest.SerialPortTest.myPort= new SerialPort(E1000CommunicatorData.port, baudRate);
            SerialPortTest.SerialPortTest.myPort.DataReceived += new SerialDataReceivedEventHandler(SerialPortTest.SerialPortTest.myPortReceiver);
            try
            {
                SerialPortTest.SerialPortTest.myPort.Open();
            }
            catch (Exception )
            {
                MessageBox.Show("error in port openening : " + E1000CommunicatorData.port);
                return;
               // Application.Exit();
            }
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        
    }
}
