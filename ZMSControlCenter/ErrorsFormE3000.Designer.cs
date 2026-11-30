namespace E3000Communicator
{
    partial class ErrorsFormE3000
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
            this.textBoxErrors = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // textBoxErrors
            // 
            this.textBoxErrors.Location = new System.Drawing.Point(13, 11);
            this.textBoxErrors.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxErrors.Multiline = true;
            this.textBoxErrors.Name = "textBoxErrors";
            this.textBoxErrors.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxErrors.Size = new System.Drawing.Size(1604, 370);
            this.textBoxErrors.TabIndex = 0;
            // 
            // ErrorsFormE3000
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1630, 395);
            this.Controls.Add(this.textBoxErrors);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ErrorsFormE3000";
            this.Text = "ErrorsFormE3000";
            this.Load += new System.EventHandler(this.ErrorsFormE3000_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxErrors;
    }
}