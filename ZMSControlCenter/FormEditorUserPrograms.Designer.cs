namespace E3000Communicator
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
            this.buttonCopy = new System.Windows.Forms.Button();
            this.buttonMove = new System.Windows.Forms.Button();
            this.buttonExchange = new System.Windows.Forms.Button();
            this.buttonEnAll = new System.Windows.Forms.Button();
            this.buttonDisAll = new System.Windows.Forms.Button();
            this.buttonSelEn = new System.Windows.Forms.Button();
            this.buttonSelDis = new System.Windows.Forms.Button();
            this.tbIdleTempTxt = new System.Windows.Forms.TextBox();
            this.tbIdleTempVal = new System.Windows.Forms.TextBox();
            this.tbStandbyTempVal = new System.Windows.Forms.TextBox();
            this.tbStandbyTempTxt = new System.Windows.Forms.TextBox();
            this.tbPredryTimeVal = new System.Windows.Forms.TextBox();
            this.tbPredryTimeTxt = new System.Windows.Forms.TextBox();
            this.tbDryTimeVal = new System.Windows.Forms.TextBox();
            this.tbDryTxt = new System.Windows.Forms.TextBox();
            this.tbFire1TimeVal = new System.Windows.Forms.TextBox();
            this.tbFire1TimeTxt = new System.Windows.Forms.TextBox();
            this.tbFire1TempVal = new System.Windows.Forms.TextBox();
            this.tbFire1TempTxt = new System.Windows.Forms.TextBox();
            this.tbFire1RateVal = new System.Windows.Forms.TextBox();
            this.tbFire1RateTxt = new System.Windows.Forms.TextBox();
            this.tbFire2TimeVal = new System.Windows.Forms.TextBox();
            this.tbFire2TimeTxt = new System.Windows.Forms.TextBox();
            this.tbFire2TempVal = new System.Windows.Forms.TextBox();
            this.tbFire2TempTxt = new System.Windows.Forms.TextBox();
            this.tbFire2RateVal = new System.Windows.Forms.TextBox();
            this.tbFire2RateTxt = new System.Windows.Forms.TextBox();
            this.tbCool1TimeVal = new System.Windows.Forms.TextBox();
            this.tbCool1TimeTxt = new System.Windows.Forms.TextBox();
            this.tbCool1TempVal = new System.Windows.Forms.TextBox();
            this.tbCool1TempTxt = new System.Windows.Forms.TextBox();
            this.tbCool2TimeVal = new System.Windows.Forms.TextBox();
            this.tbCool2TimeTxt = new System.Windows.Forms.TextBox();
            this.tbProgramNameVal = new System.Windows.Forms.TextBox();
            this.tbProgramNameTxt = new System.Windows.Forms.TextBox();
            this.tbVacStopTimeVal = new System.Windows.Forms.TextBox();
            this.tbVacStopTimeTxt = new System.Windows.Forms.TextBox();
            this.tbVacStopTempVal = new System.Windows.Forms.TextBox();
            this.tbVacStopTempTxt = new System.Windows.Forms.TextBox();
            this.tbVacRunTempVal = new System.Windows.Forms.TextBox();
            this.tbVRunTempTxt = new System.Windows.Forms.TextBox();
            this.tbPressTimeVal = new System.Windows.Forms.TextBox();
            this.tbPressTimeTxt = new System.Windows.Forms.TextBox();
            this.cbFire1 = new System.Windows.Forms.CheckBox();
            this.cbCool1 = new System.Windows.Forms.CheckBox();
            this.cbPress = new System.Windows.Forms.CheckBox();
            this.buttonVerify = new System.Windows.Forms.Button();
            this.buttonRestore = new System.Windows.Forms.Button();
            this.tbMain = new System.Windows.Forms.TextBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.pb = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pb)).BeginInit();
            this.SuspendLayout();
            // 
            // listBoxSourcePrograms
            // 
            this.listBoxSourcePrograms.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listBoxSourcePrograms.FormattingEnabled = true;
            this.listBoxSourcePrograms.HorizontalScrollbar = true;
            this.listBoxSourcePrograms.ItemHeight = 25;
            this.listBoxSourcePrograms.Location = new System.Drawing.Point(13, 12);
            this.listBoxSourcePrograms.Margin = new System.Windows.Forms.Padding(4);
            this.listBoxSourcePrograms.Name = "listBoxSourcePrograms";
            this.listBoxSourcePrograms.Size = new System.Drawing.Size(333, 479);
            this.listBoxSourcePrograms.TabIndex = 0;
            this.listBoxSourcePrograms.SelectedIndexChanged += new System.EventHandler(this.listBoxSourcePrograms_SelectedIndexChanged);
            // 
            // buttonCopy
            // 
            this.buttonCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonCopy.Location = new System.Drawing.Point(14, 513);
            this.buttonCopy.Margin = new System.Windows.Forms.Padding(4);
            this.buttonCopy.Name = "buttonCopy";
            this.buttonCopy.Size = new System.Drawing.Size(99, 40);
            this.buttonCopy.TabIndex = 1;
            this.buttonCopy.Text = "CopyTo";
            this.buttonCopy.UseVisualStyleBackColor = true;
            this.buttonCopy.Click += new System.EventHandler(this.buttonCopy_Click);
            // 
            // buttonMove
            // 
            this.buttonMove.Location = new System.Drawing.Point(130, 513);
            this.buttonMove.Margin = new System.Windows.Forms.Padding(4);
            this.buttonMove.Name = "buttonMove";
            this.buttonMove.Size = new System.Drawing.Size(99, 40);
            this.buttonMove.TabIndex = 2;
            this.buttonMove.Text = "MoveTo";
            this.buttonMove.UseVisualStyleBackColor = true;
            this.buttonMove.Click += new System.EventHandler(this.buttonMove_Click);
            // 
            // buttonExchange
            // 
            this.buttonExchange.Location = new System.Drawing.Point(246, 513);
            this.buttonExchange.Margin = new System.Windows.Forms.Padding(4);
            this.buttonExchange.Name = "buttonExchange";
            this.buttonExchange.Size = new System.Drawing.Size(99, 40);
            this.buttonExchange.TabIndex = 3;
            this.buttonExchange.Text = "Exchange";
            this.buttonExchange.UseVisualStyleBackColor = true;
            this.buttonExchange.Click += new System.EventHandler(this.buttonExchange_Click);
            // 
            // buttonEnAll
            // 
            this.buttonEnAll.Location = new System.Drawing.Point(13, 573);
            this.buttonEnAll.Margin = new System.Windows.Forms.Padding(4);
            this.buttonEnAll.Name = "buttonEnAll";
            this.buttonEnAll.Size = new System.Drawing.Size(136, 40);
            this.buttonEnAll.TabIndex = 4;
            this.buttonEnAll.Text = "EnableAll";
            this.buttonEnAll.UseVisualStyleBackColor = true;
            this.buttonEnAll.Click += new System.EventHandler(this.buttonEnAll_Click);
            // 
            // buttonDisAll
            // 
            this.buttonDisAll.Location = new System.Drawing.Point(209, 573);
            this.buttonDisAll.Margin = new System.Windows.Forms.Padding(4);
            this.buttonDisAll.Name = "buttonDisAll";
            this.buttonDisAll.Size = new System.Drawing.Size(136, 40);
            this.buttonDisAll.TabIndex = 5;
            this.buttonDisAll.Text = "DisableAll";
            this.buttonDisAll.UseVisualStyleBackColor = true;
            this.buttonDisAll.Click += new System.EventHandler(this.buttonDisAll_Click);
            // 
            // buttonSelEn
            // 
            this.buttonSelEn.Location = new System.Drawing.Point(13, 630);
            this.buttonSelEn.Margin = new System.Windows.Forms.Padding(4);
            this.buttonSelEn.Name = "buttonSelEn";
            this.buttonSelEn.Size = new System.Drawing.Size(136, 40);
            this.buttonSelEn.TabIndex = 6;
            this.buttonSelEn.Text = "SelectEnable";
            this.buttonSelEn.UseVisualStyleBackColor = true;
            this.buttonSelEn.Click += new System.EventHandler(this.buttonSelEn_Click);
            // 
            // buttonSelDis
            // 
            this.buttonSelDis.Location = new System.Drawing.Point(209, 630);
            this.buttonSelDis.Margin = new System.Windows.Forms.Padding(4);
            this.buttonSelDis.Name = "buttonSelDis";
            this.buttonSelDis.Size = new System.Drawing.Size(136, 40);
            this.buttonSelDis.TabIndex = 7;
            this.buttonSelDis.Text = "SelectDisable";
            this.buttonSelDis.UseVisualStyleBackColor = true;
            this.buttonSelDis.Click += new System.EventHandler(this.buttonSelDis_Click);
            // 
            // tbIdleTempTxt
            // 
            this.tbIdleTempTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbIdleTempTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbIdleTempTxt.Location = new System.Drawing.Point(1053, 12);
            this.tbIdleTempTxt.Name = "tbIdleTempTxt";
            this.tbIdleTempTxt.ReadOnly = true;
            this.tbIdleTempTxt.Size = new System.Drawing.Size(224, 38);
            this.tbIdleTempTxt.TabIndex = 8;
            this.tbIdleTempTxt.Text = "Idle Temp 0300-0700 C";
            // 
            // tbIdleTempVal
            // 
            this.tbIdleTempVal.BackColor = System.Drawing.Color.White;
            this.tbIdleTempVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbIdleTempVal.Location = new System.Drawing.Point(1276, 12);
            this.tbIdleTempVal.Name = "tbIdleTempVal";
            this.tbIdleTempVal.Size = new System.Drawing.Size(56, 38);
            this.tbIdleTempVal.TabIndex = 9;
            this.tbIdleTempVal.TextChanged += new System.EventHandler(this.tbIdleTempVal_TextChanged);
            // 
            // tbStandbyTempVal
            // 
            this.tbStandbyTempVal.BackColor = System.Drawing.Color.White;
            this.tbStandbyTempVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbStandbyTempVal.Location = new System.Drawing.Point(1608, 12);
            this.tbStandbyTempVal.Name = "tbStandbyTempVal";
            this.tbStandbyTempVal.Size = new System.Drawing.Size(56, 38);
            this.tbStandbyTempVal.TabIndex = 11;
            this.tbStandbyTempVal.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // tbStandbyTempTxt
            // 
            this.tbStandbyTempTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbStandbyTempTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbStandbyTempTxt.Location = new System.Drawing.Point(1386, 12);
            this.tbStandbyTempTxt.Name = "tbStandbyTempTxt";
            this.tbStandbyTempTxt.ReadOnly = true;
            this.tbStandbyTempTxt.Size = new System.Drawing.Size(224, 38);
            this.tbStandbyTempTxt.TabIndex = 10;
            this.tbStandbyTempTxt.Text = "Entry Temp 0300-0700 C";
            // 
            // tbPredryTimeVal
            // 
            this.tbPredryTimeVal.BackColor = System.Drawing.Color.White;
            this.tbPredryTimeVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbPredryTimeVal.Location = new System.Drawing.Point(607, 59);
            this.tbPredryTimeVal.Name = "tbPredryTimeVal";
            this.tbPredryTimeVal.Size = new System.Drawing.Size(56, 38);
            this.tbPredryTimeVal.TabIndex = 13;
            this.tbPredryTimeVal.TextChanged += new System.EventHandler(this.tbPredryTimeVal_TextChanged);
            // 
            // tbPredryTimeTxt
            // 
            this.tbPredryTimeTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbPredryTimeTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbPredryTimeTxt.Location = new System.Drawing.Point(383, 59);
            this.tbPredryTimeTxt.Name = "tbPredryTimeTxt";
            this.tbPredryTimeTxt.ReadOnly = true;
            this.tbPredryTimeTxt.Size = new System.Drawing.Size(224, 38);
            this.tbPredryTimeTxt.TabIndex = 12;
            this.tbPredryTimeTxt.Text = "Predry Time 00:00-59:59 ";
            // 
            // tbDryTimeVal
            // 
            this.tbDryTimeVal.BackColor = System.Drawing.Color.White;
            this.tbDryTimeVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbDryTimeVal.Location = new System.Drawing.Point(948, 58);
            this.tbDryTimeVal.Name = "tbDryTimeVal";
            this.tbDryTimeVal.Size = new System.Drawing.Size(56, 38);
            this.tbDryTimeVal.TabIndex = 15;
            this.tbDryTimeVal.TextChanged += new System.EventHandler(this.tbDryTimeVal_TextChanged);
            // 
            // tbDryTxt
            // 
            this.tbDryTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbDryTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbDryTxt.Location = new System.Drawing.Point(720, 59);
            this.tbDryTxt.Name = "tbDryTxt";
            this.tbDryTxt.ReadOnly = true;
            this.tbDryTxt.Size = new System.Drawing.Size(224, 38);
            this.tbDryTxt.TabIndex = 14;
            this.tbDryTxt.Text = "Close Time 00:00-59:59";
            // 
            // tbFire1TimeVal
            // 
            this.tbFire1TimeVal.BackColor = System.Drawing.Color.White;
            this.tbFire1TimeVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbFire1TimeVal.Location = new System.Drawing.Point(1276, 108);
            this.tbFire1TimeVal.Name = "tbFire1TimeVal";
            this.tbFire1TimeVal.Size = new System.Drawing.Size(56, 38);
            this.tbFire1TimeVal.TabIndex = 27;
            this.tbFire1TimeVal.TextChanged += new System.EventHandler(this.tbFire1TimeVal_TextChanged);
            // 
            // tbFire1TimeTxt
            // 
            this.tbFire1TimeTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbFire1TimeTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbFire1TimeTxt.Location = new System.Drawing.Point(1053, 106);
            this.tbFire1TimeTxt.Name = "tbFire1TimeTxt";
            this.tbFire1TimeTxt.ReadOnly = true;
            this.tbFire1TimeTxt.Size = new System.Drawing.Size(224, 38);
            this.tbFire1TimeTxt.TabIndex = 26;
            this.tbFire1TimeTxt.Text = "Fire1 Time 00:00-59:59 ";
            // 
            // tbFire1TempVal
            // 
            this.tbFire1TempVal.BackColor = System.Drawing.Color.White;
            this.tbFire1TempVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbFire1TempVal.Location = new System.Drawing.Point(948, 105);
            this.tbFire1TempVal.Name = "tbFire1TempVal";
            this.tbFire1TempVal.Size = new System.Drawing.Size(56, 38);
            this.tbFire1TempVal.TabIndex = 25;
            this.tbFire1TempVal.TextChanged += new System.EventHandler(this.tbFire1TempVal_TextChanged);
            // 
            // tbFire1TempTxt
            // 
            this.tbFire1TempTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbFire1TempTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbFire1TempTxt.Location = new System.Drawing.Point(720, 106);
            this.tbFire1TempTxt.Name = "tbFire1TempTxt";
            this.tbFire1TempTxt.ReadOnly = true;
            this.tbFire1TempTxt.Size = new System.Drawing.Size(224, 38);
            this.tbFire1TempTxt.TabIndex = 24;
            this.tbFire1TempTxt.Text = "Fire1 Temp 0300-0700 C";
            // 
            // tbFire1RateVal
            // 
            this.tbFire1RateVal.BackColor = System.Drawing.Color.White;
            this.tbFire1RateVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbFire1RateVal.Location = new System.Drawing.Point(607, 106);
            this.tbFire1RateVal.Name = "tbFire1RateVal";
            this.tbFire1RateVal.Size = new System.Drawing.Size(56, 38);
            this.tbFire1RateVal.TabIndex = 23;
            this.tbFire1RateVal.TextChanged += new System.EventHandler(this.tbFire1RateVal_TextChanged);
            // 
            // tbFire1RateTxt
            // 
            this.tbFire1RateTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbFire1RateTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbFire1RateTxt.Location = new System.Drawing.Point(387, 106);
            this.tbFire1RateTxt.Name = "tbFire1RateTxt";
            this.tbFire1RateTxt.ReadOnly = true;
            this.tbFire1RateTxt.Size = new System.Drawing.Size(224, 38);
            this.tbFire1RateTxt.TabIndex = 22;
            this.tbFire1RateTxt.Text = "Fire1 Rate 30-200 C/min";
            // 
            // tbFire2TimeVal
            // 
            this.tbFire2TimeVal.BackColor = System.Drawing.Color.White;
            this.tbFire2TimeVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbFire2TimeVal.Location = new System.Drawing.Point(1276, 152);
            this.tbFire2TimeVal.Name = "tbFire2TimeVal";
            this.tbFire2TimeVal.Size = new System.Drawing.Size(56, 38);
            this.tbFire2TimeVal.TabIndex = 33;
            this.tbFire2TimeVal.TextChanged += new System.EventHandler(this.tbFire2TimeVal_TextChanged);
            // 
            // tbFire2TimeTxt
            // 
            this.tbFire2TimeTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbFire2TimeTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbFire2TimeTxt.Location = new System.Drawing.Point(1053, 153);
            this.tbFire2TimeTxt.Name = "tbFire2TimeTxt";
            this.tbFire2TimeTxt.ReadOnly = true;
            this.tbFire2TimeTxt.Size = new System.Drawing.Size(224, 38);
            this.tbFire2TimeTxt.TabIndex = 32;
            this.tbFire2TimeTxt.Text = "Fire2 Time 00:00-59:59 ";
            // 
            // tbFire2TempVal
            // 
            this.tbFire2TempVal.BackColor = System.Drawing.Color.White;
            this.tbFire2TempVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbFire2TempVal.Location = new System.Drawing.Point(948, 152);
            this.tbFire2TempVal.Name = "tbFire2TempVal";
            this.tbFire2TempVal.Size = new System.Drawing.Size(56, 38);
            this.tbFire2TempVal.TabIndex = 31;
            this.tbFire2TempVal.TextChanged += new System.EventHandler(this.tbFire2TempVal_TextChanged);
            // 
            // tbFire2TempTxt
            // 
            this.tbFire2TempTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbFire2TempTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbFire2TempTxt.Location = new System.Drawing.Point(720, 153);
            this.tbFire2TempTxt.Name = "tbFire2TempTxt";
            this.tbFire2TempTxt.ReadOnly = true;
            this.tbFire2TempTxt.Size = new System.Drawing.Size(224, 38);
            this.tbFire2TempTxt.TabIndex = 30;
            this.tbFire2TempTxt.Text = "Fire2 Temp 0300-0700 C";
            // 
            // tbFire2RateVal
            // 
            this.tbFire2RateVal.BackColor = System.Drawing.Color.White;
            this.tbFire2RateVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbFire2RateVal.Location = new System.Drawing.Point(607, 153);
            this.tbFire2RateVal.Name = "tbFire2RateVal";
            this.tbFire2RateVal.Size = new System.Drawing.Size(56, 38);
            this.tbFire2RateVal.TabIndex = 29;
            this.tbFire2RateVal.TextChanged += new System.EventHandler(this.tbFire2RateVal_TextChanged);
            // 
            // tbFire2RateTxt
            // 
            this.tbFire2RateTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbFire2RateTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbFire2RateTxt.Location = new System.Drawing.Point(387, 153);
            this.tbFire2RateTxt.Name = "tbFire2RateTxt";
            this.tbFire2RateTxt.ReadOnly = true;
            this.tbFire2RateTxt.Size = new System.Drawing.Size(224, 38);
            this.tbFire2RateTxt.TabIndex = 28;
            this.tbFire2RateTxt.Text = "Fire2 Rate 30-200 C/min";
            // 
            // tbCool1TimeVal
            // 
            this.tbCool1TimeVal.BackColor = System.Drawing.Color.White;
            this.tbCool1TimeVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbCool1TimeVal.Location = new System.Drawing.Point(948, 199);
            this.tbCool1TimeVal.Name = "tbCool1TimeVal";
            this.tbCool1TimeVal.Size = new System.Drawing.Size(56, 38);
            this.tbCool1TimeVal.TabIndex = 37;
            this.tbCool1TimeVal.TextChanged += new System.EventHandler(this.tbCool1TimeVal_TextChanged);
            // 
            // tbCool1TimeTxt
            // 
            this.tbCool1TimeTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbCool1TimeTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbCool1TimeTxt.Location = new System.Drawing.Point(720, 200);
            this.tbCool1TimeTxt.Name = "tbCool1TimeTxt";
            this.tbCool1TimeTxt.ReadOnly = true;
            this.tbCool1TimeTxt.Size = new System.Drawing.Size(224, 38);
            this.tbCool1TimeTxt.TabIndex = 36;
            this.tbCool1TimeTxt.Text = "Cool1 Time 00:00-59:59 ";
            // 
            // tbCool1TempVal
            // 
            this.tbCool1TempVal.BackColor = System.Drawing.Color.White;
            this.tbCool1TempVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbCool1TempVal.Location = new System.Drawing.Point(607, 200);
            this.tbCool1TempVal.Name = "tbCool1TempVal";
            this.tbCool1TempVal.Size = new System.Drawing.Size(58, 38);
            this.tbCool1TempVal.TabIndex = 35;
            this.tbCool1TempVal.TextChanged += new System.EventHandler(this.tbCool1TempVal_TextChanged);
            // 
            // tbCool1TempTxt
            // 
            this.tbCool1TempTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbCool1TempTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbCool1TempTxt.Location = new System.Drawing.Point(387, 200);
            this.tbCool1TempTxt.Name = "tbCool1TempTxt";
            this.tbCool1TempTxt.ReadOnly = true;
            this.tbCool1TempTxt.Size = new System.Drawing.Size(224, 38);
            this.tbCool1TempTxt.TabIndex = 34;
            this.tbCool1TempTxt.Text = "Cool1 Temp 0300-0700 C";
            // 
            // tbCool2TimeVal
            // 
            this.tbCool2TimeVal.BackColor = System.Drawing.Color.White;
            this.tbCool2TimeVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbCool2TimeVal.Location = new System.Drawing.Point(1608, 152);
            this.tbCool2TimeVal.Name = "tbCool2TimeVal";
            this.tbCool2TimeVal.Size = new System.Drawing.Size(56, 38);
            this.tbCool2TimeVal.TabIndex = 39;
            this.tbCool2TimeVal.TextChanged += new System.EventHandler(this.tbCool2TimeVal_TextChanged);
            // 
            // tbCool2TimeTxt
            // 
            this.tbCool2TimeTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbCool2TimeTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbCool2TimeTxt.Location = new System.Drawing.Point(1386, 152);
            this.tbCool2TimeTxt.Name = "tbCool2TimeTxt";
            this.tbCool2TimeTxt.ReadOnly = true;
            this.tbCool2TimeTxt.Size = new System.Drawing.Size(224, 38);
            this.tbCool2TimeTxt.TabIndex = 38;
            this.tbCool2TimeTxt.Text = "Open Time 00:00-59:59 ";
            // 
            // tbProgramNameVal
            // 
            this.tbProgramNameVal.BackColor = System.Drawing.Color.White;
            this.tbProgramNameVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbProgramNameVal.Location = new System.Drawing.Point(550, 12);
            this.tbProgramNameVal.Name = "tbProgramNameVal";
            this.tbProgramNameVal.Size = new System.Drawing.Size(402, 38);
            this.tbProgramNameVal.TabIndex = 41;
            this.tbProgramNameVal.TextChanged += new System.EventHandler(this.tbProgramNameVal_TextChanged);
            // 
            // tbProgramNameTxt
            // 
            this.tbProgramNameTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.tbProgramNameTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbProgramNameTxt.Location = new System.Drawing.Point(387, 12);
            this.tbProgramNameTxt.Name = "tbProgramNameTxt";
            this.tbProgramNameTxt.ReadOnly = true;
            this.tbProgramNameTxt.Size = new System.Drawing.Size(157, 38);
            this.tbProgramNameTxt.TabIndex = 40;
            this.tbProgramNameTxt.Text = "Program Name ";
            // 
            // tbVacStopTimeVal
            // 
            this.tbVacStopTimeVal.BackColor = System.Drawing.Color.White;
            this.tbVacStopTimeVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbVacStopTimeVal.Location = new System.Drawing.Point(1274, 232);
            this.tbVacStopTimeVal.Name = "tbVacStopTimeVal";
            this.tbVacStopTimeVal.Size = new System.Drawing.Size(56, 38);
            this.tbVacStopTimeVal.TabIndex = 49;
            this.tbVacStopTimeVal.TextChanged += new System.EventHandler(this.tbVacStopTimeVal_TextChanged);
            // 
            // tbVacStopTimeTxt
            // 
            this.tbVacStopTimeTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbVacStopTimeTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbVacStopTimeTxt.Location = new System.Drawing.Point(1053, 235);
            this.tbVacStopTimeTxt.Name = "tbVacStopTimeTxt";
            this.tbVacStopTimeTxt.ReadOnly = true;
            this.tbVacStopTimeTxt.Size = new System.Drawing.Size(224, 35);
            this.tbVacStopTimeTxt.TabIndex = 48;
            this.tbVacStopTimeTxt.Text = "Vac Stop Time 00:00-59:59";
            // 
            // tbVacStopTempVal
            // 
            this.tbVacStopTempVal.BackColor = System.Drawing.Color.White;
            this.tbVacStopTempVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbVacStopTempVal.Location = new System.Drawing.Point(948, 246);
            this.tbVacStopTempVal.Name = "tbVacStopTempVal";
            this.tbVacStopTempVal.Size = new System.Drawing.Size(56, 38);
            this.tbVacStopTempVal.TabIndex = 47;
            this.tbVacStopTempVal.TextChanged += new System.EventHandler(this.tbVacStopTempVal_TextChanged);
            // 
            // tbVacStopTempTxt
            // 
            this.tbVacStopTempTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbVacStopTempTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbVacStopTempTxt.Location = new System.Drawing.Point(720, 247);
            this.tbVacStopTempTxt.Name = "tbVacStopTempTxt";
            this.tbVacStopTempTxt.ReadOnly = true;
            this.tbVacStopTempTxt.Size = new System.Drawing.Size(224, 38);
            this.tbVacStopTempTxt.TabIndex = 46;
            this.tbVacStopTempTxt.Text = "Vac Stop Temp 0-1250 C";
            // 
            // tbVacRunTempVal
            // 
            this.tbVacRunTempVal.BackColor = System.Drawing.Color.White;
            this.tbVacRunTempVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbVacRunTempVal.Location = new System.Drawing.Point(607, 247);
            this.tbVacRunTempVal.Name = "tbVacRunTempVal";
            this.tbVacRunTempVal.Size = new System.Drawing.Size(56, 38);
            this.tbVacRunTempVal.TabIndex = 43;
            this.tbVacRunTempVal.TextChanged += new System.EventHandler(this.tbVacRunTempVal_TextChanged);
            // 
            // tbVRunTempTxt
            // 
            this.tbVRunTempTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbVRunTempTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbVRunTempTxt.Location = new System.Drawing.Point(383, 247);
            this.tbVRunTempTxt.Name = "tbVRunTempTxt";
            this.tbVRunTempTxt.ReadOnly = true;
            this.tbVRunTempTxt.Size = new System.Drawing.Size(224, 38);
            this.tbVRunTempTxt.TabIndex = 42;
            this.tbVRunTempTxt.Text = "Vac Run Temp 0-1250 C";
            // 
            // tbPressTimeVal
            // 
            this.tbPressTimeVal.BackColor = System.Drawing.Color.White;
            this.tbPressTimeVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbPressTimeVal.Location = new System.Drawing.Point(1608, 108);
            this.tbPressTimeVal.Name = "tbPressTimeVal";
            this.tbPressTimeVal.Size = new System.Drawing.Size(56, 38);
            this.tbPressTimeVal.TabIndex = 55;
            this.tbPressTimeVal.TextChanged += new System.EventHandler(this.tbPressTimeVal_TextChanged);
            // 
            // tbPressTimeTxt
            // 
            this.tbPressTimeTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tbPressTimeTxt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbPressTimeTxt.Location = new System.Drawing.Point(1386, 105);
            this.tbPressTimeTxt.Name = "tbPressTimeTxt";
            this.tbPressTimeTxt.ReadOnly = true;
            this.tbPressTimeTxt.Size = new System.Drawing.Size(224, 38);
            this.tbPressTimeTxt.TabIndex = 54;
            this.tbPressTimeTxt.Text = "Press Time 00:00-59:59 ";
            // 
            // cbFire1
            // 
            this.cbFire1.AutoSize = true;
            this.cbFire1.Location = new System.Drawing.Point(1136, 58);
            this.cbFire1.Name = "cbFire1";
            this.cbFire1.Size = new System.Drawing.Size(106, 36);
            this.cbFire1.TabIndex = 57;
            this.cbFire1.Text = "Skip";
            this.cbFire1.UseVisualStyleBackColor = true;
            this.cbFire1.CheckedChanged += new System.EventHandler(this.cbFire1_CheckedChanged);
            // 
            // cbCool1
            // 
            this.cbCool1.AutoSize = true;
            this.cbCool1.Location = new System.Drawing.Point(1020, 202);
            this.cbCool1.Name = "cbCool1";
            this.cbCool1.Size = new System.Drawing.Size(106, 36);
            this.cbCool1.TabIndex = 58;
            this.cbCool1.Text = "Skip";
            this.cbCool1.UseVisualStyleBackColor = true;
            this.cbCool1.CheckedChanged += new System.EventHandler(this.cbCool1_CheckedChanged);
            // 
            // cbPress
            // 
            this.cbPress.AutoSize = true;
            this.cbPress.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cbPress.Location = new System.Drawing.Point(1469, 61);
            this.cbPress.Name = "cbPress";
            this.cbPress.Size = new System.Drawing.Size(106, 36);
            this.cbPress.TabIndex = 59;
            this.cbPress.Text = "Skip";
            this.cbPress.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.cbPress.UseVisualStyleBackColor = true;
            this.cbPress.CheckedChanged += new System.EventHandler(this.cbPress_CheckedChanged);
            // 
            // buttonVerify
            // 
            this.buttonVerify.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.buttonVerify.Location = new System.Drawing.Point(1509, 235);
            this.buttonVerify.Margin = new System.Windows.Forms.Padding(4);
            this.buttonVerify.Name = "buttonVerify";
            this.buttonVerify.Size = new System.Drawing.Size(101, 40);
            this.buttonVerify.TabIndex = 63;
            this.buttonVerify.Text = "Verify";
            this.buttonVerify.UseVisualStyleBackColor = false;
            this.buttonVerify.Visible = false;
            this.buttonVerify.Click += new System.EventHandler(this.buttonVerify_Click);
            // 
            // buttonRestore
            // 
            this.buttonRestore.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.buttonRestore.Location = new System.Drawing.Point(1386, 232);
            this.buttonRestore.Margin = new System.Windows.Forms.Padding(4);
            this.buttonRestore.Name = "buttonRestore";
            this.buttonRestore.Size = new System.Drawing.Size(101, 40);
            this.buttonRestore.TabIndex = 64;
            this.buttonRestore.Text = "Restore";
            this.buttonRestore.UseVisualStyleBackColor = false;
            this.buttonRestore.Visible = false;
            this.buttonRestore.Click += new System.EventHandler(this.buttonRestore_Click);
            // 
            // tbMain
            // 
            this.tbMain.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.tbMain.Location = new System.Drawing.Point(383, 550);
            this.tbMain.Multiline = true;
            this.tbMain.Name = "tbMain";
            this.tbMain.ReadOnly = true;
            this.tbMain.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tbMain.Size = new System.Drawing.Size(1164, 137);
            this.tbMain.TabIndex = 65;
            // 
            // buttonSave
            // 
            this.buttonSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.buttonSave.Location = new System.Drawing.Point(1573, 548);
            this.buttonSave.Margin = new System.Windows.Forms.Padding(4);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(101, 40);
            this.buttonSave.TabIndex = 66;
            this.buttonSave.Text = "Save+Exit";
            this.buttonSave.UseVisualStyleBackColor = false;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.buttonExit.Location = new System.Drawing.Point(1573, 598);
            this.buttonExit.Margin = new System.Windows.Forms.Padding(4);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(101, 40);
            this.buttonExit.TabIndex = 67;
            this.buttonExit.Text = "Only Exit";
            this.buttonExit.UseVisualStyleBackColor = false;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.BackColor = System.Drawing.Color.Silver;
            this.buttonCancel.Location = new System.Drawing.Point(1573, 646);
            this.buttonCancel.Margin = new System.Windows.Forms.Padding(4);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(101, 40);
            this.buttonCancel.TabIndex = 68;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = false;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // pb
            // 
            this.pb.BackColor = System.Drawing.Color.OldLace;
            this.pb.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pb.Location = new System.Drawing.Point(383, 312);
            this.pb.Name = "pb";
            this.pb.Size = new System.Drawing.Size(1291, 214);
            this.pb.TabIndex = 69;
            this.pb.TabStop = false;
            this.pb.Paint += new System.Windows.Forms.PaintEventHandler(this.pb_Paint);
            // 
            // FormEditorUserPrograms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(17F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1724, 709);
            this.Controls.Add(this.tbProgramNameVal);
            this.Controls.Add(this.tbProgramNameTxt);
            this.Controls.Add(this.pb);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.tbMain);
            this.Controls.Add(this.buttonRestore);
            this.Controls.Add(this.buttonVerify);
            this.Controls.Add(this.cbPress);
            this.Controls.Add(this.cbCool1);
            this.Controls.Add(this.cbFire1);
            this.Controls.Add(this.tbPressTimeVal);
            this.Controls.Add(this.tbPressTimeTxt);
            this.Controls.Add(this.tbVacStopTimeVal);
            this.Controls.Add(this.tbVacStopTimeTxt);
            this.Controls.Add(this.tbVacStopTempVal);
            this.Controls.Add(this.tbVacStopTempTxt);
            this.Controls.Add(this.tbVacRunTempVal);
            this.Controls.Add(this.tbVRunTempTxt);
            this.Controls.Add(this.tbCool2TimeVal);
            this.Controls.Add(this.tbCool2TimeTxt);
            this.Controls.Add(this.tbCool1TimeVal);
            this.Controls.Add(this.tbCool1TimeTxt);
            this.Controls.Add(this.tbCool1TempVal);
            this.Controls.Add(this.tbCool1TempTxt);
            this.Controls.Add(this.tbFire2TimeVal);
            this.Controls.Add(this.tbFire2TimeTxt);
            this.Controls.Add(this.tbFire2TempVal);
            this.Controls.Add(this.tbFire2TempTxt);
            this.Controls.Add(this.tbFire2RateVal);
            this.Controls.Add(this.tbFire2RateTxt);
            this.Controls.Add(this.tbFire1TimeVal);
            this.Controls.Add(this.tbFire1TimeTxt);
            this.Controls.Add(this.tbFire1TempVal);
            this.Controls.Add(this.tbFire1TempTxt);
            this.Controls.Add(this.tbFire1RateVal);
            this.Controls.Add(this.tbFire1RateTxt);
            this.Controls.Add(this.tbDryTimeVal);
            this.Controls.Add(this.tbDryTxt);
            this.Controls.Add(this.tbPredryTimeVal);
            this.Controls.Add(this.tbPredryTimeTxt);
            this.Controls.Add(this.tbStandbyTempVal);
            this.Controls.Add(this.tbStandbyTempTxt);
            this.Controls.Add(this.tbIdleTempVal);
            this.Controls.Add(this.tbIdleTempTxt);
            this.Controls.Add(this.buttonSelDis);
            this.Controls.Add(this.buttonSelEn);
            this.Controls.Add(this.buttonDisAll);
            this.Controls.Add(this.buttonEnAll);
            this.Controls.Add(this.buttonExchange);
            this.Controls.Add(this.buttonMove);
            this.Controls.Add(this.buttonCopy);
            this.Controls.Add(this.listBoxSourcePrograms);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormEditorUserPrograms";
            this.Text = "FormEditorUserPrograms";
            this.Load += new System.EventHandler(this.FormEditorUserPrograms_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxSourcePrograms;
        private System.Windows.Forms.Button buttonCopy;
        private System.Windows.Forms.Button buttonMove;
        private System.Windows.Forms.Button buttonExchange;
        private System.Windows.Forms.Button buttonEnAll;
        private System.Windows.Forms.Button buttonDisAll;
        private System.Windows.Forms.Button buttonSelEn;
        private System.Windows.Forms.Button buttonSelDis;
        private System.Windows.Forms.TextBox tbIdleTempTxt;
        private System.Windows.Forms.TextBox tbIdleTempVal;
        private System.Windows.Forms.TextBox tbStandbyTempVal;
        private System.Windows.Forms.TextBox tbStandbyTempTxt;
        private System.Windows.Forms.TextBox tbPredryTimeVal;
        private System.Windows.Forms.TextBox tbPredryTimeTxt;
        private System.Windows.Forms.TextBox tbDryTimeVal;
        private System.Windows.Forms.TextBox tbDryTxt;
        private System.Windows.Forms.TextBox tbFire1TimeVal;
        private System.Windows.Forms.TextBox tbFire1TimeTxt;
        private System.Windows.Forms.TextBox tbFire1TempVal;
        private System.Windows.Forms.TextBox tbFire1TempTxt;
        private System.Windows.Forms.TextBox tbFire1RateVal;
        private System.Windows.Forms.TextBox tbFire1RateTxt;
        private System.Windows.Forms.TextBox tbFire2TimeVal;
        private System.Windows.Forms.TextBox tbFire2TimeTxt;
        private System.Windows.Forms.TextBox tbFire2TempVal;
        private System.Windows.Forms.TextBox tbFire2TempTxt;
        private System.Windows.Forms.TextBox tbFire2RateVal;
        private System.Windows.Forms.TextBox tbFire2RateTxt;
        private System.Windows.Forms.TextBox tbCool1TimeVal;
        private System.Windows.Forms.TextBox tbCool1TimeTxt;
        private System.Windows.Forms.TextBox tbCool1TempVal;
        private System.Windows.Forms.TextBox tbCool1TempTxt;
        private System.Windows.Forms.TextBox tbCool2TimeVal;
        private System.Windows.Forms.TextBox tbCool2TimeTxt;
        private System.Windows.Forms.TextBox tbProgramNameVal;
        private System.Windows.Forms.TextBox tbProgramNameTxt;
        private System.Windows.Forms.TextBox tbVacStopTimeVal;
        private System.Windows.Forms.TextBox tbVacStopTimeTxt;
        private System.Windows.Forms.TextBox tbVacStopTempVal;
        private System.Windows.Forms.TextBox tbVacStopTempTxt;
        private System.Windows.Forms.TextBox tbVacRunTempVal;
        private System.Windows.Forms.TextBox tbVRunTempTxt;
        private System.Windows.Forms.TextBox tbPressTimeVal;
        private System.Windows.Forms.TextBox tbPressTimeTxt;
        private System.Windows.Forms.CheckBox cbFire1;
        private System.Windows.Forms.CheckBox cbCool1;
        private System.Windows.Forms.CheckBox cbPress;
        private System.Windows.Forms.Button buttonVerify;
        private System.Windows.Forms.Button buttonRestore;
        private System.Windows.Forms.TextBox tbMain;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.PictureBox pb;
    }
}