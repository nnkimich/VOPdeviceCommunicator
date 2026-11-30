namespace E3000Communicator
{
    partial class E3xF3ProgramEditorForm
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
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.FileOpen = new System.Windows.Forms.Button();
            this.listBoxSourcePrograms = new System.Windows.Forms.ListBox();
            this.button_cur_prog = new System.Windows.Forms.Button();
            this.button_name = new System.Windows.Forms.Button();
            this.button_F1TIME = new System.Windows.Forms.Button();
            this.button_F1TEMP = new System.Windows.Forms.Button();
            this.button_F1RATE = new System.Windows.Forms.Button();
            this.button_F2TIME = new System.Windows.Forms.Button();
            this.button_F2TEMP = new System.Windows.Forms.Button();
            this.button_F2RATE = new System.Windows.Forms.Button();
            this.button_F3TIME = new System.Windows.Forms.Button();
            this.button_F3TEMP = new System.Windows.Forms.Button();
            this.button_F3RATE = new System.Windows.Forms.Button();
            this.textBoxErr = new System.Windows.Forms.TextBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.cbF1 = new System.Windows.Forms.CheckBox();
            this.cbF2 = new System.Windows.Forms.CheckBox();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.textBoxCopy = new System.Windows.Forms.TextBox();
            this.buttonCopy = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.pb = new System.Windows.Forms.PictureBox();
            this.cbMode = new System.Windows.Forms.CheckBox();
            this.cbF3 = new System.Windows.Forms.CheckBox();
            this.cbF4 = new System.Windows.Forms.CheckBox();
            this.button_F4TIME = new System.Windows.Forms.Button();
            this.button_F4TEMP = new System.Windows.Forms.Button();
            this.button_F4RATE = new System.Windows.Forms.Button();
            this.cbF5 = new System.Windows.Forms.CheckBox();
            this.button_F5TIME = new System.Windows.Forms.Button();
            this.button_F5TEMP = new System.Windows.Forms.Button();
            this.button_F5RATE = new System.Windows.Forms.Button();
            this.button_F6TIME = new System.Windows.Forms.Button();
            this.button_F6TEMP = new System.Windows.Forms.Button();
            this.button_F6RATE = new System.Windows.Forms.Button();
            this.cbC1 = new System.Windows.Forms.CheckBox();
            this.button_C1TIME = new System.Windows.Forms.Button();
            this.button_C1TEMP = new System.Windows.Forms.Button();
            this.button_C1RATE = new System.Windows.Forms.Button();
            this.cbC2 = new System.Windows.Forms.CheckBox();
            this.button_C2TIME = new System.Windows.Forms.Button();
            this.button_C2TEMP = new System.Windows.Forms.Button();
            this.button_C2RATE = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pb)).BeginInit();
            this.SuspendLayout();
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // FileOpen
            // 
            this.FileOpen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FileOpen.Location = new System.Drawing.Point(30, 23);
            this.FileOpen.Name = "FileOpen";
            this.FileOpen.Size = new System.Drawing.Size(155, 58);
            this.FileOpen.TabIndex = 0;
            this.FileOpen.Text = "FileOpen";
            this.FileOpen.UseVisualStyleBackColor = true;
            this.FileOpen.Click += new System.EventHandler(this.FileOpen_Click);
            // 
            // listBoxSourcePrograms
            // 
            this.listBoxSourcePrograms.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listBoxSourcePrograms.FormattingEnabled = true;
            this.listBoxSourcePrograms.ItemHeight = 26;
            this.listBoxSourcePrograms.Location = new System.Drawing.Point(30, 102);
            this.listBoxSourcePrograms.Name = "listBoxSourcePrograms";
            this.listBoxSourcePrograms.Size = new System.Drawing.Size(343, 446);
            this.listBoxSourcePrograms.TabIndex = 1;
            this.listBoxSourcePrograms.SelectedIndexChanged += new System.EventHandler(this.listBoxSourcePrograms_SelectedIndexChanged);
            // 
            // button_cur_prog
            // 
            this.button_cur_prog.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_cur_prog.ForeColor = System.Drawing.Color.Red;
            this.button_cur_prog.Location = new System.Drawing.Point(430, 33);
            this.button_cur_prog.Name = "button_cur_prog";
            this.button_cur_prog.Size = new System.Drawing.Size(221, 39);
            this.button_cur_prog.TabIndex = 2;
            this.button_cur_prog.Text = "button_cur_prog";
            this.button_cur_prog.UseVisualStyleBackColor = true;
            this.button_cur_prog.Click += new System.EventHandler(this.button_cur_prog_Click);
            // 
            // button_name
            // 
            this.button_name.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.button_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_name.Location = new System.Drawing.Point(689, 34);
            this.button_name.Name = "button_name";
            this.button_name.Size = new System.Drawing.Size(480, 36);
            this.button_name.TabIndex = 3;
            this.button_name.Text = "button_name";
            this.button_name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_name.UseVisualStyleBackColor = true;
            this.button_name.Click += new System.EventHandler(this.button_name_Click);
            // 
            // button_F1TIME
            // 
            this.button_F1TIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F1TIME.ForeColor = System.Drawing.Color.Red;
            this.button_F1TIME.Location = new System.Drawing.Point(948, 83);
            this.button_F1TIME.Name = "button_F1TIME";
            this.button_F1TIME.Size = new System.Drawing.Size(221, 39);
            this.button_F1TIME.TabIndex = 11;
            this.button_F1TIME.Text = "button3";
            this.button_F1TIME.UseVisualStyleBackColor = true;
            this.button_F1TIME.Click += new System.EventHandler(this.button_F1TIME_Click);
            // 
            // button_F1TEMP
            // 
            this.button_F1TEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F1TEMP.ForeColor = System.Drawing.Color.Red;
            this.button_F1TEMP.Location = new System.Drawing.Point(689, 83);
            this.button_F1TEMP.Name = "button_F1TEMP";
            this.button_F1TEMP.Size = new System.Drawing.Size(221, 39);
            this.button_F1TEMP.TabIndex = 10;
            this.button_F1TEMP.Text = "button2";
            this.button_F1TEMP.UseVisualStyleBackColor = true;
            this.button_F1TEMP.Click += new System.EventHandler(this.button_F1TEMP_Click);
            // 
            // button_F1RATE
            // 
            this.button_F1RATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F1RATE.ForeColor = System.Drawing.Color.Red;
            this.button_F1RATE.Location = new System.Drawing.Point(430, 83);
            this.button_F1RATE.Name = "button_F1RATE";
            this.button_F1RATE.Size = new System.Drawing.Size(221, 39);
            this.button_F1RATE.TabIndex = 9;
            this.button_F1RATE.Text = "button1";
            this.button_F1RATE.UseVisualStyleBackColor = true;
            this.button_F1RATE.Click += new System.EventHandler(this.button_F1RATE_Click);
            // 
            // button_F2TIME
            // 
            this.button_F2TIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F2TIME.ForeColor = System.Drawing.Color.Red;
            this.button_F2TIME.Location = new System.Drawing.Point(948, 128);
            this.button_F2TIME.Name = "button_F2TIME";
            this.button_F2TIME.Size = new System.Drawing.Size(221, 39);
            this.button_F2TIME.TabIndex = 20;
            this.button_F2TIME.Text = "button3";
            this.button_F2TIME.UseVisualStyleBackColor = true;
            this.button_F2TIME.Click += new System.EventHandler(this.button_F2TIME_Click);
            // 
            // button_F2TEMP
            // 
            this.button_F2TEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F2TEMP.ForeColor = System.Drawing.Color.Red;
            this.button_F2TEMP.Location = new System.Drawing.Point(689, 128);
            this.button_F2TEMP.Name = "button_F2TEMP";
            this.button_F2TEMP.Size = new System.Drawing.Size(221, 39);
            this.button_F2TEMP.TabIndex = 19;
            this.button_F2TEMP.Text = "button2";
            this.button_F2TEMP.UseVisualStyleBackColor = true;
            this.button_F2TEMP.Click += new System.EventHandler(this.button_F2TEMP_Click);
            // 
            // button_F2RATE
            // 
            this.button_F2RATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F2RATE.ForeColor = System.Drawing.Color.Red;
            this.button_F2RATE.Location = new System.Drawing.Point(430, 126);
            this.button_F2RATE.Name = "button_F2RATE";
            this.button_F2RATE.Size = new System.Drawing.Size(221, 39);
            this.button_F2RATE.TabIndex = 18;
            this.button_F2RATE.Text = "button1";
            this.button_F2RATE.UseVisualStyleBackColor = true;
            this.button_F2RATE.Click += new System.EventHandler(this.button_F2RATE_Click);
            // 
            // button_F3TIME
            // 
            this.button_F3TIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F3TIME.ForeColor = System.Drawing.Color.Red;
            this.button_F3TIME.Location = new System.Drawing.Point(948, 171);
            this.button_F3TIME.Name = "button_F3TIME";
            this.button_F3TIME.Size = new System.Drawing.Size(221, 39);
            this.button_F3TIME.TabIndex = 17;
            this.button_F3TIME.Text = "button3";
            this.button_F3TIME.UseVisualStyleBackColor = true;
            this.button_F3TIME.Click += new System.EventHandler(this.button_F3TIME_Click);
            // 
            // button_F3TEMP
            // 
            this.button_F3TEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F3TEMP.ForeColor = System.Drawing.Color.Red;
            this.button_F3TEMP.Location = new System.Drawing.Point(689, 171);
            this.button_F3TEMP.Name = "button_F3TEMP";
            this.button_F3TEMP.Size = new System.Drawing.Size(221, 39);
            this.button_F3TEMP.TabIndex = 16;
            this.button_F3TEMP.Text = "button2";
            this.button_F3TEMP.UseVisualStyleBackColor = true;
            this.button_F3TEMP.Click += new System.EventHandler(this.button_F3TEMP_Click);
            // 
            // button_F3RATE
            // 
            this.button_F3RATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F3RATE.ForeColor = System.Drawing.Color.Red;
            this.button_F3RATE.Location = new System.Drawing.Point(430, 169);
            this.button_F3RATE.Name = "button_F3RATE";
            this.button_F3RATE.Size = new System.Drawing.Size(221, 39);
            this.button_F3RATE.TabIndex = 15;
            this.button_F3RATE.Text = "button1";
            this.button_F3RATE.UseVisualStyleBackColor = true;
            this.button_F3RATE.Click += new System.EventHandler(this.button_F3RATE_Click);
            // 
            // textBoxErr
            // 
            this.textBoxErr.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxErr.Location = new System.Drawing.Point(1270, 23);
            this.textBoxErr.Multiline = true;
            this.textBoxErr.Name = "textBoxErr";
            this.textBoxErr.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxErr.Size = new System.Drawing.Size(448, 419);
            this.textBoxErr.TabIndex = 27;
            // 
            // buttonSave
            // 
            this.buttonSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonSave.Location = new System.Drawing.Point(218, 23);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(155, 58);
            this.buttonSave.TabIndex = 28;
            this.buttonSave.Text = "FileSave";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // cbF1
            // 
            this.cbF1.AutoSize = true;
            this.cbF1.Location = new System.Drawing.Point(1192, 84);
            this.cbF1.Name = "cbF1";
            this.cbF1.Size = new System.Drawing.Size(28, 27);
            this.cbF1.TabIndex = 30;
            this.cbF1.UseVisualStyleBackColor = true;
            this.cbF1.CheckedChanged += new System.EventHandler(this.cbF1_CheckedChanged);
            // 
            // cbF2
            // 
            this.cbF2.AutoSize = true;
            this.cbF2.Location = new System.Drawing.Point(1192, 128);
            this.cbF2.Name = "cbF2";
            this.cbF2.Size = new System.Drawing.Size(28, 27);
            this.cbF2.TabIndex = 31;
            this.cbF2.UseVisualStyleBackColor = true;
            this.cbF2.CheckedChanged += new System.EventHandler(this.cbF2_CheckedChanged);
            // 
            // textBoxCopy
            // 
            this.textBoxCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxCopy.Location = new System.Drawing.Point(30, 655);
            this.textBoxCopy.Name = "textBoxCopy";
            this.textBoxCopy.Size = new System.Drawing.Size(343, 32);
            this.textBoxCopy.TabIndex = 34;
            // 
            // buttonCopy
            // 
            this.buttonCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonCopy.Location = new System.Drawing.Point(30, 584);
            this.buttonCopy.Name = "buttonCopy";
            this.buttonCopy.Size = new System.Drawing.Size(101, 47);
            this.buttonCopy.TabIndex = 35;
            this.buttonCopy.Text = "Copy";
            this.buttonCopy.UseVisualStyleBackColor = true;
            this.buttonCopy.Click += new System.EventHandler(this.buttonCopy_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(30, 718);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(101, 47);
            this.button1.TabIndex = 36;
            this.button1.Text = "PasteAbove";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.Location = new System.Drawing.Point(151, 718);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(101, 47);
            this.button2.TabIndex = 37;
            this.button2.Text = "PasteOver";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button3.Location = new System.Drawing.Point(272, 718);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(101, 47);
            this.button3.TabIndex = 38;
            this.button3.Text = "PasteBelow";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button4.Location = new System.Drawing.Point(151, 584);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(101, 47);
            this.button4.TabIndex = 39;
            this.button4.Text = "Delete";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // pb
            // 
            this.pb.BackColor = System.Drawing.Color.OldLace;
            this.pb.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pb.Location = new System.Drawing.Point(402, 470);
            this.pb.Name = "pb";
            this.pb.Size = new System.Drawing.Size(1316, 314);
            this.pb.TabIndex = 70;
            this.pb.TabStop = false;
            this.pb.Click += new System.EventHandler(this.pb_Click);
            this.pb.Paint += new System.Windows.Forms.PaintEventHandler(this.pb_Paint);
            // 
            // cbMode
            // 
            this.cbMode.AutoSize = true;
            this.cbMode.Location = new System.Drawing.Point(302, 604);
            this.cbMode.Name = "cbMode";
            this.cbMode.Size = new System.Drawing.Size(28, 27);
            this.cbMode.TabIndex = 71;
            this.cbMode.UseVisualStyleBackColor = true;
            this.cbMode.CheckedChanged += new System.EventHandler(this.cbMode_CheckedChanged);
            // 
            // cbF3
            // 
            this.cbF3.AutoSize = true;
            this.cbF3.Location = new System.Drawing.Point(1192, 171);
            this.cbF3.Name = "cbF3";
            this.cbF3.Size = new System.Drawing.Size(28, 27);
            this.cbF3.TabIndex = 72;
            this.cbF3.UseVisualStyleBackColor = true;
            this.cbF3.CheckedChanged += new System.EventHandler(this.cbF3_CheckedChanged);
            // 
            // cbF4
            // 
            this.cbF4.AutoSize = true;
            this.cbF4.Location = new System.Drawing.Point(1192, 214);
            this.cbF4.Name = "cbF4";
            this.cbF4.Size = new System.Drawing.Size(28, 27);
            this.cbF4.TabIndex = 76;
            this.cbF4.UseVisualStyleBackColor = true;
            this.cbF4.CheckedChanged += new System.EventHandler(this.cbF4_CheckedChanged);
            // 
            // button_F4TIME
            // 
            this.button_F4TIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F4TIME.ForeColor = System.Drawing.Color.Red;
            this.button_F4TIME.Location = new System.Drawing.Point(948, 214);
            this.button_F4TIME.Name = "button_F4TIME";
            this.button_F4TIME.Size = new System.Drawing.Size(221, 39);
            this.button_F4TIME.TabIndex = 75;
            this.button_F4TIME.Text = "button3";
            this.button_F4TIME.UseVisualStyleBackColor = true;
            this.button_F4TIME.Click += new System.EventHandler(this.button_F4TIME_Click);
            // 
            // button_F4TEMP
            // 
            this.button_F4TEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F4TEMP.ForeColor = System.Drawing.Color.Red;
            this.button_F4TEMP.Location = new System.Drawing.Point(689, 214);
            this.button_F4TEMP.Name = "button_F4TEMP";
            this.button_F4TEMP.Size = new System.Drawing.Size(221, 39);
            this.button_F4TEMP.TabIndex = 74;
            this.button_F4TEMP.Text = "button2";
            this.button_F4TEMP.UseVisualStyleBackColor = true;
            this.button_F4TEMP.Click += new System.EventHandler(this.button_F4TEMP_Click);
            // 
            // button_F4RATE
            // 
            this.button_F4RATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F4RATE.ForeColor = System.Drawing.Color.Red;
            this.button_F4RATE.Location = new System.Drawing.Point(430, 212);
            this.button_F4RATE.Name = "button_F4RATE";
            this.button_F4RATE.Size = new System.Drawing.Size(221, 39);
            this.button_F4RATE.TabIndex = 73;
            this.button_F4RATE.Text = "button1";
            this.button_F4RATE.UseVisualStyleBackColor = true;
            this.button_F4RATE.Click += new System.EventHandler(this.button_F4RATE_Click);
            // 
            // cbF5
            // 
            this.cbF5.AutoSize = true;
            this.cbF5.Location = new System.Drawing.Point(1192, 257);
            this.cbF5.Name = "cbF5";
            this.cbF5.Size = new System.Drawing.Size(28, 27);
            this.cbF5.TabIndex = 80;
            this.cbF5.UseVisualStyleBackColor = true;
            this.cbF5.CheckedChanged += new System.EventHandler(this.cbF5_CheckedChanged);
            // 
            // button_F5TIME
            // 
            this.button_F5TIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F5TIME.ForeColor = System.Drawing.Color.Red;
            this.button_F5TIME.Location = new System.Drawing.Point(948, 257);
            this.button_F5TIME.Name = "button_F5TIME";
            this.button_F5TIME.Size = new System.Drawing.Size(221, 39);
            this.button_F5TIME.TabIndex = 79;
            this.button_F5TIME.Text = "button3";
            this.button_F5TIME.UseVisualStyleBackColor = true;
            this.button_F5TIME.Click += new System.EventHandler(this.button_F5TIME_Click);
            // 
            // button_F5TEMP
            // 
            this.button_F5TEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F5TEMP.ForeColor = System.Drawing.Color.Red;
            this.button_F5TEMP.Location = new System.Drawing.Point(689, 257);
            this.button_F5TEMP.Name = "button_F5TEMP";
            this.button_F5TEMP.Size = new System.Drawing.Size(221, 39);
            this.button_F5TEMP.TabIndex = 78;
            this.button_F5TEMP.Text = "button2";
            this.button_F5TEMP.UseVisualStyleBackColor = true;
            this.button_F5TEMP.Click += new System.EventHandler(this.button_F5TEMP_Click);
            // 
            // button_F5RATE
            // 
            this.button_F5RATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F5RATE.ForeColor = System.Drawing.Color.Red;
            this.button_F5RATE.Location = new System.Drawing.Point(430, 255);
            this.button_F5RATE.Name = "button_F5RATE";
            this.button_F5RATE.Size = new System.Drawing.Size(221, 39);
            this.button_F5RATE.TabIndex = 77;
            this.button_F5RATE.Text = "button1";
            this.button_F5RATE.UseVisualStyleBackColor = true;
            this.button_F5RATE.Click += new System.EventHandler(this.button_F5RATE_Click_1);
            // 
            // button_F6TIME
            // 
            this.button_F6TIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F6TIME.ForeColor = System.Drawing.Color.Red;
            this.button_F6TIME.Location = new System.Drawing.Point(948, 300);
            this.button_F6TIME.Name = "button_F6TIME";
            this.button_F6TIME.Size = new System.Drawing.Size(221, 39);
            this.button_F6TIME.TabIndex = 83;
            this.button_F6TIME.Text = "button_F6TIME";
            this.button_F6TIME.UseVisualStyleBackColor = true;
            this.button_F6TIME.Click += new System.EventHandler(this.button_F6TIME_Click);
            // 
            // button_F6TEMP
            // 
            this.button_F6TEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F6TEMP.ForeColor = System.Drawing.Color.Red;
            this.button_F6TEMP.Location = new System.Drawing.Point(689, 302);
            this.button_F6TEMP.Name = "button_F6TEMP";
            this.button_F6TEMP.Size = new System.Drawing.Size(221, 39);
            this.button_F6TEMP.TabIndex = 82;
            this.button_F6TEMP.Text = "button2";
            this.button_F6TEMP.UseVisualStyleBackColor = true;
            this.button_F6TEMP.Click += new System.EventHandler(this.button_F6TEMP_Click);
            // 
            // button_F6RATE
            // 
            this.button_F6RATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_F6RATE.ForeColor = System.Drawing.Color.Red;
            this.button_F6RATE.Location = new System.Drawing.Point(430, 298);
            this.button_F6RATE.Name = "button_F6RATE";
            this.button_F6RATE.Size = new System.Drawing.Size(221, 39);
            this.button_F6RATE.TabIndex = 81;
            this.button_F6RATE.Text = "button";
            this.button_F6RATE.UseVisualStyleBackColor = true;
            this.button_F6RATE.Click += new System.EventHandler(this.button_F6RATE_Click_1);
            // 
            // cbC1
            // 
            this.cbC1.AutoSize = true;
            this.cbC1.Location = new System.Drawing.Point(1192, 360);
            this.cbC1.Name = "cbC1";
            this.cbC1.Size = new System.Drawing.Size(28, 27);
            this.cbC1.TabIndex = 87;
            this.cbC1.UseVisualStyleBackColor = true;
            this.cbC1.CheckedChanged += new System.EventHandler(this.cbC1_CheckedChanged_1);
            // 
            // button_C1TIME
            // 
            this.button_C1TIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_C1TIME.ForeColor = System.Drawing.Color.Red;
            this.button_C1TIME.Location = new System.Drawing.Point(948, 358);
            this.button_C1TIME.Name = "button_C1TIME";
            this.button_C1TIME.Size = new System.Drawing.Size(221, 39);
            this.button_C1TIME.TabIndex = 86;
            this.button_C1TIME.Text = "button3";
            this.button_C1TIME.UseVisualStyleBackColor = true;
            this.button_C1TIME.Click += new System.EventHandler(this.button_C1TIME_Click);
            // 
            // button_C1TEMP
            // 
            this.button_C1TEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_C1TEMP.ForeColor = System.Drawing.Color.Red;
            this.button_C1TEMP.Location = new System.Drawing.Point(689, 360);
            this.button_C1TEMP.Name = "button_C1TEMP";
            this.button_C1TEMP.Size = new System.Drawing.Size(221, 39);
            this.button_C1TEMP.TabIndex = 85;
            this.button_C1TEMP.Text = "button2";
            this.button_C1TEMP.UseVisualStyleBackColor = true;
            this.button_C1TEMP.Click += new System.EventHandler(this.button_C1TEMP_Click);
            // 
            // button_C1RATE
            // 
            this.button_C1RATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_C1RATE.ForeColor = System.Drawing.Color.Red;
            this.button_C1RATE.Location = new System.Drawing.Point(430, 358);
            this.button_C1RATE.Name = "button_C1RATE";
            this.button_C1RATE.Size = new System.Drawing.Size(221, 39);
            this.button_C1RATE.TabIndex = 84;
            this.button_C1RATE.Text = "button_C1RATE";
            this.button_C1RATE.UseVisualStyleBackColor = true;
            this.button_C1RATE.Click += new System.EventHandler(this.button_C1RATE_Click);
            // 
            // cbC2
            // 
            this.cbC2.AutoSize = true;
            this.cbC2.Location = new System.Drawing.Point(1192, 415);
            this.cbC2.Name = "cbC2";
            this.cbC2.Size = new System.Drawing.Size(28, 27);
            this.cbC2.TabIndex = 91;
            this.cbC2.UseVisualStyleBackColor = true;
            this.cbC2.CheckedChanged += new System.EventHandler(this.cbC2_CheckedChanged);
            // 
            // button_C2TIME
            // 
            this.button_C2TIME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_C2TIME.ForeColor = System.Drawing.Color.Red;
            this.button_C2TIME.Location = new System.Drawing.Point(948, 403);
            this.button_C2TIME.Name = "button_C2TIME";
            this.button_C2TIME.Size = new System.Drawing.Size(221, 39);
            this.button_C2TIME.TabIndex = 90;
            this.button_C2TIME.Text = "button_C2TIME";
            this.button_C2TIME.UseVisualStyleBackColor = true;
            this.button_C2TIME.Click += new System.EventHandler(this.button_C2TIME_Click);
            // 
            // button_C2TEMP
            // 
            this.button_C2TEMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_C2TEMP.ForeColor = System.Drawing.Color.Red;
            this.button_C2TEMP.Location = new System.Drawing.Point(689, 405);
            this.button_C2TEMP.Name = "button_C2TEMP";
            this.button_C2TEMP.Size = new System.Drawing.Size(221, 39);
            this.button_C2TEMP.TabIndex = 89;
            this.button_C2TEMP.Text = "button_C2TEMP";
            this.button_C2TEMP.UseVisualStyleBackColor = true;
            this.button_C2TEMP.Click += new System.EventHandler(this.button_C2TEMP_Click);
            // 
            // button_C2RATE
            // 
            this.button_C2RATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_C2RATE.ForeColor = System.Drawing.Color.Red;
            this.button_C2RATE.Location = new System.Drawing.Point(430, 404);
            this.button_C2RATE.Name = "button_C2RATE";
            this.button_C2RATE.Size = new System.Drawing.Size(221, 39);
            this.button_C2RATE.TabIndex = 88;
            this.button_C2RATE.Text = "button_C2RATE";
            this.button_C2RATE.UseVisualStyleBackColor = true;
            this.button_C2RATE.Click += new System.EventHandler(this.button_C2RATE_Click);
            // 
            // E3xF3ProgramEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(34F, 67F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1742, 808);
            this.Controls.Add(this.cbC2);
            this.Controls.Add(this.button_C2TIME);
            this.Controls.Add(this.button_C2TEMP);
            this.Controls.Add(this.button_C2RATE);
            this.Controls.Add(this.cbC1);
            this.Controls.Add(this.button_C1TIME);
            this.Controls.Add(this.button_C1TEMP);
            this.Controls.Add(this.button_C1RATE);
            this.Controls.Add(this.button_F6TIME);
            this.Controls.Add(this.button_F6TEMP);
            this.Controls.Add(this.button_F6RATE);
            this.Controls.Add(this.cbF5);
            this.Controls.Add(this.button_F5TIME);
            this.Controls.Add(this.button_F5TEMP);
            this.Controls.Add(this.button_F5RATE);
            this.Controls.Add(this.cbF4);
            this.Controls.Add(this.button_F4TIME);
            this.Controls.Add(this.button_F4TEMP);
            this.Controls.Add(this.button_F4RATE);
            this.Controls.Add(this.cbF3);
            this.Controls.Add(this.cbMode);
            this.Controls.Add(this.pb);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.buttonCopy);
            this.Controls.Add(this.textBoxCopy);
            this.Controls.Add(this.cbF2);
            this.Controls.Add(this.cbF1);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.textBoxErr);
            this.Controls.Add(this.button_F2TIME);
            this.Controls.Add(this.button_F2TEMP);
            this.Controls.Add(this.button_F2RATE);
            this.Controls.Add(this.button_F3TIME);
            this.Controls.Add(this.button_F3TEMP);
            this.Controls.Add(this.button_F3RATE);
            this.Controls.Add(this.button_F1TIME);
            this.Controls.Add(this.button_F1TEMP);
            this.Controls.Add(this.button_F1RATE);
            this.Controls.Add(this.button_name);
            this.Controls.Add(this.button_cur_prog);
            this.Controls.Add(this.listBoxSourcePrograms);
            this.Controls.Add(this.FileOpen);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(8);
            this.Name = "E3xF3ProgramEditorForm";
            this.Text = "E3000/PRESS PRO  PROGRAM EDITOR";
            this.Load += new System.EventHandler(this.E3xF3ProgramEditorForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button FileOpen;
        private System.Windows.Forms.ListBox listBoxSourcePrograms;
        private System.Windows.Forms.Button button_cur_prog;
        private System.Windows.Forms.Button button_name;
        private System.Windows.Forms.Button button_F1TIME;
        private System.Windows.Forms.Button button_F1TEMP;
        private System.Windows.Forms.Button button_F1RATE;
        private System.Windows.Forms.Button button_F2TIME;
        private System.Windows.Forms.Button button_F2TEMP;
        private System.Windows.Forms.Button button_F2RATE;
        private System.Windows.Forms.Button button_F3TIME;
        private System.Windows.Forms.Button button_F3TEMP;
        private System.Windows.Forms.Button button_F3RATE;
        private System.Windows.Forms.TextBox textBoxErr;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.CheckBox cbF1;
        private System.Windows.Forms.CheckBox cbF2;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.TextBox textBoxCopy;
        private System.Windows.Forms.Button buttonCopy;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.PictureBox pb;
        private System.Windows.Forms.CheckBox cbMode;
        private System.Windows.Forms.CheckBox cbF3;
        private System.Windows.Forms.CheckBox cbF4;
        private System.Windows.Forms.Button button_F4TIME;
        private System.Windows.Forms.Button button_F4TEMP;
        private System.Windows.Forms.Button button_F4RATE;
        private System.Windows.Forms.CheckBox cbF5;
        private System.Windows.Forms.Button button_F5TIME;
        private System.Windows.Forms.Button button_F5TEMP;
        private System.Windows.Forms.Button button_F5RATE;
        private System.Windows.Forms.Button button_F6TIME;
        private System.Windows.Forms.Button button_F6TEMP;
        private System.Windows.Forms.Button button_F6RATE;
        private System.Windows.Forms.CheckBox cbC1;
        private System.Windows.Forms.Button button_C1TIME;
        private System.Windows.Forms.Button button_C1TEMP;
        private System.Windows.Forms.Button button_C1RATE;
        private System.Windows.Forms.CheckBox cbC2;
        private System.Windows.Forms.Button button_C2TIME;
        private System.Windows.Forms.Button button_C2TEMP;
        private System.Windows.Forms.Button button_C2RATE;
    }
}