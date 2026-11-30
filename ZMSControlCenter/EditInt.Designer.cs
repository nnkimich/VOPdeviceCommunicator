namespace E3000Communicator
{
    partial class EditInt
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
            this.textBoxCondition = new System.Windows.Forms.TextBox();
            this.textBoxDown = new System.Windows.Forms.TextBox();
            this.textBoxUP = new System.Windows.Forms.TextBox();
            this.textBoxValue = new System.Windows.Forms.TextBox();
            this.buttonOK = new System.Windows.Forms.Button();
            this.textBoxErrors = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // textBoxCondition
            // 
            this.textBoxCondition.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxCondition.Location = new System.Drawing.Point(25, 6);
            this.textBoxCondition.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.textBoxCondition.Name = "textBoxCondition";
            this.textBoxCondition.ReadOnly = true;
            this.textBoxCondition.Size = new System.Drawing.Size(834, 51);
            this.textBoxCondition.TabIndex = 0;
            // 
            // textBoxDown
            // 
            this.textBoxDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxDown.Location = new System.Drawing.Point(25, 93);
            this.textBoxDown.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.textBoxDown.Name = "textBoxDown";
            this.textBoxDown.ReadOnly = true;
            this.textBoxDown.Size = new System.Drawing.Size(246, 51);
            this.textBoxDown.TabIndex = 1;
            this.textBoxDown.TextChanged += new System.EventHandler(this.textBoxDown_TextChanged);
            // 
            // textBoxUP
            // 
            this.textBoxUP.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxUP.Location = new System.Drawing.Point(613, 93);
            this.textBoxUP.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.textBoxUP.Name = "textBoxUP";
            this.textBoxUP.ReadOnly = true;
            this.textBoxUP.Size = new System.Drawing.Size(246, 51);
            this.textBoxUP.TabIndex = 2;
            this.textBoxUP.TextChanged += new System.EventHandler(this.textBoxUP_TextChanged);
            // 
            // textBoxValue
            // 
            this.textBoxValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxValue.Location = new System.Drawing.Point(319, 93);
            this.textBoxValue.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.textBoxValue.Name = "textBoxValue";
            this.textBoxValue.Size = new System.Drawing.Size(246, 51);
            this.textBoxValue.TabIndex = 3;
            this.textBoxValue.TextChanged += new System.EventHandler(this.textBoxValue_TextChanged);
            this.textBoxValue.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxValue_KeyDown);
            // 
            // buttonOK
            // 
            this.buttonOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonOK.Location = new System.Drawing.Point(319, 169);
            this.buttonOK.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(246, 77);
            this.buttonOK.TabIndex = 5;
            this.buttonOK.Text = "OK";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // textBoxErrors
            // 
            this.textBoxErrors.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxErrors.Location = new System.Drawing.Point(25, 279);
            this.textBoxErrors.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.textBoxErrors.Name = "textBoxErrors";
            this.textBoxErrors.ReadOnly = true;
            this.textBoxErrors.Size = new System.Drawing.Size(835, 51);
            this.textBoxErrors.TabIndex = 6;
            // 
            // EditInt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 354);
            this.Controls.Add(this.textBoxErrors);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.textBoxValue);
            this.Controls.Add(this.textBoxUP);
            this.Controls.Add(this.textBoxDown);
            this.Controls.Add(this.textBoxCondition);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "EditInt";
            this.Text = "EditInt";
            this.Load += new System.EventHandler(this.EditInt_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxCondition;
        private System.Windows.Forms.TextBox textBoxDown;
        private System.Windows.Forms.TextBox textBoxUP;
        private System.Windows.Forms.TextBox textBoxValue;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.TextBox textBoxErrors;
    }
}