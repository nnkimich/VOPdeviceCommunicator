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
            this.SuspendLayout();
            // 
            // ComPortListBox
            // 
            this.ComPortListBox.FormattingEnabled = true;
            this.ComPortListBox.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.ComPortListBox.ItemHeight = 16;
            this.ComPortListBox.Location = new System.Drawing.Point(3, 4);
            this.ComPortListBox.Margin = new System.Windows.Forms.Padding(4);
            this.ComPortListBox.Name = "ComPortListBox";
            this.ComPortListBox.Size = new System.Drawing.Size(317, 116);
            this.ComPortListBox.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(3, 128);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(168, 28);
            this.button1.TabIndex = 1;
            this.button1.Text = "select Com Port\r\n";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.button1_MouseClick);
            // 
            // SelectComPortForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(924, 327);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.ComPortListBox);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "SelectComPortForm";
            this.Text = "E3000 Communicator - Select COM Port";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox ComPortListBox;
        private System.Windows.Forms.Button button1;
        
    }
}

