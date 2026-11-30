using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E3000Communicator
{
    public partial class ProgramModeSelect : Form
    {
        private bool disconnecting;
        private Form currentPage;
        private E3xF3ProgramEditorForm programEditor;
        private SelectComPortForm portSelector;
        private MainE15CommForm usbOperations;
        private LiveControlForm liveControl;
        private LiveProgramForm liveProgramming;

        public ProgramModeSelect()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ShowProgramEditor(this, EventArgs.Empty);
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

            _ = CloseSerialPortAsync();
            base.OnFormClosed(e);
        }

        private bool CanLeavePage()
        {
            if (usbOperations != null && usbOperations.IsTransferInProgress)
            {
                MessageBox.Show(this, "Wait for the USB transfer to finish or stop it in USB Operations.",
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

        private void UpdateMenu()
        {
            string port = E1000CommunicatorData.port;
            bool connected = port != null;
            portStatus.Text = disconnecting ? "Closing COM port…" :
                (connected ? "Connected to " + port : "No COM port connected");
            selectPortMenuItem.Enabled = !connected && !disconnecting;
            usbOperationsMenuItem.Enabled = connected;
            disconnectMenuItem.Enabled = connected;
            liveControlMenu.Enabled = connected;
            ovenProgramFileMenuItem.Enabled = connected;
            programEditorMenuItem.Checked = currentPage != null && currentPage == programEditor;
            usbOperationsMenuItem.Checked = currentPage != null && currentPage == usbOperations;
            selectPortMenuItem.Checked = currentPage != null && currentPage == portSelector;
            liveMonitorMenuItem.Checked = currentPage != null && currentPage == liveControl;
            liveProgrammingMenuItem.Checked = currentPage != null && currentPage == liveProgramming;
            saveMenuItem.Enabled = programEditorMenuItem.Checked && programEditor.CanSaveProgramFile;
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
            if (usbOperations == null || !CanLeavePage())
            {
                return;
            }

            ShowPage(programEditor, "Program Editor");
            usbOperations.Dispose();
            usbOperations = null;
            if (liveProgramming != null)
            {
                liveProgramming.Dispose();
                liveProgramming = null;
            }

            MainE15CommForm.sendProgramFile.Clear();
            MainE15CommForm.fileNamesave = null;

            disconnecting = true;
            Task closing = CloseSerialPortAsync();
            UpdateMenu();
            try
            {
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
