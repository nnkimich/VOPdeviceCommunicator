namespace E3000Communicator
{
    partial class LiveProgramForm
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
            this.buttonRead = new System.Windows.Forms.Button();
            this.textBoxProgNumber = new System.Windows.Forms.TextBox();
            this.labelProgNumber = new System.Windows.Forms.Label();
            this.pictureBoxGrafic = new System.Windows.Forms.PictureBox();
            this.textBoxProgName = new System.Windows.Forms.TextBox();
            this.labelProgName = new System.Windows.Forms.Label();
            this.labelDryTemp = new System.Windows.Forms.Label();
            this.textBoxDryTemp = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxPreDryTime = new System.Windows.Forms.TextBox();
            this.labelDryTime = new System.Windows.Forms.Label();
            this.textBoxDryTime = new System.Windows.Forms.TextBox();
            this.labelFireTime = new System.Windows.Forms.Label();
            this.textBoxFireTime = new System.Windows.Forms.TextBox();
            this.labelFireTemp = new System.Windows.Forms.Label();
            this.textBoxFireTemp = new System.Windows.Forms.TextBox();
            this.labelRiseRate = new System.Windows.Forms.Label();
            this.textBoxRiseRate = new System.Windows.Forms.TextBox();
            this.labelOpenTime = new System.Windows.Forms.Label();
            this.textBoxOpenTime = new System.Windows.Forms.TextBox();
            this.labelCoolTime = new System.Windows.Forms.Label();
            this.textBoxCoolTime = new System.Windows.Forms.TextBox();
            this.labelvacRunTime = new System.Windows.Forms.Label();
            this.textBoxVacRunTime = new System.Windows.Forms.TextBox();
            this.labelVacRunTemp = new System.Windows.Forms.Label();
            this.textBoxVacRunTemp = new System.Windows.Forms.TextBox();
            this.labelVacStopTime = new System.Windows.Forms.Label();
            this.textBoxVacStopTime = new System.Windows.Forms.TextBox();
            this.labelVacStopTemp = new System.Windows.Forms.Label();
            this.textBoxVacStopTemp = new System.Windows.Forms.TextBox();
            this.buttonCheck = new System.Windows.Forms.Button();
            this.textBoxCheck = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxIdleTemp = new System.Windows.Forms.TextBox();
            this.buttonWrite = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGrafic)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonRead
            // 
            this.buttonRead.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonRead.Location = new System.Drawing.Point(1599, 327);
            this.buttonRead.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonRead.Name = "buttonRead";
            this.buttonRead.Size = new System.Drawing.Size(126, 53);
            this.buttonRead.TabIndex = 0;
            this.buttonRead.Text = "READ";
            this.buttonRead.UseVisualStyleBackColor = true;
            this.buttonRead.Click += new System.EventHandler(this.buttonRead_Click);
            // 
            // textBoxProgNumber
            // 
            this.textBoxProgNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxProgNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxProgNumber.Location = new System.Drawing.Point(1604, 41);
            this.textBoxProgNumber.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxProgNumber.Name = "textBoxProgNumber";
            this.textBoxProgNumber.Size = new System.Drawing.Size(121, 49);
            this.textBoxProgNumber.TabIndex = 1;
            // 
            // labelProgNumber
            // 
            this.labelProgNumber.AutoSize = true;
            this.labelProgNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelProgNumber.Location = new System.Drawing.Point(1590, 8);
            this.labelProgNumber.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelProgNumber.Name = "labelProgNumber";
            this.labelProgNumber.Size = new System.Drawing.Size(142, 25);
            this.labelProgNumber.TabIndex = 2;
            this.labelProgNumber.Text = "ProgNumber";
            // 
            // pictureBoxGrafic
            // 
            this.pictureBoxGrafic.BackColor = System.Drawing.Color.Azure;
            this.pictureBoxGrafic.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxGrafic.Location = new System.Drawing.Point(9, 14);
            this.pictureBoxGrafic.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBoxGrafic.Name = "pictureBoxGrafic";
            this.pictureBoxGrafic.Size = new System.Drawing.Size(984, 577);
            this.pictureBoxGrafic.TabIndex = 3;
            this.pictureBoxGrafic.TabStop = false;
            this.pictureBoxGrafic.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBoxGrafic_Paint);
            // 
            // textBoxProgName
            // 
            this.textBoxProgName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxProgName.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxProgName.Location = new System.Drawing.Point(1266, 41);
            this.textBoxProgName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxProgName.Name = "textBoxProgName";
            this.textBoxProgName.Size = new System.Drawing.Size(307, 49);
            this.textBoxProgName.TabIndex = 4;
            // 
            // labelProgName
            // 
            this.labelProgName.AutoSize = true;
            this.labelProgName.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelProgName.Location = new System.Drawing.Point(1357, 8);
            this.labelProgName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelProgName.Name = "labelProgName";
            this.labelProgName.Size = new System.Drawing.Size(121, 25);
            this.labelProgName.TabIndex = 5;
            this.labelProgName.Text = "ProgName";
            // 
            // labelDryTemp
            // 
            this.labelDryTemp.AutoSize = true;
            this.labelDryTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDryTemp.ForeColor = System.Drawing.Color.DarkOrange;
            this.labelDryTemp.Location = new System.Drawing.Point(1073, 106);
            this.labelDryTemp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelDryTemp.Name = "labelDryTemp";
            this.labelDryTemp.Size = new System.Drawing.Size(106, 25);
            this.labelDryTemp.TabIndex = 7;
            this.labelDryTemp.Text = "DryTemp";
            // 
            // textBoxDryTemp
            // 
            this.textBoxDryTemp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxDryTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxDryTemp.Location = new System.Drawing.Point(1018, 135);
            this.textBoxDryTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxDryTemp.Name = "textBoxDryTemp";
            this.textBoxDryTemp.Size = new System.Drawing.Size(211, 49);
            this.textBoxDryTemp.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.DarkOrange;
            this.label1.Location = new System.Drawing.Point(1291, 106);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 25);
            this.label1.TabIndex = 9;
            this.label1.Text = "PreDryTime";
            // 
            // textBoxPreDryTime
            // 
            this.textBoxPreDryTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxPreDryTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxPreDryTime.ForeColor = System.Drawing.Color.Gray;
            this.textBoxPreDryTime.Location = new System.Drawing.Point(1266, 135);
            this.textBoxPreDryTime.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxPreDryTime.Name = "textBoxPreDryTime";
            this.textBoxPreDryTime.Size = new System.Drawing.Size(211, 49);
            this.textBoxPreDryTime.TabIndex = 8;
            // 
            // labelDryTime
            // 
            this.labelDryTime.AutoSize = true;
            this.labelDryTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDryTime.ForeColor = System.Drawing.Color.DarkOrange;
            this.labelDryTime.Location = new System.Drawing.Point(1556, 106);
            this.labelDryTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelDryTime.Name = "labelDryTime";
            this.labelDryTime.Size = new System.Drawing.Size(99, 25);
            this.labelDryTime.TabIndex = 11;
            this.labelDryTime.Text = "DryTime";
            // 
            // textBoxDryTime
            // 
            this.textBoxDryTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxDryTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxDryTime.Location = new System.Drawing.Point(1514, 137);
            this.textBoxDryTime.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxDryTime.Name = "textBoxDryTime";
            this.textBoxDryTime.Size = new System.Drawing.Size(211, 49);
            this.textBoxDryTime.TabIndex = 10;
            // 
            // labelFireTime
            // 
            this.labelFireTime.AutoSize = true;
            this.labelFireTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelFireTime.ForeColor = System.Drawing.Color.Red;
            this.labelFireTime.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.labelFireTime.Location = new System.Drawing.Point(1556, 203);
            this.labelFireTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelFireTime.Name = "labelFireTime";
            this.labelFireTime.Size = new System.Drawing.Size(104, 25);
            this.labelFireTime.TabIndex = 17;
            this.labelFireTime.Text = "FireTime";
            // 
            // textBoxFireTime
            // 
            this.textBoxFireTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxFireTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxFireTime.ForeColor = System.Drawing.Color.Red;
            this.textBoxFireTime.Location = new System.Drawing.Point(1514, 233);
            this.textBoxFireTime.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxFireTime.Name = "textBoxFireTime";
            this.textBoxFireTime.Size = new System.Drawing.Size(211, 49);
            this.textBoxFireTime.TabIndex = 16;
            // 
            // labelFireTemp
            // 
            this.labelFireTemp.AutoSize = true;
            this.labelFireTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelFireTemp.ForeColor = System.Drawing.Color.Red;
            this.labelFireTemp.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.labelFireTemp.Location = new System.Drawing.Point(1315, 202);
            this.labelFireTemp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelFireTemp.Name = "labelFireTemp";
            this.labelFireTemp.Size = new System.Drawing.Size(111, 25);
            this.labelFireTemp.TabIndex = 15;
            this.labelFireTemp.Text = "FireTemp";
            // 
            // textBoxFireTemp
            // 
            this.textBoxFireTemp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxFireTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxFireTemp.ForeColor = System.Drawing.Color.Red;
            this.textBoxFireTemp.Location = new System.Drawing.Point(1266, 229);
            this.textBoxFireTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxFireTemp.Name = "textBoxFireTemp";
            this.textBoxFireTemp.Size = new System.Drawing.Size(211, 49);
            this.textBoxFireTemp.TabIndex = 14;
            // 
            // labelRiseRate
            // 
            this.labelRiseRate.AutoSize = true;
            this.labelRiseRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelRiseRate.ForeColor = System.Drawing.Color.Orange;
            this.labelRiseRate.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.labelRiseRate.Location = new System.Drawing.Point(1071, 203);
            this.labelRiseRate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelRiseRate.Name = "labelRiseRate";
            this.labelRiseRate.Size = new System.Drawing.Size(108, 25);
            this.labelRiseRate.TabIndex = 13;
            this.labelRiseRate.Text = "RiseRate";
            // 
            // textBoxRiseRate
            // 
            this.textBoxRiseRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxRiseRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxRiseRate.ForeColor = System.Drawing.Color.Orange;
            this.textBoxRiseRate.Location = new System.Drawing.Point(1018, 229);
            this.textBoxRiseRate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxRiseRate.Name = "textBoxRiseRate";
            this.textBoxRiseRate.Size = new System.Drawing.Size(211, 49);
            this.textBoxRiseRate.TabIndex = 12;
            // 
            // labelOpenTime
            // 
            this.labelOpenTime.AutoSize = true;
            this.labelOpenTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelOpenTime.ForeColor = System.Drawing.Color.DarkGreen;
            this.labelOpenTime.Location = new System.Drawing.Point(1307, 293);
            this.labelOpenTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelOpenTime.Name = "labelOpenTime";
            this.labelOpenTime.Size = new System.Drawing.Size(119, 25);
            this.labelOpenTime.TabIndex = 21;
            this.labelOpenTime.Text = "OpenTime";
            // 
            // textBoxOpenTime
            // 
            this.textBoxOpenTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxOpenTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxOpenTime.ForeColor = System.Drawing.Color.Green;
            this.textBoxOpenTime.Location = new System.Drawing.Point(1267, 323);
            this.textBoxOpenTime.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxOpenTime.Name = "textBoxOpenTime";
            this.textBoxOpenTime.Size = new System.Drawing.Size(211, 49);
            this.textBoxOpenTime.TabIndex = 20;
            // 
            // labelCoolTime
            // 
            this.labelCoolTime.AutoSize = true;
            this.labelCoolTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCoolTime.ForeColor = System.Drawing.Color.DarkGreen;
            this.labelCoolTime.Location = new System.Drawing.Point(1068, 293);
            this.labelCoolTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelCoolTime.Name = "labelCoolTime";
            this.labelCoolTime.Size = new System.Drawing.Size(111, 25);
            this.labelCoolTime.TabIndex = 19;
            this.labelCoolTime.Text = "CoolTime";
            // 
            // textBoxCoolTime
            // 
            this.textBoxCoolTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxCoolTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxCoolTime.ForeColor = System.Drawing.Color.LightGreen;
            this.textBoxCoolTime.Location = new System.Drawing.Point(1018, 323);
            this.textBoxCoolTime.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxCoolTime.Name = "textBoxCoolTime";
            this.textBoxCoolTime.Size = new System.Drawing.Size(211, 49);
            this.textBoxCoolTime.TabIndex = 18;
            // 
            // labelvacRunTime
            // 
            this.labelvacRunTime.AutoSize = true;
            this.labelvacRunTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelvacRunTime.ForeColor = System.Drawing.Color.Blue;
            this.labelvacRunTime.Location = new System.Drawing.Point(1046, 481);
            this.labelvacRunTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelvacRunTime.Name = "labelvacRunTime";
            this.labelvacRunTime.Size = new System.Drawing.Size(145, 25);
            this.labelvacRunTime.TabIndex = 25;
            this.labelvacRunTime.Text = "VacRunTime";
            // 
            // textBoxVacRunTime
            // 
            this.textBoxVacRunTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxVacRunTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxVacRunTime.ForeColor = System.Drawing.Color.Blue;
            this.textBoxVacRunTime.Location = new System.Drawing.Point(1019, 511);
            this.textBoxVacRunTime.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxVacRunTime.Name = "textBoxVacRunTime";
            this.textBoxVacRunTime.Size = new System.Drawing.Size(211, 49);
            this.textBoxVacRunTime.TabIndex = 24;
            // 
            // labelVacRunTemp
            // 
            this.labelVacRunTemp.AutoSize = true;
            this.labelVacRunTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelVacRunTemp.ForeColor = System.Drawing.Color.Blue;
            this.labelVacRunTemp.Location = new System.Drawing.Point(1039, 388);
            this.labelVacRunTemp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelVacRunTemp.Name = "labelVacRunTemp";
            this.labelVacRunTemp.Size = new System.Drawing.Size(152, 25);
            this.labelVacRunTemp.TabIndex = 23;
            this.labelVacRunTemp.Text = "VacRunTemp";
            // 
            // textBoxVacRunTemp
            // 
            this.textBoxVacRunTemp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxVacRunTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxVacRunTemp.ForeColor = System.Drawing.Color.Blue;
            this.textBoxVacRunTemp.Location = new System.Drawing.Point(1018, 417);
            this.textBoxVacRunTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxVacRunTemp.Name = "textBoxVacRunTemp";
            this.textBoxVacRunTemp.Size = new System.Drawing.Size(211, 49);
            this.textBoxVacRunTemp.TabIndex = 22;
            // 
            // labelVacStopTime
            // 
            this.labelVacStopTime.AutoSize = true;
            this.labelVacStopTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelVacStopTime.ForeColor = System.Drawing.Color.Blue;
            this.labelVacStopTime.Location = new System.Drawing.Point(1291, 483);
            this.labelVacStopTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelVacStopTime.Name = "labelVacStopTime";
            this.labelVacStopTime.Size = new System.Drawing.Size(151, 25);
            this.labelVacStopTime.TabIndex = 29;
            this.labelVacStopTime.Text = "VacStopTime";
            // 
            // textBoxVacStopTime
            // 
            this.textBoxVacStopTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxVacStopTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxVacStopTime.ForeColor = System.Drawing.Color.Blue;
            this.textBoxVacStopTime.Location = new System.Drawing.Point(1268, 511);
            this.textBoxVacStopTime.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxVacStopTime.Name = "textBoxVacStopTime";
            this.textBoxVacStopTime.Size = new System.Drawing.Size(211, 49);
            this.textBoxVacStopTime.TabIndex = 28;
            // 
            // labelVacStopTemp
            // 
            this.labelVacStopTemp.AutoSize = true;
            this.labelVacStopTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelVacStopTemp.ForeColor = System.Drawing.Color.Blue;
            this.labelVacStopTemp.Location = new System.Drawing.Point(1284, 388);
            this.labelVacStopTemp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelVacStopTemp.Name = "labelVacStopTemp";
            this.labelVacStopTemp.Size = new System.Drawing.Size(158, 25);
            this.labelVacStopTemp.TabIndex = 27;
            this.labelVacStopTemp.Text = "VacStopTemp";
            // 
            // textBoxVacStopTemp
            // 
            this.textBoxVacStopTemp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxVacStopTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxVacStopTemp.ForeColor = System.Drawing.Color.Blue;
            this.textBoxVacStopTemp.Location = new System.Drawing.Point(1267, 417);
            this.textBoxVacStopTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxVacStopTemp.Name = "textBoxVacStopTemp";
            this.textBoxVacStopTemp.Size = new System.Drawing.Size(211, 49);
            this.textBoxVacStopTemp.TabIndex = 26;
            // 
            // buttonCheck
            // 
            this.buttonCheck.BackColor = System.Drawing.Color.NavajoWhite;
            this.buttonCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonCheck.Location = new System.Drawing.Point(1599, 417);
            this.buttonCheck.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonCheck.Name = "buttonCheck";
            this.buttonCheck.Size = new System.Drawing.Size(126, 53);
            this.buttonCheck.TabIndex = 30;
            this.buttonCheck.Text = "CHECK";
            this.buttonCheck.UseVisualStyleBackColor = false;
            this.buttonCheck.Click += new System.EventHandler(this.buttonCheck_Click);
            // 
            // textBoxCheck
            // 
            this.textBoxCheck.BackColor = System.Drawing.Color.Azure;
            this.textBoxCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxCheck.Location = new System.Drawing.Point(9, 610);
            this.textBoxCheck.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxCheck.Multiline = true;
            this.textBoxCheck.Name = "textBoxCheck";
            this.textBoxCheck.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxCheck.Size = new System.Drawing.Size(1716, 273);
            this.textBoxCheck.TabIndex = 31;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(1073, 11);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 25);
            this.label2.TabIndex = 33;
            this.label2.Text = "IdleTemp";
            // 
            // textBoxIdleTemp
            // 
            this.textBoxIdleTemp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxIdleTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxIdleTemp.Location = new System.Drawing.Point(1018, 41);
            this.textBoxIdleTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxIdleTemp.Name = "textBoxIdleTemp";
            this.textBoxIdleTemp.Size = new System.Drawing.Size(211, 49);
            this.textBoxIdleTemp.TabIndex = 32;
            // 
            // buttonWrite
            // 
            this.buttonWrite.BackColor = System.Drawing.Color.LightPink;
            this.buttonWrite.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonWrite.Location = new System.Drawing.Point(1599, 507);
            this.buttonWrite.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonWrite.Name = "buttonWrite";
            this.buttonWrite.Size = new System.Drawing.Size(126, 53);
            this.buttonWrite.TabIndex = 34;
            this.buttonWrite.Text = "WRITE";
            this.buttonWrite.UseVisualStyleBackColor = false;
            this.buttonWrite.Click += new System.EventHandler(this.buttonWrite_Click);
            // 
            // LiveProgramForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.OldLace;
            this.ClientSize = new System.Drawing.Size(1758, 897);
            this.Controls.Add(this.buttonWrite);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxIdleTemp);
            this.Controls.Add(this.textBoxCheck);
            this.Controls.Add(this.buttonCheck);
            this.Controls.Add(this.labelVacStopTime);
            this.Controls.Add(this.textBoxVacStopTime);
            this.Controls.Add(this.labelVacStopTemp);
            this.Controls.Add(this.textBoxVacStopTemp);
            this.Controls.Add(this.labelvacRunTime);
            this.Controls.Add(this.textBoxVacRunTime);
            this.Controls.Add(this.labelVacRunTemp);
            this.Controls.Add(this.textBoxVacRunTemp);
            this.Controls.Add(this.labelOpenTime);
            this.Controls.Add(this.textBoxOpenTime);
            this.Controls.Add(this.labelCoolTime);
            this.Controls.Add(this.textBoxCoolTime);
            this.Controls.Add(this.labelFireTime);
            this.Controls.Add(this.textBoxFireTime);
            this.Controls.Add(this.labelFireTemp);
            this.Controls.Add(this.textBoxFireTemp);
            this.Controls.Add(this.labelRiseRate);
            this.Controls.Add(this.textBoxRiseRate);
            this.Controls.Add(this.labelDryTime);
            this.Controls.Add(this.textBoxDryTime);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxPreDryTime);
            this.Controls.Add(this.labelDryTemp);
            this.Controls.Add(this.textBoxDryTemp);
            this.Controls.Add(this.labelProgName);
            this.Controls.Add(this.textBoxProgName);
            this.Controls.Add(this.pictureBoxGrafic);
            this.Controls.Add(this.labelProgNumber);
            this.Controls.Add(this.textBoxProgNumber);
            this.Controls.Add(this.buttonRead);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "LiveProgramForm";
            this.Text = "LiveProgramForm";
            this.Load += new System.EventHandler(this.LiveProgramForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGrafic)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonRead;
        private System.Windows.Forms.TextBox textBoxProgNumber;
        private System.Windows.Forms.Label labelProgNumber;
        private System.Windows.Forms.PictureBox pictureBoxGrafic;
        private System.Windows.Forms.TextBox textBoxProgName;
        private System.Windows.Forms.Label labelProgName;
        private System.Windows.Forms.Label labelDryTemp;
        private System.Windows.Forms.TextBox textBoxDryTemp;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxPreDryTime;
        private System.Windows.Forms.Label labelDryTime;
        private System.Windows.Forms.TextBox textBoxDryTime;
        private System.Windows.Forms.Label labelFireTime;
        private System.Windows.Forms.TextBox textBoxFireTime;
        private System.Windows.Forms.Label labelFireTemp;
        private System.Windows.Forms.TextBox textBoxFireTemp;
        private System.Windows.Forms.Label labelRiseRate;
        private System.Windows.Forms.TextBox textBoxRiseRate;
        private System.Windows.Forms.Label labelOpenTime;
        private System.Windows.Forms.TextBox textBoxOpenTime;
        private System.Windows.Forms.Label labelCoolTime;
        private System.Windows.Forms.TextBox textBoxCoolTime;
        private System.Windows.Forms.Label labelvacRunTime;
        private System.Windows.Forms.TextBox textBoxVacRunTime;
        private System.Windows.Forms.Label labelVacRunTemp;
        private System.Windows.Forms.TextBox textBoxVacRunTemp;
        private System.Windows.Forms.Label labelVacStopTime;
        private System.Windows.Forms.TextBox textBoxVacStopTime;
        private System.Windows.Forms.Label labelVacStopTemp;
        private System.Windows.Forms.TextBox textBoxVacStopTemp;
        private System.Windows.Forms.Button buttonCheck;
        private System.Windows.Forms.TextBox textBoxCheck;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxIdleTemp;
        private System.Windows.Forms.Button buttonWrite;
    }
}