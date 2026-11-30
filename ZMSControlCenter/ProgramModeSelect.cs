extern alias E3000External;

using System;
using System.Drawing;
using System.IO.Ports;
using System.Threading.Tasks;
using System.Windows.Forms;
using SerialPortTest;
using LegacyE1000Data = global::E1000Communicator.E1000CommunicatorData;
using LegacyE1000Form = global::E1000Communicator.Form2;
using LegacyE3000Data = E3000External::E3000Communicator.E1000CommunicatorData;
using LegacyE3000Form = E3000External::E3000Communicator.MainE15CommForm;

namespace E3000Communicator
{
    public partial class ProgramModeSelect : Form
    {
        private bool disconnecting;
        private bool connecting;
        private Form currentPage;
        private Form legacyOperations;
        private SerialPort legacyPort;
        private Panel deviceSelectionPanel;
        private ComboBox deviceSelector;
        private ComboBox portSelectorComboBox;
        private Button connectButton;
        private E3xF3ProgramEditorForm programEditor;
        private SelectComPortForm portSelector;
        private MainE15CommForm usbOperations;
        private LiveControlForm liveControl;
        private LiveProgramForm liveProgramming;

        public ProgramModeSelect()
        {
            InitializeComponent();
            BuildDeviceSelectionPanel();
            WireMenuCommands();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ShowDeviceSelection();
            RefreshPorts(this, EventArgs.Empty);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = !CanLeavePage();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (liveControl != null)
            {
                liveControl.StopMonitoring();
                liveControl.Dispose();
            }

            if (liveProgramming != null)
            {
                liveProgramming.CancelCommunication();
                liveProgramming.Dispose();
            }

            if (legacyPort != null)
            {
                legacyPort.DataReceived -= SerialPortTest.SerialPortTest.myPortReceiver;
                legacyPort.Dispose();
                legacyPort = null;
                SerialPortTest.SerialPortTest.myPort = null;
            }

            _ = CloseSerialPortAsync();
            base.OnFormClosed(e);
        }

        private bool CanLeavePage()
        {
            bool transferInProgress = usbOperations != null && usbOperations.IsTransferInProgress;
            transferInProgress |= legacyOperations is E15Communicator.MainE15CommForm e15 && e15.IsTransferInProgress;
            transferInProgress |= legacyOperations is LegacyE1000Form e1000 && e1000.IsTransferInProgress;
            transferInProgress |= legacyOperations is LegacyE3000Form e3000 && e3000.IsTransferInProgress;
            if (transferInProgress)
            {
                MessageBox.Show(this, "Wait for the transfer to finish or stop it in the communicator.",
                    "Transfer in progress", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            return true;
        }

        private void ShowPage(Form page, string title)
        {
            if (currentPage != page)
            {
                contentPanel.SuspendLayout();
                try
                {
                    deviceSelectionPanel.Hide();
                    if (currentPage != null)
                    {
                        if (currentPage == liveControl)
                        {
                            liveControl.StopMonitoring();
                        }
                        else if (currentPage == liveProgramming)
                        {
                            liveProgramming.CancelCommunication();
                        }

                        currentPage.Hide();
                    }

                    if (liveControl != null && liveControl == currentPage)
                    {
                        liveControl.Dispose();
                        liveControl = null;
                    }

                    if (portSelector != null && portSelector == currentPage)
                    {
                        portSelector.Dispose();
                        portSelector = null;
                    }

                    currentPage = page;
                    contentPanel.AutoScrollPosition = Point.Empty;
                    if (page.Parent == null)
                    {
                        Size clientSize = page.ClientSize;
                        page.TopLevel = false;
                        page.FormBorderStyle = FormBorderStyle.None;
                        page.ClientSize = clientSize;
                        contentPanel.Controls.Add(page);
                    }

                    page.Location = Point.Empty;
                    page.Show();
                    page.Focus();
                }
                finally
                {
                    contentPanel.ResumeLayout();
                }
            }

            pageTitle.Text = title;
            UpdateMenu();
        }

        private void BuildDeviceSelectionPanel()
        {
            SelectE20.Visible = false;
            SelectE1000.Visible = false;
            SelectE3000.Visible = false;
            SelectZirconMS.Visible = false;

            deviceSelectionPanel = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            var layout = new TableLayoutPanel
            {
                AutoSize = true,
                ColumnCount = 3,
                RowCount = 3,
                Location = new Point(32, 32),
                Padding = new Padding(12)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            deviceSelector = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            deviceSelector.Items.AddRange(new object[] { "E15", "E1000", "E3000", "ZirconMaster S" });
            deviceSelector.SelectedIndexChanged += (sender, args) => UpdateMenu();
            portSelectorComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            portSelectorComboBox.SelectedIndexChanged += (sender, args) => UpdateConnectButton();
            connectButton = new Button { Text = "Connect", AutoSize = true, Enabled = false };
            connectButton.Click += ConnectSelectedDevice;
            var refreshButton = new Button { Text = "Refresh ports", AutoSize = true };
            refreshButton.Click += RefreshPorts;

            layout.Controls.Add(new Label { Text = "Device", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            layout.Controls.Add(deviceSelector, 1, 0);
            layout.Controls.Add(new Label { Text = "COM port", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            layout.Controls.Add(portSelectorComboBox, 1, 1);
            layout.Controls.Add(refreshButton, 2, 1);
            layout.Controls.Add(connectButton, 1, 2);

            deviceSelectionPanel.Controls.Add(layout);
            contentPanel.Controls.Add(deviceSelectionPanel);
            deviceSelectionPanel.BringToFront();
        }

        private void WireMenuCommands()
        {
            selectPortMenuItem.Click += ShowDeviceSelectionFromMenu;
            usbOperationsMenuItem.Click += ShowUsbOperations;
            disconnectMenuItem.Click += Disconnect;
            liveMonitorMenuItem.Click += ShowLiveControl;
            liveProgrammingMenuItem.Click += ShowLiveProgramming;
            programEditorMenuItem.Click += ShowProgramEditor;
            programFileMenuItem.Click += OpenProgramFile;
            saveMenuItem.Click += SaveProgramFile;
            ovenProgramFileMenuItem.Click += OpenOvenProgramFile;
            e20ToolStripMenuItem.Click += (sender, args) => SelectDevice("E15");
            e1000ToolStripMenuItem.Click += (sender, args) => SelectDevice("E1000");
            e3000ToolStripMenuItem.Click += (sender, args) => SelectDevice("E3000");
            zMasterSToolStripMenuItem.Click += (sender, args) => SelectDevice("ZirconMaster S");
        }

        private void ShowDeviceSelection()
        {
            if (currentPage != null)
            {
                if (!currentPage.IsDisposed)
                {
                    currentPage.Hide();
                }

                currentPage = null;
            }

            deviceSelectionPanel.Show();
            deviceSelectionPanel.BringToFront();
            pageTitle.Text = "Select device and COM port";
            UpdateMenu();
        }

        private void ShowDeviceSelectionFromMenu(object sender, EventArgs e)
        {
            if (CanLeavePage())
            {
                ShowDeviceSelection();
            }
        }

        private void SelectDevice(string device)
        {
            if (E1000CommunicatorData.port != null || legacyPort != null)
            {
                return;
            }

            if (deviceSelector.Items.Contains(device))
            {
                deviceSelector.SelectedItem = device;
            }

            if (CanLeavePage())
            {
                ShowDeviceSelection();
            }
        }

        private void SelectE15(object sender, EventArgs e) { SelectDevice("E15"); }
        private void SelectE1000Device(object sender, EventArgs e) { SelectDevice("E1000"); }
        private void SelectE3000Device(object sender, EventArgs e) { SelectDevice("E3000"); }
        private void SelectZirconMaster(object sender, EventArgs e) { SelectDevice("ZirconMaster S"); }

        private void RefreshPorts(object sender, EventArgs e)
        {
            string previouslySelected = portSelectorComboBox.SelectedItem as string;
            portSelectorComboBox.Items.Clear();
            portSelectorComboBox.Items.AddRange(Win32DeviceMgmt.GetAllComPortsList());
            if (previouslySelected != null && portSelectorComboBox.Items.Contains(previouslySelected))
            {
                portSelectorComboBox.SelectedItem = previouslySelected;
            }
            else if (portSelectorComboBox.Items.Count > 0)
            {
                portSelectorComboBox.SelectedIndex = 0;
            }

            UpdateConnectButton();
        }

        private void UpdateConnectButton()
        {
            bool connected = E1000CommunicatorData.port != null || legacyPort != null;
            connectButton.Enabled = !connecting && !disconnecting && !connected &&
                deviceSelector.SelectedItem != null && portSelectorComboBox.SelectedItem != null;
        }

        private async void ConnectSelectedDevice(object sender, EventArgs e)
        {
            string selectedDevice = deviceSelector.SelectedItem as string;
            string selectedPort = portSelectorComboBox.SelectedItem as string;
            if (connecting || selectedDevice == null || selectedPort == null)
            {
                return;
            }

            string portName = selectedPort.Split(' ')[0];
            connecting = true;
            UpdateConnectButton();
            try
            {
                if (selectedDevice != "ZirconMaster S")
                {
                    ConnectLegacyDevice(selectedDevice, portName);
                }
                else
                {
                    await ConnectModernDeviceAsync(selectedDevice, portName);
                }
            }
            finally
            {
                connecting = false;
                UpdateConnectButton();
            }
        }

        private void ConnectLegacyDevice(string device, string portName)
        {
            var port = new SerialPort(portName, 9600);
            port.DataReceived += SerialPortTest.SerialPortTest.myPortReceiver;
            try
            {
                port.Open();
                SerialPortTest.SerialPortTest.myPort = port;
                SerialPortTest.SerialPortTest.furnaceType = FurnaceType.E1000;
                SerialPortTest.SerialPortTest.isE1000 = true;

                if (device == "E15")
                {
                    E15Communicator.E1000CommunicatorData.port = portName;
                    E15Communicator.E1000CommunicatorData.isE1000 = true;
                    legacyOperations = new E15Communicator.MainE15CommForm();
                }
                else if (device == "E1000")
                {
                    LegacyE1000Data.port = portName;
                    LegacyE1000Data.isE1000 = true;
                    legacyOperations = new LegacyE1000Form();
                }
                else
                {
                    LegacyE3000Data.port = portName;
                    LegacyE3000Data.isE1000 = true;
                    legacyOperations = new LegacyE3000Form();
                }

                legacyPort = port;
                ShowPage(legacyOperations, device + " Communicator");
            }
            catch (Exception error) when (error is UnauthorizedAccessException || error is InvalidOperationException ||
                error is System.IO.IOException || error is ArgumentException)
            {
                port.DataReceived -= SerialPortTest.SerialPortTest.myPortReceiver;
                port.Dispose();
                SerialPortTest.SerialPortTest.myPort = null;
                MessageBox.Show(this, "Could not open " + portName + ".\n" + error.Message,
                    "COM Port", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ConnectModernDeviceAsync(string device, string portName)
        {
            OvenSerialConnection connection;
            try
            {
                connection = await OvenSerialConnection.OpenAsync(portName, 9600);
            }
            catch (Exception error) when (OvenSerialConnection.IsPortError(error) || error is ArgumentException)
            {
                MessageBox.Show(this, "Could not open " + portName + ".\n" + error.Message,
                    "COM Port", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (IsDisposed)
            {
                await connection.CloseAsync();
                return;
            }

            SerialPortTest.SerialPortTest.furnaceType = device == "ZirconMaster S" ? FurnaceType.ZMS : FurnaceType.E1000;
            SerialPortTest.SerialPortTest.isE1000 = device == "E3000";
            E1000CommunicatorData.isE1000 = device == "E3000";
            E1000CommunicatorData.Connection = connection;
            E1000CommunicatorData.port = portName;
            usbOperations = new MainE15CommForm();
            usbOperations.LiveControlRequested += ShowLiveControl;
            usbOperations.LiveProgrammingRequested += ShowLiveProgramming;
            ShowPage(usbOperations, device + " Communicator");
        }

        private void UpdateMenu()
        {
            string port = E1000CommunicatorData.port ?? (legacyPort == null ? null : legacyPort.PortName);
            bool connected = port != null;
            deviceSelected.Text = deviceSelector.SelectedItem == null ? "Device not selected" : "Device: " + deviceSelector.SelectedItem;
            deviceSelector.Enabled = !connected && !disconnecting;
            portSelectorComboBox.Enabled = !connected && !disconnecting;
            portStatus.Text = disconnecting ? "Closing COM port…" :
                (connected ? "Connected to " + port : "No COM port connected");
            selectPortMenuItem.Enabled = !connected && !disconnecting;
            usbOperationsMenuItem.Enabled = connected && usbOperations != null;
            disconnectMenuItem.Enabled = connected && !disconnecting;
            liveControlMenu.Enabled = connected && usbOperations != null;
            ovenProgramFileMenuItem.Enabled = connected && usbOperations != null;
            programEditorMenuItem.Enabled = (deviceSelector.SelectedItem as string) == "ZirconMaster S";
            programFileMenuItem.Enabled = programEditorMenuItem.Enabled;
            saveMenuItem.Enabled = programEditorMenuItem.Enabled && programEditor != null && programEditor.CanSaveProgramFile;
            e20ToolStripMenuItem.Enabled = !connected;
            e1000ToolStripMenuItem.Enabled = !connected;
            e3000ToolStripMenuItem.Enabled = !connected;
            zMasterSToolStripMenuItem.Enabled = !connected;
            programEditorMenuItem.Checked = currentPage != null && currentPage == programEditor;
            usbOperationsMenuItem.Checked = currentPage != null && currentPage == usbOperations;
            selectPortMenuItem.Checked = deviceSelectionPanel.Visible || currentPage != null && currentPage == portSelector;
            liveMonitorMenuItem.Checked = currentPage != null && currentPage == liveControl;
            liveProgrammingMenuItem.Checked = currentPage != null && currentPage == liveProgramming;
            UpdateConnectButton();
        }

        private void ShowProgramEditor(object sender, EventArgs e)
        {
            if (currentPage != programEditor && !CanLeavePage())
            {
                return;
            }

            if (programEditor == null)
            {
                programEditor = new E3xF3ProgramEditorForm();
                programEditor.SaveAvailabilityChanged += (source, args) => UpdateMenu();
            }

            ShowPage(programEditor, "Program Editor");
        }

        private void OpenProgramFile(object sender, EventArgs e)
        {
            ShowProgramEditor(sender, e);
            if (currentPage != null && currentPage == programEditor)
            {
                programEditor.OpenProgramFile();
            }
        }

        private void SaveProgramFile(object sender, EventArgs e)
        {
            if (currentPage != null && currentPage == programEditor)
            {
                programEditor.SaveProgramFile();
            }
        }

        private void ShowPortSelector(object sender, EventArgs e)
        {
            if (usbOperations != null || disconnecting)
            {
                return;
            }

            if (portSelector == null)
            {
                portSelector = new SelectComPortForm();
                portSelector.PortConnected += PortConnected;
            }

            ShowPage(portSelector, "Select COM Port");
        }

        private void PortConnected(object sender, EventArgs e)
        {
            usbOperations = new MainE15CommForm();
            usbOperations.LiveControlRequested += ShowLiveControl;
            usbOperations.LiveProgrammingRequested += ShowLiveProgramming;
            ShowPage(usbOperations, "USB Operations");
        }

        private void ShowUsbOperations(object sender, EventArgs e)
        {
            if (usbOperations != null && (currentPage == usbOperations || CanLeavePage()))
            {
                ShowPage(usbOperations, "USB Operations");
            }
        }

        private void OpenOvenProgramFile(object sender, EventArgs e)
        {
            if (usbOperations != null && CanLeavePage())
            {
                ShowPage(usbOperations, "USB Operations");
                usbOperations.OpenOvenProgramFile();
            }
        }

        private void ShowLiveControl(object sender, EventArgs e)
        {
            if (usbOperations == null || (currentPage != liveControl && !CanLeavePage()))
            {
                return;
            }

            if (liveControl == null)
            {
                liveControl = new LiveControlForm();
            }

            ShowPage(liveControl, "Live Control");
        }

        private void ShowLiveProgramming(object sender, EventArgs e)
        {
            if (usbOperations == null || (currentPage != liveProgramming && !CanLeavePage()))
            {
                return;
            }

            if (liveProgramming == null)
            {
                liveProgramming = new LiveProgramForm();
            }

            ShowPage(liveProgramming, "Live Programming");
        }

        private async void Disconnect(object sender, EventArgs e)
        {
            if (!CanLeavePage())
            {
                return;
            }

            if (liveControl != null)
            {
                liveControl.StopMonitoring();
                liveControl.Dispose();
                liveControl = null;
            }

            if (liveProgramming != null)
            {
                liveProgramming.CancelCommunication();
                liveProgramming.Dispose();
                liveProgramming = null;
            }

            if (usbOperations != null)
            {
                usbOperations.Dispose();
                usbOperations = null;
                MainE15CommForm.sendProgramFile.Clear();
                MainE15CommForm.fileNamesave = null;
            }

            if (legacyOperations != null)
            {
                legacyOperations.Dispose();
                legacyOperations = null;
            }

            disconnecting = true;
            ShowDeviceSelection();
            Task closing = CloseSerialPortAsync();
            try
            {
                if (legacyPort != null)
                {
                    legacyPort.DataReceived -= SerialPortTest.SerialPortTest.myPortReceiver;
                    legacyPort.Close();
                    legacyPort.Dispose();
                    legacyPort = null;
                    SerialPortTest.SerialPortTest.myPort = null;
                    E15Communicator.E1000CommunicatorData.port = null;
                    LegacyE1000Data.port = null;
                    LegacyE3000Data.port = null;
                }

                await closing;
            }
            catch (Exception error) when (OvenSerialConnection.IsPortError(error))
            {
                if (!IsDisposed)
                {
                    MessageBox.Show(this, error.Message, "Could not close COM port",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed)
                {
                    disconnecting = false;
                    UpdateMenu();
                }
            }
        }

        private static Task CloseSerialPortAsync()
        {
            var connection = E1000CommunicatorData.Connection;
            E1000CommunicatorData.Connection = null;
            E1000CommunicatorData.port = null;
            return connection == null ? Task.CompletedTask : connection.CloseAsync();
        }

        private void pageTitle_Click(object sender, EventArgs e)
        {

        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void portStatus_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
