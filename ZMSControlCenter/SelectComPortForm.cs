using SerialPortTest;
using System;
using System.Windows.Forms;

namespace E3000Communicator
{
    public partial class SelectComPortForm : Form
    {
        public int baudRate = 9600;
        private bool opening;
        internal event EventHandler PortConnected;

        public SelectComPortForm()
        {
            InitializeComponent();
            RefreshPorts(this, EventArgs.Empty);
        }

        private void RefreshPorts(object sender, EventArgs e)
        {
            ComPortListBox.Items.Clear();
            ComPortListBox.Items.AddRange(Win32DeviceMgmt.GetAllComPortsList());

            portListLabel.Text = ComPortListBox.Items.Count > 0 ? "Available COM ports" : "No COM ports found";
            UpdateConnectButton(this, EventArgs.Empty);
        }

        private void UpdateConnectButton(object sender, EventArgs e)
        {
            button1.Enabled = !opening && ComPortListBox.SelectedItem != null;
        }

        private async void ConnectPort(object sender, EventArgs e)
        {
            string selectedPort = ComPortListBox.SelectedItem as string;
            if (opening || selectedPort == null)
            {
                return;
            }

            string portName = selectedPort.Split(' ')[0];
            opening = true;
            UpdateConnectButton(this, EventArgs.Empty);
            refreshButton.Enabled = false;
            OvenSerialConnection connection;
            try
            {
                connection = await OvenSerialConnection.OpenAsync(portName, baudRate);
            }
            catch (Exception error) when (OvenSerialConnection.IsPortError(error) || error is ArgumentException)
            {
                if (!IsDisposed)
                {
                    MessageBox.Show(this, "Could not open " + portName + ".\n" + error.Message,
                        "COM Port", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                return;
            }
            finally
            {
                opening = false;
                if (!IsDisposed)
                {
                    refreshButton.Enabled = true;
                    UpdateConnectButton(this, EventArgs.Empty);
                }
            }

            if (IsDisposed || !Visible)
            {
                try
                {
                    await connection.CloseAsync();
                }
                catch (Exception error) when (OvenSerialConnection.IsPortError(error))
                {
                    System.Diagnostics.Debug.WriteLine(error);
                }

                return;
            }

            E1000CommunicatorData.Connection = connection;
            E1000CommunicatorData.port = portName;
            var connected = PortConnected;
            if (connected != null)
            {
                connected(this, EventArgs.Empty);
            }
            else
            {
                Close();
            }
        }
    }
}
