namespace E15Communicator
{
   
    partial class FormEditorUserPrograms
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
            this.listBoxSourcePrograms = new System.Windows.Forms.ListBox();
            this.ButtonReadFile = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBoxSourcePrograms
            // 
            this.listBoxSourcePrograms.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listBoxSourcePrograms.FormattingEnabled = true;
            this.listBoxSourcePrograms.HorizontalScrollbar = true;
            this.listBoxSourcePrograms.ItemHeight = 14;
            this.listBoxSourcePrograms.Location = new System.Drawing.Point(538, 22);
            this.listBoxSourcePrograms.Name = "listBoxSourcePrograms";
            this.listBoxSourcePrograms.Size = new System.Drawing.Size(222, 270);
            this.listBoxSourcePrograms.TabIndex = 0;
            // 
            // ButtonReadFile
            // 
            this.ButtonReadFile.Location = new System.Drawing.Point(555, 314);
            this.ButtonReadFile.Name = "ButtonReadFile";
            this.ButtonReadFile.Size = new System.Drawing.Size(190, 45);
            this.ButtonReadFile.TabIndex = 1;
            this.ButtonReadFile.Text = "Open User Programs DB File\r\n";
            this.ButtonReadFile.UseVisualStyleBackColor = true;
            this.ButtonReadFile.Click += new System.EventHandler(this.button1_Click);
            // 
            // FormEditorUserPrograms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1074, 569);
            this.Controls.Add(this.ButtonReadFile);
            this.Controls.Add(this.listBoxSourcePrograms);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "FormEditorUserPrograms";
            this.Text = "FormEditorUserPrograms";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxSourcePrograms;
        private System.Windows.Forms.Button ButtonReadFile;
    }
}