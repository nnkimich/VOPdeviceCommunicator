namespace E3000Communicator
{
    partial class SelectComPortForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ComPortListBox = new System.Windows.Forms.ListBox();
            this.button1 = new System.Windows.Forms.Button();
            this.refreshButton = new System.Windows.Forms.Button();
            this.portListLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // ComPortListBox
            // 
            this.ComPortListBox.FormattingEnabled = true;
            this.ComPortListBox.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.ComPortListBox.ItemHeight = 16;
            this.ComPortListBox.Location = new System.Drawing.Point(12, 36);
            this.ComPortListBox.Margin = new System.Windows.Forms.Padding(4);
            this.ComPortListBox.Name = "ComPortListBox";
            this.ComPortListBox.Size = new System.Drawing.Size(450, 132);
            this.ComPortListBox.TabIndex = 0;
            this.ComPortListBox.SelectedIndexChanged += new System.EventHandler(this.UpdateConnectButton);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 180);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(168, 28);
            this.button1.TabIndex = 1;
            this.button1.Text = "&Connect";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.ConnectPort);
            //
            // refreshButton
            //
            this.refreshButton.Location = new System.Drawing.Point(188, 180);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new System.Drawing.Size(120, 28);
            this.refreshButton.TabIndex = 2;
            this.refreshButton.Text = "&Refresh";
            this.refreshButton.UseVisualStyleBackColor = true;
            this.refreshButton.Click += new System.EventHandler(this.RefreshPorts);
            //
            // portListLabel
            //
            this.portListLabel.AutoSize = true;
            this.portListLabel.Location = new System.Drawing.Point(12, 12);
            this.portListLabel.Name = "portListLabel";
            this.portListLabel.Text = "Available COM ports";
            // 
            // SelectComPortForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(474, 224);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.refreshButton);
            this.Controls.Add(this.portListLabel);
            this.Controls.Add(this.ComPortListBox);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "SelectComPortForm";
            this.Text = "E3000 Communicator - Select COM Port";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox ComPortListBox;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Label portListLabel;
        
    }
}

