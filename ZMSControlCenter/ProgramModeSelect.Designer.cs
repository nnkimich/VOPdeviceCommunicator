namespace E3000Communicator
{
    partial class ProgramModeSelect
    {
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileMenu;
        private System.Windows.Forms.ToolStripMenuItem openMenu;
        private System.Windows.Forms.ToolStripMenuItem programFileMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ovenProgramFileMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editMenu;
        private System.Windows.Forms.ToolStripMenuItem programEditorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem connectMenu;
        private System.Windows.Forms.ToolStripMenuItem selectPortMenuItem;
        private System.Windows.Forms.ToolStripMenuItem usbOperationsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem disconnectMenuItem;
        private System.Windows.Forms.ToolStripMenuItem liveControlMenu;
        private System.Windows.Forms.ToolStripMenuItem liveMonitorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem liveProgrammingMenuItem;
        private System.Windows.Forms.Label pageTitle;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel portStatus;

        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.e20ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.e1000ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.e3000ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.zMasterSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.openMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.programFileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ovenProgramFileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.programEditorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.connectMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.selectPortMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usbOperationsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.disconnectMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.liveControlMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.liveMonitorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.liveProgrammingMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pageTitle = new System.Windows.Forms.Label();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.portStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.deviceSelected = new System.Windows.Forms.ToolStripStatusLabel();
            this.SelectZirconMS = new System.Windows.Forms.Button();
            this.SelectE3000 = new System.Windows.Forms.Button();
            this.SelectE1000 = new System.Windows.Forms.Button();
            this.SelectE20 = new System.Windows.Forms.Button();
            this.menuStrip.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.fileMenu,
            this.editMenu,
            this.connectMenu,
            this.liveControlMenu});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1758, 48);
            this.menuStrip.TabIndex = 3;
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.e20ToolStripMenuItem,
            this.e1000ToolStripMenuItem,
            this.e3000ToolStripMenuItem,
            this.zMasterSToolStripMenuItem});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(106, 36);
            this.toolStripMenuItem1.Text = "Device";
            // 
            // e20ToolStripMenuItem
            // 
            this.e20ToolStripMenuItem.Name = "e20ToolStripMenuItem";
            this.e20ToolStripMenuItem.Size = new System.Drawing.Size(247, 44);
            this.e20ToolStripMenuItem.Text = "E15";
            // 
            // e1000ToolStripMenuItem
            // 
            this.e1000ToolStripMenuItem.Name = "e1000ToolStripMenuItem";
            this.e1000ToolStripMenuItem.Size = new System.Drawing.Size(247, 44);
            this.e1000ToolStripMenuItem.Text = "E1000";
            // 
            // e3000ToolStripMenuItem
            // 
            this.e3000ToolStripMenuItem.Name = "e3000ToolStripMenuItem";
            this.e3000ToolStripMenuItem.Size = new System.Drawing.Size(247, 44);
            this.e3000ToolStripMenuItem.Text = "E3000";
            // 
            // zMasterSToolStripMenuItem
            // 
            this.zMasterSToolStripMenuItem.Name = "zMasterSToolStripMenuItem";
            this.zMasterSToolStripMenuItem.Size = new System.Drawing.Size(247, 44);
            this.zMasterSToolStripMenuItem.Text = "ZMasterS";
            // 
            // fileMenu
            // 
            this.fileMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openMenu,
            this.saveMenuItem});
            this.fileMenu.Name = "fileMenu";
            this.fileMenu.Size = new System.Drawing.Size(71, 36);
            this.fileMenu.Text = "&File";
            // 
            // openMenu
            // 
            this.openMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.programFileMenuItem,
            this.ovenProgramFileMenuItem});
            this.openMenu.Name = "openMenu";
            this.openMenu.Size = new System.Drawing.Size(292, 44);
            this.openMenu.Text = "&Open";
            // 
            // programFileMenuItem
            // 
            this.programFileMenuItem.Name = "programFileMenuItem";
            this.programFileMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.programFileMenuItem.Size = new System.Drawing.Size(397, 44);
            this.programFileMenuItem.Text = "&Program File...";
            // 
            // ovenProgramFileMenuItem
            // 
            this.ovenProgramFileMenuItem.Name = "ovenProgramFileMenuItem";
            this.ovenProgramFileMenuItem.Size = new System.Drawing.Size(397, 44);
            this.ovenProgramFileMenuItem.Text = "Program File for &Oven...";
            // 
            // saveMenuItem
            // 
            this.saveMenuItem.Name = "saveMenuItem";
            this.saveMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveMenuItem.Size = new System.Drawing.Size(292, 44);
            this.saveMenuItem.Text = "&Save...";
            // 
            // editMenu
            // 
            this.editMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.programEditorMenuItem});
            this.editMenu.Name = "editMenu";
            this.editMenu.Size = new System.Drawing.Size(74, 36);
            this.editMenu.Text = "&Edit";
            // 
            // programEditorMenuItem
            // 
            this.programEditorMenuItem.Name = "programEditorMenuItem";
            this.programEditorMenuItem.Size = new System.Drawing.Size(306, 44);
            this.programEditorMenuItem.Text = "&Program Editor";
            // 
            // connectMenu
            // 
            this.connectMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.selectPortMenuItem,
            this.usbOperationsMenuItem,
            this.disconnectMenuItem});
            this.connectMenu.Name = "connectMenu";
            this.connectMenu.Size = new System.Drawing.Size(123, 36);
            this.connectMenu.Text = "&Connect";
            // 
            // selectPortMenuItem
            // 
            this.selectPortMenuItem.Name = "selectPortMenuItem";
            this.selectPortMenuItem.Size = new System.Drawing.Size(391, 44);
            this.selectPortMenuItem.Text = "&Device and COM Port...";
            // 
            // usbOperationsMenuItem
            // 
            this.usbOperationsMenuItem.Name = "usbOperationsMenuItem";
            this.usbOperationsMenuItem.Size = new System.Drawing.Size(391, 44);
            this.usbOperationsMenuItem.Text = "&USB Operations";
            // 
            // disconnectMenuItem
            // 
            this.disconnectMenuItem.Name = "disconnectMenuItem";
            this.disconnectMenuItem.Size = new System.Drawing.Size(391, 44);
            this.disconnectMenuItem.Text = "&Disconnect";
            // 
            // liveControlMenu
            // 
            this.liveControlMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.liveMonitorMenuItem,
            this.liveProgrammingMenuItem});
            this.liveControlMenu.Name = "liveControlMenu";
            this.liveControlMenu.Size = new System.Drawing.Size(162, 36);
            this.liveControlMenu.Text = "&Live Control";
            // 
            // liveMonitorMenuItem
            // 
            this.liveMonitorMenuItem.Name = "liveMonitorMenuItem";
            this.liveMonitorMenuItem.Size = new System.Drawing.Size(366, 44);
            this.liveMonitorMenuItem.Text = "&Monitor and Control";
            // 
            // liveProgrammingMenuItem
            // 
            this.liveProgrammingMenuItem.Name = "liveProgrammingMenuItem";
            this.liveProgrammingMenuItem.Size = new System.Drawing.Size(366, 44);
            this.liveProgrammingMenuItem.Text = "&Live Programming";
            // 
            // pageTitle
            // 
            this.pageTitle.BackColor = System.Drawing.SystemColors.ControlLight;
            this.pageTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.pageTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.pageTitle.Location = new System.Drawing.Point(0, 48);
            this.pageTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.pageTitle.Name = "pageTitle";
            this.pageTitle.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.pageTitle.Size = new System.Drawing.Size(1758, 66);
            this.pageTitle.TabIndex = 2;
            this.pageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pageTitle.Click += new System.EventHandler(this.pageTitle_Click);
            // 
            // contentPanel
            // 
            this.contentPanel.AutoScroll = true;
            this.contentPanel.Controls.Add(this.SelectZirconMS);
            this.contentPanel.Controls.Add(this.SelectE3000);
            this.contentPanel.Controls.Add(this.SelectE1000);
            this.contentPanel.Controls.Add(this.SelectE20);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 114);
            this.contentPanel.Margin = new System.Windows.Forms.Padding(6);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(1758, 649);
            this.contentPanel.TabIndex = 0;
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.portStatus,
            this.deviceSelected});
            this.statusStrip.Location = new System.Drawing.Point(0, 763);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(2, 0, 28, 0);
            this.statusStrip.Size = new System.Drawing.Size(1758, 42);
            this.statusStrip.TabIndex = 1;
            // 
            // portStatus
            // 
            this.portStatus.Name = "portStatus";
            this.portStatus.Size = new System.Drawing.Size(277, 32);
            this.portStatus.Text = "No COM port connected";
            this.portStatus.Click += new System.EventHandler(this.portStatus_Click);
            // 
            // deviceSelected
            // 
            this.deviceSelected.Name = "deviceSelected";
            this.deviceSelected.Size = new System.Drawing.Size(224, 32);
            this.deviceSelected.Text = "Device not selected";
            this.deviceSelected.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SelectZirconMS
            // 
            this.SelectZirconMS.Location = new System.Drawing.Point(1168, 63);
            this.SelectZirconMS.Name = "SelectZirconMS";
            this.SelectZirconMS.Size = new System.Drawing.Size(235, 62);
            this.SelectZirconMS.TabIndex = 3;
            this.SelectZirconMS.Text = "ZirconMaster S";
            this.SelectZirconMS.UseVisualStyleBackColor = true;
            this.SelectZirconMS.Click += new System.EventHandler(this.SelectZirconMaster);
            // 
            // SelectE3000
            // 
            this.SelectE3000.Location = new System.Drawing.Point(1168, 131);
            this.SelectE3000.Name = "SelectE3000";
            this.SelectE3000.Size = new System.Drawing.Size(235, 62);
            this.SelectE3000.TabIndex = 2;
            this.SelectE3000.Text = "E3000";
            this.SelectE3000.UseVisualStyleBackColor = true;
            this.SelectE3000.Click += new System.EventHandler(this.SelectE3000Device);
            // 
            // SelectE1000
            // 
            this.SelectE1000.Location = new System.Drawing.Point(1168, 199);
            this.SelectE1000.Name = "SelectE1000";
            this.SelectE1000.Size = new System.Drawing.Size(235, 62);
            this.SelectE1000.TabIndex = 1;
            this.SelectE1000.Text = "E1000";
            this.SelectE1000.UseVisualStyleBackColor = true;
            this.SelectE1000.Click += new System.EventHandler(this.SelectE1000Device);
            // 
            // SelectE20
            // 
            this.SelectE20.Location = new System.Drawing.Point(1168, 267);
            this.SelectE20.Name = "SelectE20";
            this.SelectE20.Size = new System.Drawing.Size(235, 62);
            this.SelectE20.TabIndex = 0;
            this.SelectE20.Text = "E15";
            this.SelectE20.UseVisualStyleBackColor = true;
            this.SelectE20.Click += new System.EventHandler(this.SelectE15);
            // 
            // ProgramModeSelect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(1758, 805);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.pageTitle);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Margin = new System.Windows.Forms.Padding(6);
            this.MinimumSize = new System.Drawing.Size(1600, 760);
            this.Name = "ProgramModeSelect";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Zirconmaster Control Center";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem e20ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem e1000ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem e3000ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem zMasterSToolStripMenuItem;
        private System.Windows.Forms.ToolStripStatusLabel deviceSelected;
        private System.Windows.Forms.Button SelectZirconMS;
        private System.Windows.Forms.Button SelectE3000;
        private System.Windows.Forms.Button SelectE1000;
        private System.Windows.Forms.Button SelectE20;
    }
}
