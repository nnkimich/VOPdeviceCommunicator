namespace E3000Communicator
{
    partial class LiveControlForm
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
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.buttonUp = new System.Windows.Forms.Button();
            this.buttonDown = new System.Windows.Forms.Button();
            this.buttonStart = new System.Windows.Forms.Button();
            this.buttonStop = new System.Windows.Forms.Button();
            this.buttonGetData = new System.Windows.Forms.Button();
            this.textBoxLiveControl = new System.Windows.Forms.TextBox();
            this.textBox1ProgramData = new System.Windows.Forms.TextBox();
            this.textBoxTemp = new System.Windows.Forms.TextBox();
            this.labelTemp = new System.Windows.Forms.Label();
            this.labelVac = new System.Windows.Forms.Label();
            this.textBoxVac = new System.Windows.Forms.TextBox();
            this.labelProgramTimer = new System.Windows.Forms.Label();
            this.textBoxProgramTimer = new System.Windows.Forms.TextBox();
            this.pictureBoxSensorUp = new System.Windows.Forms.PictureBox();
            this.pictureBoxSensorDry = new System.Windows.Forms.PictureBox();
            this.pictureBoxSensorDown = new System.Windows.Forms.PictureBox();
            this.pictureBoxPump = new System.Windows.Forms.PictureBox();
            this.pictureBoxVent = new System.Windows.Forms.PictureBox();
            this.pictureBoxAutoCal = new System.Windows.Forms.PictureBox();
            this.labelPump = new System.Windows.Forms.Label();
            this.labelVentil = new System.Windows.Forms.Label();
            this.labelAutoCal = new System.Windows.Forms.Label();
            this.labelMode = new System.Windows.Forms.Label();
            this.textBoxMode = new System.Windows.Forms.TextBox();
            this.labelVacMode = new System.Windows.Forms.Label();
            this.textBoxVacuumMode = new System.Windows.Forms.TextBox();
            this.labelPostion = new System.Windows.Forms.Label();
            this.textBoxPosition = new System.Windows.Forms.TextBox();
            this.labelReady = new System.Windows.Forms.Label();
            this.pictureBoxReady = new System.Windows.Forms.PictureBox();
            this.pictureBoxPosition = new System.Windows.Forms.PictureBox();
            this.labelModeTimer = new System.Windows.Forms.Label();
            this.textBoxModeTimer = new System.Windows.Forms.TextBox();
            this.pictureBoxGrafic = new System.Windows.Forms.PictureBox();
            this.textBoxProgramNumber = new System.Windows.Forms.TextBox();
            this.butonProgramSet = new System.Windows.Forms.Button();
            this.labelProgramSet = new System.Windows.Forms.Label();
            this.pictureBoxRunBar = new System.Windows.Forms.PictureBox();
            this.richTextBoxParam = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.labelPredry = new System.Windows.Forms.Label();
            this.labelDry = new System.Windows.Forms.Label();
            this.labelRising = new System.Windows.Forms.Label();
            this.labelFiring = new System.Windows.Forms.Label();
            this.labelCool1 = new System.Windows.Forms.Label();
            this.labelOpen = new System.Windows.Forms.Label();
            this.labelVacStart = new System.Windows.Forms.Label();
            this.labelVacStop = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSensorUp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSensorDry)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSensorDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPump)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxVent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxAutoCal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxReady)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPosition)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGrafic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRunBar)).BeginInit();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Interval = 200;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // buttonUp
            // 
            this.buttonUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonUp.Location = new System.Drawing.Point(764, 392);
            this.buttonUp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonUp.Name = "buttonUp";
            this.buttonUp.Size = new System.Drawing.Size(181, 63);
            this.buttonUp.TabIndex = 0;
            this.buttonUp.Tag = "if (((buton == B_UP)||(vbuton==B_UP))&&(MAUP == NO)) goto masa_go_up;";
            this.buttonUp.Text = "UP";
            this.buttonUp.UseVisualStyleBackColor = true;
            this.buttonUp.Click += new System.EventHandler(this.buttonUp_Click);
            // 
            // buttonDown
            // 
            this.buttonDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonDown.Location = new System.Drawing.Point(764, 477);
            this.buttonDown.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonDown.Name = "buttonDown";
            this.buttonDown.Size = new System.Drawing.Size(181, 63);
            this.buttonDown.TabIndex = 1;
            this.buttonDown.Tag = "if (((buton == B_UP)||(vbuton==B_UP))&&(MAUP == NO)) goto masa_go_up;";
            this.buttonDown.Text = "DOWN";
            this.buttonDown.UseVisualStyleBackColor = true;
            this.buttonDown.Click += new System.EventHandler(this.buttonDown_Click);
            // 
            // buttonStart
            // 
            this.buttonStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.buttonStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonStart.Location = new System.Drawing.Point(268, 477);
            this.buttonStart.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(181, 63);
            this.buttonStart.TabIndex = 2;
            this.buttonStart.Tag = "if (((buton == B_UP)||(vbuton==B_UP))&&(MAUP == NO)) goto masa_go_up;";
            this.buttonStart.Text = "START";
            this.buttonStart.UseVisualStyleBackColor = false;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            // 
            // buttonStop
            // 
            this.buttonStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.buttonStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonStop.Location = new System.Drawing.Point(473, 477);
            this.buttonStop.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonStop.Name = "buttonStop";
            this.buttonStop.Size = new System.Drawing.Size(181, 63);
            this.buttonStop.TabIndex = 3;
            this.buttonStop.Tag = "if (((buton == B_UP)||(vbuton==B_UP))&&(MAUP == NO)) goto masa_go_up;";
            this.buttonStop.Text = "STOP";
            this.buttonStop.UseVisualStyleBackColor = false;
            this.buttonStop.Click += new System.EventHandler(this.buttonStop_Click);
            // 
            // buttonGetData
            // 
            this.buttonGetData.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonGetData.Location = new System.Drawing.Point(975, 986);
            this.buttonGetData.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonGetData.Name = "buttonGetData";
            this.buttonGetData.Size = new System.Drawing.Size(179, 62);
            this.buttonGetData.TabIndex = 4;
            this.buttonGetData.Tag = "if (((buton == B_UP)||(vbuton==B_UP))&&(MAUP == NO)) goto masa_go_up;";
            this.buttonGetData.Text = "DATA";
            this.buttonGetData.UseVisualStyleBackColor = true;
            this.buttonGetData.Click += new System.EventHandler(this.buttonGetData_Click);
            // 
            // textBoxLiveControl
            // 
            this.textBoxLiveControl.Location = new System.Drawing.Point(1188, 986);
            this.textBoxLiveControl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxLiveControl.Multiline = true;
            this.textBoxLiveControl.Name = "textBoxLiveControl";
            this.textBoxLiveControl.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxLiveControl.Size = new System.Drawing.Size(824, 56);
            this.textBoxLiveControl.TabIndex = 5;
            // 
            // textBox1ProgramData
            // 
            this.textBox1ProgramData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.textBox1ProgramData.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox1ProgramData.Location = new System.Drawing.Point(1221, 19);
            this.textBox1ProgramData.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox1ProgramData.Multiline = true;
            this.textBox1ProgramData.Name = "textBox1ProgramData";
            this.textBox1ProgramData.ReadOnly = true;
            this.textBox1ProgramData.Size = new System.Drawing.Size(792, 304);
            this.textBox1ProgramData.TabIndex = 6;
            // 
            // textBoxTemp
            // 
            this.textBoxTemp.BackColor = System.Drawing.SystemColors.MenuText;
            this.textBoxTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxTemp.ForeColor = System.Drawing.Color.Yellow;
            this.textBoxTemp.Location = new System.Drawing.Point(13, 42);
            this.textBoxTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxTemp.Name = "textBoxTemp";
            this.textBoxTemp.ReadOnly = true;
            this.textBoxTemp.Size = new System.Drawing.Size(163, 67);
            this.textBoxTemp.TabIndex = 7;
            // 
            // labelTemp
            // 
            this.labelTemp.AutoSize = true;
            this.labelTemp.Location = new System.Drawing.Point(47, 13);
            this.labelTemp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTemp.Name = "labelTemp";
            this.labelTemp.Size = new System.Drawing.Size(98, 25);
            this.labelTemp.TabIndex = 8;
            this.labelTemp.Text = "TEMP[C]";
            // 
            // labelVac
            // 
            this.labelVac.AutoSize = true;
            this.labelVac.Location = new System.Drawing.Point(53, 138);
            this.labelVac.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelVac.Name = "labelVac";
            this.labelVac.Size = new System.Drawing.Size(92, 25);
            this.labelVac.TabIndex = 10;
            this.labelVac.Text = "VAC [%]";
            // 
            // textBoxVac
            // 
            this.textBoxVac.BackColor = System.Drawing.SystemColors.MenuText;
            this.textBoxVac.Enabled = false;
            this.textBoxVac.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxVac.ForeColor = System.Drawing.Color.Yellow;
            this.textBoxVac.Location = new System.Drawing.Point(13, 167);
            this.textBoxVac.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxVac.Name = "textBoxVac";
            this.textBoxVac.ReadOnly = true;
            this.textBoxVac.Size = new System.Drawing.Size(163, 67);
            this.textBoxVac.TabIndex = 9;
            this.textBoxVac.TextChanged += new System.EventHandler(this.textBoxVac_TextChanged);
            // 
            // labelProgramTimer
            // 
            this.labelProgramTimer.AutoSize = true;
            this.labelProgramTimer.Location = new System.Drawing.Point(395, 15);
            this.labelProgramTimer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelProgramTimer.Name = "labelProgramTimer";
            this.labelProgramTimer.Size = new System.Drawing.Size(153, 25);
            this.labelProgramTimer.TabIndex = 12;
            this.labelProgramTimer.Text = "Program Timer";
            // 
            // textBoxProgramTimer
            // 
            this.textBoxProgramTimer.BackColor = System.Drawing.SystemColors.MenuText;
            this.textBoxProgramTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxProgramTimer.ForeColor = System.Drawing.Color.Yellow;
            this.textBoxProgramTimer.Location = new System.Drawing.Point(207, 45);
            this.textBoxProgramTimer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxProgramTimer.Name = "textBoxProgramTimer";
            this.textBoxProgramTimer.ReadOnly = true;
            this.textBoxProgramTimer.Size = new System.Drawing.Size(610, 67);
            this.textBoxProgramTimer.TabIndex = 11;
            // 
            // pictureBoxSensorUp
            // 
            this.pictureBoxSensorUp.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxSensorUp.Location = new System.Drawing.Point(926, 19);
            this.pictureBoxSensorUp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBoxSensorUp.Name = "pictureBoxSensorUp";
            this.pictureBoxSensorUp.Size = new System.Drawing.Size(38, 38);
            this.pictureBoxSensorUp.TabIndex = 13;
            this.pictureBoxSensorUp.TabStop = false;
            // 
            // pictureBoxSensorDry
            // 
            this.pictureBoxSensorDry.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxSensorDry.Location = new System.Drawing.Point(926, 105);
            this.pictureBoxSensorDry.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBoxSensorDry.Name = "pictureBoxSensorDry";
            this.pictureBoxSensorDry.Size = new System.Drawing.Size(38, 38);
            this.pictureBoxSensorDry.TabIndex = 14;
            this.pictureBoxSensorDry.TabStop = false;
            // 
            // pictureBoxSensorDown
            // 
            this.pictureBoxSensorDown.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxSensorDown.Location = new System.Drawing.Point(926, 869);
            this.pictureBoxSensorDown.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBoxSensorDown.Name = "pictureBoxSensorDown";
            this.pictureBoxSensorDown.Size = new System.Drawing.Size(38, 38);
            this.pictureBoxSensorDown.TabIndex = 15;
            this.pictureBoxSensorDown.TabStop = false;
            // 
            // pictureBoxPump
            // 
            this.pictureBoxPump.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxPump.Location = new System.Drawing.Point(696, 143);
            this.pictureBoxPump.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBoxPump.Name = "pictureBoxPump";
            this.pictureBoxPump.Size = new System.Drawing.Size(38, 38);
            this.pictureBoxPump.TabIndex = 16;
            this.pictureBoxPump.TabStop = false;
            // 
            // pictureBoxVent
            // 
            this.pictureBoxVent.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxVent.Location = new System.Drawing.Point(696, 196);
            this.pictureBoxVent.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBoxVent.Name = "pictureBoxVent";
            this.pictureBoxVent.Size = new System.Drawing.Size(38, 38);
            this.pictureBoxVent.TabIndex = 17;
            this.pictureBoxVent.TabStop = false;
            // 
            // pictureBoxAutoCal
            // 
            this.pictureBoxAutoCal.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxAutoCal.Location = new System.Drawing.Point(1033, 62);
            this.pictureBoxAutoCal.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBoxAutoCal.Name = "pictureBoxAutoCal";
            this.pictureBoxAutoCal.Size = new System.Drawing.Size(38, 38);
            this.pictureBoxAutoCal.TabIndex = 18;
            this.pictureBoxAutoCal.TabStop = false;
            // 
            // labelPump
            // 
            this.labelPump.AutoSize = true;
            this.labelPump.Location = new System.Drawing.Point(744, 157);
            this.labelPump.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPump.Name = "labelPump";
            this.labelPump.Size = new System.Drawing.Size(73, 25);
            this.labelPump.TabIndex = 19;
            this.labelPump.Text = "PUMP";
            this.labelPump.Click += new System.EventHandler(this.labelPump_Click);
            // 
            // labelVentil
            // 
            this.labelVentil.AutoSize = true;
            this.labelVentil.Location = new System.Drawing.Point(744, 210);
            this.labelVentil.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelVentil.Name = "labelVentil";
            this.labelVentil.Size = new System.Drawing.Size(85, 25);
            this.labelVentil.TabIndex = 20;
            this.labelVentil.Text = "VENTIL";
            // 
            // labelAutoCal
            // 
            this.labelAutoCal.AutoSize = true;
            this.labelAutoCal.Location = new System.Drawing.Point(1082, 70);
            this.labelAutoCal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelAutoCal.Name = "labelAutoCal";
            this.labelAutoCal.Size = new System.Drawing.Size(88, 25);
            this.labelAutoCal.TabIndex = 21;
            this.labelAutoCal.Text = "AutoCal";
            this.labelAutoCal.Click += new System.EventHandler(this.labelAutoCal_Click);
            // 
            // labelMode
            // 
            this.labelMode.AutoSize = true;
            this.labelMode.Location = new System.Drawing.Point(358, 255);
            this.labelMode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelMode.Name = "labelMode";
            this.labelMode.Size = new System.Drawing.Size(75, 25);
            this.labelMode.TabIndex = 23;
            this.labelMode.Text = "MODE";
            // 
            // textBoxMode
            // 
            this.textBoxMode.BackColor = System.Drawing.SystemColors.MenuText;
            this.textBoxMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxMode.ForeColor = System.Drawing.Color.Yellow;
            this.textBoxMode.Location = new System.Drawing.Point(270, 286);
            this.textBoxMode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxMode.Name = "textBoxMode";
            this.textBoxMode.ReadOnly = true;
            this.textBoxMode.Size = new System.Drawing.Size(350, 67);
            this.textBoxMode.TabIndex = 22;
            // 
            // labelVacMode
            // 
            this.labelVacMode.AutoSize = true;
            this.labelVacMode.Location = new System.Drawing.Point(398, 138);
            this.labelVacMode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelVacMode.Name = "labelVacMode";
            this.labelVacMode.Size = new System.Drawing.Size(150, 25);
            this.labelVacMode.TabIndex = 25;
            this.labelVacMode.Text = "Vacuum Mode";
            this.labelVacMode.Click += new System.EventHandler(this.labelVacMode_Click);
            // 
            // textBoxVacuumMode
            // 
            this.textBoxVacuumMode.BackColor = System.Drawing.SystemColors.MenuText;
            this.textBoxVacuumMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxVacuumMode.ForeColor = System.Drawing.Color.Yellow;
            this.textBoxVacuumMode.Location = new System.Drawing.Point(207, 167);
            this.textBoxVacuumMode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxVacuumMode.Name = "textBoxVacuumMode";
            this.textBoxVacuumMode.ReadOnly = true;
            this.textBoxVacuumMode.Size = new System.Drawing.Size(462, 67);
            this.textBoxVacuumMode.TabIndex = 24;
            // 
            // labelPostion
            // 
            this.labelPostion.AutoSize = true;
            this.labelPostion.Location = new System.Drawing.Point(672, 255);
            this.labelPostion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPostion.Name = "labelPostion";
            this.labelPostion.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.labelPostion.Size = new System.Drawing.Size(110, 25);
            this.labelPostion.TabIndex = 27;
            this.labelPostion.Text = "POSITION";
            // 
            // textBoxPosition
            // 
            this.textBoxPosition.BackColor = System.Drawing.SystemColors.MenuText;
            this.textBoxPosition.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxPosition.ForeColor = System.Drawing.Color.Yellow;
            this.textBoxPosition.Location = new System.Drawing.Point(650, 286);
            this.textBoxPosition.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxPosition.Name = "textBoxPosition";
            this.textBoxPosition.ReadOnly = true;
            this.textBoxPosition.Size = new System.Drawing.Size(167, 67);
            this.textBoxPosition.TabIndex = 26;
            // 
            // labelReady
            // 
            this.labelReady.AutoSize = true;
            this.labelReady.Location = new System.Drawing.Point(126, 499);
            this.labelReady.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelReady.Name = "labelReady";
            this.labelReady.Size = new System.Drawing.Size(74, 25);
            this.labelReady.TabIndex = 29;
            this.labelReady.Text = "Ready";
            // 
            // pictureBoxReady
            // 
            this.pictureBoxReady.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxReady.Location = new System.Drawing.Point(208, 492);
            this.pictureBoxReady.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBoxReady.Name = "pictureBoxReady";
            this.pictureBoxReady.Size = new System.Drawing.Size(38, 38);
            this.pictureBoxReady.TabIndex = 28;
            this.pictureBoxReady.TabStop = false;
            this.pictureBoxReady.Click += new System.EventHandler(this.pictureBoxReady_Click);
            // 
            // pictureBoxPosition
            // 
            this.pictureBoxPosition.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.pictureBoxPosition.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxPosition.Location = new System.Drawing.Point(975, 19);
            this.pictureBoxPosition.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBoxPosition.Name = "pictureBoxPosition";
            this.pictureBoxPosition.Size = new System.Drawing.Size(35, 912);
            this.pictureBoxPosition.TabIndex = 30;
            this.pictureBoxPosition.TabStop = false;
            this.pictureBoxPosition.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBoxPosition_Paint);
            // 
            // labelModeTimer
            // 
            this.labelModeTimer.AutoSize = true;
            this.labelModeTimer.Location = new System.Drawing.Point(49, 255);
            this.labelModeTimer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelModeTimer.Name = "labelModeTimer";
            this.labelModeTimer.Size = new System.Drawing.Size(152, 25);
            this.labelModeTimer.TabIndex = 32;
            this.labelModeTimer.Text = "MODE  TIMER";
            // 
            // textBoxModeTimer
            // 
            this.textBoxModeTimer.BackColor = System.Drawing.SystemColors.MenuText;
            this.textBoxModeTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxModeTimer.ForeColor = System.Drawing.Color.Yellow;
            this.textBoxModeTimer.Location = new System.Drawing.Point(13, 286);
            this.textBoxModeTimer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxModeTimer.Name = "textBoxModeTimer";
            this.textBoxModeTimer.ReadOnly = true;
            this.textBoxModeTimer.Size = new System.Drawing.Size(223, 67);
            this.textBoxModeTimer.TabIndex = 31;
            // 
            // pictureBoxGrafic
            // 
            this.pictureBoxGrafic.BackColor = System.Drawing.Color.OldLace;
            this.pictureBoxGrafic.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxGrafic.Location = new System.Drawing.Point(1018, 333);
            this.pictureBoxGrafic.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBoxGrafic.Name = "pictureBoxGrafic";
            this.pictureBoxGrafic.Size = new System.Drawing.Size(995, 599);
            this.pictureBoxGrafic.TabIndex = 33;
            this.pictureBoxGrafic.TabStop = false;
            this.pictureBoxGrafic.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBoxGrafic_Paint);
            // 
            // textBoxProgramNumber
            // 
            this.textBoxProgramNumber.BackColor = System.Drawing.Color.Gainsboro;
            this.textBoxProgramNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxProgramNumber.Location = new System.Drawing.Point(1018, 197);
            this.textBoxProgramNumber.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxProgramNumber.Name = "textBoxProgramNumber";
            this.textBoxProgramNumber.Size = new System.Drawing.Size(188, 49);
            this.textBoxProgramNumber.TabIndex = 34;
            // 
            // butonProgramSet
            // 
            this.butonProgramSet.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.butonProgramSet.Location = new System.Drawing.Point(1056, 256);
            this.butonProgramSet.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.butonProgramSet.Name = "butonProgramSet";
            this.butonProgramSet.Size = new System.Drawing.Size(98, 53);
            this.butonProgramSet.TabIndex = 35;
            this.butonProgramSet.Text = "SET";
            this.butonProgramSet.UseVisualStyleBackColor = true;
            this.butonProgramSet.Click += new System.EventHandler(this.button1_Click);
            // 
            // labelProgramSet
            // 
            this.labelProgramSet.AutoSize = true;
            this.labelProgramSet.Location = new System.Drawing.Point(1055, 167);
            this.labelProgramSet.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelProgramSet.Name = "labelProgramSet";
            this.labelProgramSet.Size = new System.Drawing.Size(99, 25);
            this.labelProgramSet.TabIndex = 36;
            this.labelProgramSet.Text = "Program ";
            // 
            // pictureBoxRunBar
            // 
            this.pictureBoxRunBar.BackColor = System.Drawing.SystemColors.ControlDark;
            this.pictureBoxRunBar.Location = new System.Drawing.Point(1022, 942);
            this.pictureBoxRunBar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBoxRunBar.Name = "pictureBoxRunBar";
            this.pictureBoxRunBar.Size = new System.Drawing.Size(990, 34);
            this.pictureBoxRunBar.TabIndex = 37;
            this.pictureBoxRunBar.TabStop = false;
            this.pictureBoxRunBar.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBoxRunBar_Paint);
            // 
            // richTextBoxParam
            // 
            this.richTextBoxParam.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.richTextBoxParam.Location = new System.Drawing.Point(13, 585);
            this.richTextBoxParam.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.richTextBoxParam.Name = "richTextBoxParam";
            this.richTextBoxParam.Size = new System.Drawing.Size(879, 463);
            this.richTextBoxParam.TabIndex = 38;
            this.richTextBoxParam.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(264, 545);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(390, 37);
            this.label1.TabIndex = 39;
            this.label1.Text = "GRAPHICS COLOR INFO";
            // 
            // labelPredry
            // 
            this.labelPredry.AutoSize = true;
            this.labelPredry.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPredry.Location = new System.Drawing.Point(30, 628);
            this.labelPredry.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPredry.Name = "labelPredry";
            this.labelPredry.Size = new System.Drawing.Size(98, 32);
            this.labelPredry.TabIndex = 40;
            this.labelPredry.Text = "label2";
            // 
            // labelDry
            // 
            this.labelDry.AutoSize = true;
            this.labelDry.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDry.Location = new System.Drawing.Point(30, 681);
            this.labelDry.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelDry.Name = "labelDry";
            this.labelDry.Size = new System.Drawing.Size(98, 32);
            this.labelDry.TabIndex = 41;
            this.labelDry.Text = "label2";
            // 
            // labelRising
            // 
            this.labelRising.AutoSize = true;
            this.labelRising.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelRising.Location = new System.Drawing.Point(30, 734);
            this.labelRising.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelRising.Name = "labelRising";
            this.labelRising.Size = new System.Drawing.Size(98, 32);
            this.labelRising.TabIndex = 42;
            this.labelRising.Text = "label2";
            // 
            // labelFiring
            // 
            this.labelFiring.AutoSize = true;
            this.labelFiring.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelFiring.Location = new System.Drawing.Point(30, 787);
            this.labelFiring.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelFiring.Name = "labelFiring";
            this.labelFiring.Size = new System.Drawing.Size(98, 32);
            this.labelFiring.TabIndex = 43;
            this.labelFiring.Text = "label2";
            // 
            // labelCool1
            // 
            this.labelCool1.AutoSize = true;
            this.labelCool1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCool1.Location = new System.Drawing.Point(30, 840);
            this.labelCool1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelCool1.Name = "labelCool1";
            this.labelCool1.Size = new System.Drawing.Size(98, 32);
            this.labelCool1.TabIndex = 44;
            this.labelCool1.Text = "label2";
            // 
            // labelOpen
            // 
            this.labelOpen.AutoSize = true;
            this.labelOpen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelOpen.Location = new System.Drawing.Point(30, 893);
            this.labelOpen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelOpen.Name = "labelOpen";
            this.labelOpen.Size = new System.Drawing.Size(98, 32);
            this.labelOpen.TabIndex = 45;
            this.labelOpen.Text = "label2";
            // 
            // labelVacStart
            // 
            this.labelVacStart.AutoSize = true;
            this.labelVacStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelVacStart.Location = new System.Drawing.Point(30, 946);
            this.labelVacStart.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelVacStart.Name = "labelVacStart";
            this.labelVacStart.Size = new System.Drawing.Size(98, 32);
            this.labelVacStart.TabIndex = 46;
            this.labelVacStart.Text = "label2";
            // 
            // labelVacStop
            // 
            this.labelVacStop.AutoSize = true;
            this.labelVacStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelVacStop.Location = new System.Drawing.Point(30, 999);
            this.labelVacStop.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelVacStop.Name = "labelVacStop";
            this.labelVacStop.Size = new System.Drawing.Size(98, 32);
            this.labelVacStop.TabIndex = 47;
            this.labelVacStop.Text = "label3";
            // 
            // LiveControlForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(2032, 1062);
            this.Controls.Add(this.labelVacStop);
            this.Controls.Add(this.labelVacStart);
            this.Controls.Add(this.labelOpen);
            this.Controls.Add(this.labelCool1);
            this.Controls.Add(this.labelFiring);
            this.Controls.Add(this.labelRising);
            this.Controls.Add(this.labelDry);
            this.Controls.Add(this.labelPredry);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.richTextBoxParam);
            this.Controls.Add(this.pictureBoxRunBar);
            this.Controls.Add(this.labelProgramSet);
            this.Controls.Add(this.butonProgramSet);
            this.Controls.Add(this.textBoxProgramNumber);
            this.Controls.Add(this.pictureBoxGrafic);
            this.Controls.Add(this.labelModeTimer);
            this.Controls.Add(this.textBoxModeTimer);
            this.Controls.Add(this.pictureBoxPosition);
            this.Controls.Add(this.labelReady);
            this.Controls.Add(this.pictureBoxReady);
            this.Controls.Add(this.labelPostion);
            this.Controls.Add(this.textBoxPosition);
            this.Controls.Add(this.labelVacMode);
            this.Controls.Add(this.textBoxVacuumMode);
            this.Controls.Add(this.labelMode);
            this.Controls.Add(this.textBoxMode);
            this.Controls.Add(this.labelAutoCal);
            this.Controls.Add(this.labelVentil);
            this.Controls.Add(this.labelPump);
            this.Controls.Add(this.pictureBoxAutoCal);
            this.Controls.Add(this.pictureBoxVent);
            this.Controls.Add(this.pictureBoxPump);
            this.Controls.Add(this.pictureBoxSensorDown);
            this.Controls.Add(this.pictureBoxSensorDry);
            this.Controls.Add(this.pictureBoxSensorUp);
            this.Controls.Add(this.labelProgramTimer);
            this.Controls.Add(this.textBoxProgramTimer);
            this.Controls.Add(this.labelVac);
            this.Controls.Add(this.textBoxVac);
            this.Controls.Add(this.labelTemp);
            this.Controls.Add(this.textBoxTemp);
            this.Controls.Add(this.textBox1ProgramData);
            this.Controls.Add(this.textBoxLiveControl);
            this.Controls.Add(this.buttonGetData);
            this.Controls.Add(this.buttonStop);
            this.Controls.Add(this.buttonStart);
            this.Controls.Add(this.buttonDown);
            this.Controls.Add(this.buttonUp);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "LiveControlForm";
            this.Text = "LiveControlForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.LiveControlForm_FormClosed);
            this.Load += new System.EventHandler(this.LiveControlForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSensorUp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSensorDry)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSensorDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPump)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxVent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxAutoCal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxReady)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPosition)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGrafic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRunBar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button buttonUp;
        private System.Windows.Forms.Button buttonDown;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Button buttonStop;
        private System.Windows.Forms.Button buttonGetData;
        private System.Windows.Forms.TextBox textBoxLiveControl;
        private System.Windows.Forms.TextBox textBox1ProgramData;
        private System.Windows.Forms.TextBox textBoxTemp;
        private System.Windows.Forms.Label labelTemp;
        private System.Windows.Forms.Label labelVac;
        private System.Windows.Forms.TextBox textBoxVac;
        private System.Windows.Forms.Label labelProgramTimer;
        private System.Windows.Forms.TextBox textBoxProgramTimer;
        private System.Windows.Forms.PictureBox pictureBoxSensorUp;
        private System.Windows.Forms.PictureBox pictureBoxSensorDry;
        private System.Windows.Forms.PictureBox pictureBoxSensorDown;
        private System.Windows.Forms.PictureBox pictureBoxPump;
        private System.Windows.Forms.PictureBox pictureBoxVent;
        private System.Windows.Forms.PictureBox pictureBoxAutoCal;
        private System.Windows.Forms.Label labelPump;
        private System.Windows.Forms.Label labelVentil;
        private System.Windows.Forms.Label labelAutoCal;
        private System.Windows.Forms.Label labelMode;
        private System.Windows.Forms.TextBox textBoxMode;
        private System.Windows.Forms.Label labelVacMode;
        private System.Windows.Forms.TextBox textBoxVacuumMode;
        private System.Windows.Forms.Label labelPostion;
        private System.Windows.Forms.TextBox textBoxPosition;
        private System.Windows.Forms.Label labelReady;
        private System.Windows.Forms.PictureBox pictureBoxReady;
        private System.Windows.Forms.PictureBox pictureBoxPosition;
        private System.Windows.Forms.Label labelModeTimer;
        private System.Windows.Forms.TextBox textBoxModeTimer;
        private System.Windows.Forms.PictureBox pictureBoxGrafic;
        private System.Windows.Forms.TextBox textBoxProgramNumber;
        private System.Windows.Forms.Button butonProgramSet;
        private System.Windows.Forms.Label labelProgramSet;
        private System.Windows.Forms.PictureBox pictureBoxRunBar;
        private System.Windows.Forms.RichTextBox richTextBoxParam;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelPredry;
        private System.Windows.Forms.Label labelDry;
        private System.Windows.Forms.Label labelRising;
        private System.Windows.Forms.Label labelFiring;
        private System.Windows.Forms.Label labelCool1;
        private System.Windows.Forms.Label labelOpen;
        private System.Windows.Forms.Label labelVacStart;
        private System.Windows.Forms.Label labelVacStop;
    }
}