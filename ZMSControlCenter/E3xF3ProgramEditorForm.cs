using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace E3000Communicator
{
    public partial class E3xF3ProgramEditorForm : Form
    {
        public static int mul = 2;

        public static int Y3XOFFSET = -250;
        public static int XOFFSET = -500;
        public static int xSTART = 260 * mul + XOFFSET;  // point START
        public static int ySTART = 280 * mul + Y3XOFFSET;

        public static int xEND = 795 * mul + XOFFSET;  // point END
        public static int yEND = 280 * mul + Y3XOFFSET;

        public static int xDOWN = 795 * mul + XOFFSET;  // point DOWN - table is down
        public static int yDOWN = 265 * mul + Y3XOFFSET;

        public static int xOPEN = 755 * mul + XOFFSET;  // point OPEN - table start to open
        public static int yOPEN = 175 * mul + Y3XOFFSET;

        public static int xCOOL = 710 * mul + XOFFSET;  // point COOL - cooling
        public static int yCOOL = 140 * mul + Y3XOFFSET;

        public static int xPH = 665 * mul + XOFFSET;  // point PH - pressing hold
        public static int yPH = 140 * mul + Y3XOFFSET;

        public static int xF3H = 620 * mul + XOFFSET;  // point F3H - FIRE3 hold
        public static int yF3H = 140 * mul + Y3XOFFSET;

        public static int xF3R = 575 * mul + XOFFSET;  // point F3R - FIRE3 rise
        public static int yF3R = 175 * mul + Y3XOFFSET;

        public static int xF2H = 530 * mul + XOFFSET;  // point F2H - FIRE2 hold
        public static int yF2H = 175 * mul + Y3XOFFSET;

        public static int xF2R = 485 * mul + XOFFSET;  // point F2R - FIRE2 rise
        public static int yF2R = 205 * mul + Y3XOFFSET;

        public static int xF1H = 440 * mul + XOFFSET;  // point F1H - FIRE1 hold
        public static int yF1H = 205 * mul + Y3XOFFSET;

        public static int xF1R = 395 * mul + XOFFSET;  // point F1R - FIRE1 rise
        public static int yF1R = 235 * mul + Y3XOFFSET;

        public static int xD2H = 350 * mul + XOFFSET;  // point D2H - DRY2 hold
        public static int yD2H = 235 * mul + Y3XOFFSET;

        public static int xD2R = 305 * mul + XOFFSET;  // point D2R - DRY2 rise
        public static int yD2R = 265 * mul + Y3XOFFSET;

        public static int xD1H = 260 * mul + XOFFSET;  // point D1H - DRY1 hold
        public static int yD1H = 265 * mul + Y3XOFFSET;

        public static Point START = new Point(xSTART, ySTART);
        public static Point END = new Point(xEND, yEND);
        public static Point C2H = new Point(xF3H, yF3H);
        public static Point C2R = new Point(xF3R, yF3R);
        public static Point C1H = new Point(xF3H, yF3H);
        public static Point C1R = new Point(xF3R, yF3R);
        public static Point F6H = new Point(xF3H, yF3H);
        public static Point F6R = new Point(xF3R, yF3R);
        public static Point F5H = new Point(xF3H, yF3H);
        public static Point F5R = new Point(xF3R, yF3R);
        public static Point F4H = new Point(xF3H, yF3H);
        public static Point F4R = new Point(xF3R, yF3R);
        public static Point F3H = new Point(xF3H, yF3H);
        public static Point F3R = new Point(xF3R, yF3R);
        public static Point F2H = new Point(xF2H, yF2H);
        public static Point F2R = new Point(xF2R, yF2R);
        public static Point F1H = new Point(xF1H, yF1H);
        public static Point F1R = new Point(xF1R, yF1R);
        public static Point C2D = new Point(xF2H, yF2H);





        public static Point OPENZ = new Point(xOPEN, yEND);
        public static Point COOLZ = new Point(xCOOL, yEND);
        public static Point PRESSZ = new Point(xPH, yEND);
        public static Point F3HZ = new Point(xF3H, yEND);
        public static Point F3RZ = new Point(xF3R, yEND);
        public static Point F2HZ = new Point(xF2H, yEND);
        public static Point F2RZ = new Point(xF2R, yEND);
        public static Point F1HZ = new Point(xF1H, yEND);
        public static Point F1RZ = new Point(xF1R, yEND);
        public static Point D2HZ = new Point(xD2H, yEND);
        public static Point D2RZ = new Point(xD2R, yEND);

        public static Point[] D2SKIP =
             {
                 D2RZ,
              //   D2R,
              //   D2H,
                 F1R,
                 F1RZ
             };
        public static Point[] F1SKIP =
             {
                 F1R,
                 F1H,
                 F2R,
                 new Point(F2R.X, START.Y),
                 F1R
             };
        public static Point[] F2SKIP =
             {
                 F2RZ,
                 F2R,
                 F2H,
                 F3R,
                 F3RZ
             };
        public static Point[] F3SKIP =
           {
                 F2RZ,
                 F2R,
                 F2H,
                 F3R,
                 F3RZ
             };
        public static Point[] F4SKIP =
           {
                 F2RZ,
                 F2R,
                 F2H,
                 F3R,
                 F3RZ
             };
        public static Point[] F5SKIP =
           {
                 F2RZ,
                 F2R,
                 F2H,
                 F3R,
                 F3RZ
             };
        public static Point[] C1SKIP =
           {
                 F2RZ,
                 F2R,
                 F2H,
                 F3R,
                 F3RZ
             };
        public static Point[] C2SKIP =
           {
                 F2RZ,
                 F2R,
                 F2H,
                 F3R,
                 F3RZ
             };
        public static Point[] PRESSSKIP =
             {
                 PRESSZ,
             //    PRESS,
             //    COOL,
                 COOLZ

             };
        public static Point[] COOLSKIP =
             {
                 COOLZ,
             //    COOL,
             //    OPEN,
                 OPENZ

             };
        public static Point[] contur =
             {
                 START,
                 END,
             //    DOWN,
             //    OPEN,
             //    COOL,
             //    PRESS,
             //    F3H,
             //    F3R,
             //    F2H,
             //    F2R,
             //    F1H,
             //    F1R,
             //    D2H,
             //    D2R,
             //    D1H
             };

        //  Variables for vacuum line drawing
        public static int xstart; // start vacuum line in pixels
        public static int xstop; // end vacuum line in pixels
        public static float secPerDotVL; // seconds perDot in VL calculate 
        public static float gradPerDotVL; // gradus perDot in VL calculate 
        public static float restTimeVL; // rest time vacuum stop in VL calculate
        public static float curTempVL; // current temp in VL calculate
        public static float vacRunTempVL;
        public static float vacStopTempVL;
        public static int vModeVL; // vacuum mode in VL calculate
        public static int xposVL; // x position in VL calculate
        //       DEFINITIONS FOR vac_mode VARIABLE
        public const int VAC_RUN_WAIT_TEMP = 0;   // wait for vacuum run temperature
        public const int VAC_RUN_WAIT_TIME = 1;  // wait for vacuum run  delay time
        public const int VAC_STOP_WAIT_TEMP = 2;   // wait for vacuum stop temperature
        public const int VAC_STOP_WAIT_TIME = 3;   // wait for vacuum stop delay time
        public const int VAC_CLEAR = 4;  // pump NO , ventil YES
        public const int VAC_END = 5; // vacuum no present
        public const int YES = 1;
        public const int NO = 0;

        static int xVacStartSearch = -1;
        static int xVacEndSearch = -1;
        static int xVacStart = -1;
        static int xVacEnd = -1;
        static int tVacStartSearch = -1;
        static int tVacEndSearch = -1;
        static int xStep = -1;
        public static int outInt;
        public static E3xF3Program use = null;
        public static E3xF3Program copyProg;
        public static int errSum = 0;
        List<E3xF3Program> programPool = new List<E3xF3Program>();
        List<string> lineBuffer = new List<string>();
        static int selIndex = 0;
        public static List<string> patternErrors = new List<string>();
        public static string linePattern = "PxxxNaaaaaaaaaaaaaaaaaaaaaaaaAxxBxxxxCxxxDxxExxxxFxxxGxxHxxxxIxxxJxxKxxxxLxxxMxxNxxxxOxxxPxxQxxxxRxxxSxxTxxxxUxxxVxxWxxxxXxxxYxxx#";
        public E3xF3ProgramEditorForm()
        {
            InitializeComponent();
        }
        internal event EventHandler SaveAvailabilityChanged
        {
            add { buttonSave.VisibleChanged += value; }
            remove { buttonSave.VisibleChanged -= value; }
        }

        internal bool CanSaveProgramFile { get { return buttonSave.Visible; } }

        internal void OpenProgramFile()
        {
            FileOpen.PerformClick();
        }

        internal void SaveProgramFile()
        {
            buttonSave.PerformClick();
        }

        void corectDrawParameters()
        {
            int yMax = pb.Size.Height;
            int xMax = pb.Size.Width;
            float pp = (float)(xMax - 20) / 16.0f;
            int xStep = (int)pp;
            pp = (float)(yMax - 20) / 6.0f;
            int yStep = (int)pp;
            xSTART = 10;  // point START
            ySTART = yMax - 10;

            xEND = xSTART + 16 * xStep;  // point END
            yEND = ySTART;

            xDOWN = xEND;  // point DOWN - table is down
            yDOWN = yEND - yStep;

            xOPEN = xEND - xStep;  // point OPEN - table start to open
            yOPEN = yDOWN - 6 * yStep;

            xCOOL = xOPEN - xStep;  // point COOL - cooling
            yCOOL = yOPEN - 2 * yStep;

            xPH = xCOOL - xStep;  // point PH - pressing hold
            yPH = yCOOL;

            xF3H = xPH - xStep;  // point F3H - FIRE3 hold
            yF3H = yCOOL;

            xF3R = xF3H - xStep;  // point F3R - FIRE3 rise
            yF3R = yF3H + 2 * yStep;

            xF2H = xF3R - xStep;  // point F2H - FIRE2 hold
            yF2H = yF3R;

            xF2R = xF2H - xStep;  // point F2R - FIRE2 rise
            yF2R = yF2H + 2 * yStep;

            xF1H = xF2R - xStep;  // point F1H - FIRE1 hold
            yF1H = yF2R;

            xF1R = xF1H - xStep;  // point F1R - FIRE1 rise
            yF1R = yF1H + 2 * yStep;

            xD2H = xF1R - xStep;  // point D2H - DRY2 hold
            yD2H = yF1R;

            xD2R = xD2H - xStep;  // point D2R - DRY2 rise
            yD2R = yD2H + 2 * yStep;

            xD1H = xD2R - xStep;  // point D1H - DRY1 hold
            yD1H = ySTART - yStep;

            START = new Point(xSTART, ySTART);
            END = new Point(xEND, yEND);



            START = new Point(xSTART, ySTART);
            END = new Point(xEND, yEND);
            C2H = new Point(START.X + 15 * xStep, START.Y - 4 * yStep);
            C2R = new Point(START.X + 14 * xStep, START.Y - 5 * yStep);
            C1H = new Point(START.X + 13 * xStep, START.Y - 5 * yStep);
            C1R = new Point(START.X + 12 * xStep, START.Y - 6 * yStep);
            F6H = new Point(START.X + 11 * xStep, START.Y - 6 * yStep);
            F6R = new Point(START.X + 10 * xStep, START.Y - 5 * yStep);
            F5H = new Point(START.X + 9 * xStep, START.Y - 5 * yStep);
            F5R = new Point(START.X + 8 * xStep, START.Y - 4 * yStep);
            F4H = new Point(START.X + 7 * xStep, START.Y - 4 * yStep);
            F4R = new Point(START.X + 6 * xStep, START.Y - 3 * yStep);
            F3H = new Point(START.X + 5 * xStep, START.Y - 3 * yStep);
            F3R = new Point(START.X + 4 * xStep, START.Y - 2 * yStep);
            F2H = new Point(START.X + 3 * xStep, START.Y - 2 * yStep);
            F2R = new Point(START.X + 2 * xStep, START.Y - 1 * yStep);
            F1H = new Point(START.X + 1 * xStep, START.Y - 1 * yStep);
            F1R = new Point(START.X + 0 * xStep, START.Y - 0 * yStep);
            C2D = new Point(START.X + 16 * xStep, START.Y - 4 * yStep);


            OPENZ = new Point(xOPEN, yEND);
            COOLZ = new Point(xCOOL, yEND);
            PRESSZ = new Point(xPH, yEND);
            F3HZ = new Point(xF3H, yEND);
            F3RZ = new Point(xF3R, yEND);
            F2HZ = new Point(xF2H, yEND);
            F2RZ = new Point(xF2R, yEND);
            F1HZ = new Point(xF1H, yEND);
            F1RZ = new Point(xF1R, yEND);
            D2HZ = new Point(xD2H, yEND);
            D2RZ = new Point(xD2R, yEND);
            D2SKIP = new Point[] {
                 D2RZ,
               //  D2R,
               //  D2H,
                 F1R,
                 F1RZ
             };

            F1SKIP = new Point[]
             {
                   F1R,
                 F1H,
                 F2R,
                 new Point(F2R.X, START.Y),
                 F1R
             };
            F2SKIP = new Point[]
             {
                 F2R,
                 F2H,
                 F3R,
                  new Point(F3R.X, START.Y),
                 new Point(F2R.X, START.Y)
             };
            F3SKIP = new Point[]
           {
                 F3R,
                 F3H,
                 F4R,
                  new Point(F4R.X, START.Y),
                 new Point(F3R.X, START.Y)
           };
            F4SKIP = new Point[]
            {
                 F4R,
                 F4H,
                 F5R,
                  new Point(F5R.X, START.Y),
                 new Point(F4R.X, START.Y)
            };
            F5SKIP = new Point[]
       {
                 F5R,
                 F5H,
                 F6R,
                  new Point(F6R.X, START.Y),
                 new Point(F5R.X, START.Y)
       };
            C1SKIP = new Point[]
{
                 C1R,
                 C1H,
                 C2R,
                  new Point(C2R.X, START.Y),
                 new Point(C1R.X, START.Y)
};
            C2SKIP = new Point[]
{
                 C2R,
                 C2H,
                 C2D,
                  new Point(C2D.X, START.Y),
                 new Point(C2R.X, START.Y)
};
            PRESSSKIP = new Point[]
             {
                 PRESSZ,
               //  PRESS,
               //  COOL,
                 COOLZ

             };
            COOLSKIP = new Point[]
             {
                 COOLZ,
               //  COOL,
               //  OPEN,
                 OPENZ

             };
            contur = new Point[]
             {
                 START,
                 F1R,
                 F1H,
                 F2R,
                 F2H,
                 F3R,
                 F3H,
                 F4R,
                 F4H,
                 F5R,
                 F5H,
                 F6R,
                 F6H,
                 C1R,
                 C1H,
                 C2R,
                 C2H,
                 C2D,
                 END

             };



        }
        void makeActiveList(int num)
        {
            this.listBoxSourcePrograms.Items.Clear();
            foreach (E3xF3Program prg in programPool)
            {

                this.listBoxSourcePrograms.Items.Add(prg);


            }

            if (this.listBoxSourcePrograms.Items.Count != 0)
            {
                try
                {
                    this.listBoxSourcePrograms.SelectedIndex = num;
                }
                catch
                {
                    int j = this.listBoxSourcePrograms.Items.Count;
                    this.listBoxSourcePrograms.SelectedIndex = j - 1;
                }
            }
            else
            {
                this.listBoxSourcePrograms.SelectedIndex = -1;
            }


        }
        private void errorProgramCheck(string line, int num)
        {
            int end = line.IndexOf('*');
            int length = end >= 0 ? end : line.Length;
            // The final '#' in the pattern is optional, but all data fields are required.
            if (length < linePattern.Length - 1 || length > linePattern.Length)
            {
                patternErrors.Add("line" + string.Format("{0:D3}", num) + " : " + line);
                return;
            }

            int errSum = 0;
            for (int i = 0; i < length; i++)
            {
                char p = line[i];
                if (linePattern[i] == 'x')
                {
                    if ((p < 0x30) || (p > 0x39)) errSum++;
                    continue;
                }
                if (linePattern[i] == 'a')
                {

                    continue;
                }
                else if (p == linePattern[i]) continue;
                errSum++;

            }
            if (errSum != 0)
            {
                patternErrors.Add("line" + string.Format("{0:D3}", num) + " : " + line);
            }
        }
        int checkAll()
        {
            errSum = 0;
            buttonSave.Visible = false;
            foreach (E3xF3Program pp in programPool)
            {
                pp.checkProgram();
                errSum = errSum + pp.errors.Count;
            }
            if (errSum == 0)
            {
                buttonSave.Visible = true;
            }
            return errSum;
        }
        public static string timeToString(int time)
        {
            return String.Format("{0:D2}:{1:D2}", time / 60, time % 60);
        }
        private void FileOpen_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Read user programs from file :";
            openFileDialog1.Filter = "All Files|*.*";
            String line = null;
            lineBuffer.Clear();
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                String fileName = openFileDialog1.FileName;
                using (StreamReader sr = new StreamReader(fileName, System.Text.Encoding.UTF8))
                {
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (!line.StartsWith("$"))
                        {
                            lineBuffer.Add(line);
                        }
                    }
                }
                if (lineBuffer.Count == 0)
                {
                    MessageBox.Show(this, "This file contains no programs.", "Open Program File",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                patternErrors.Clear();
                int lineNumber = 1;
                foreach (string line1 in lineBuffer)
                {
                    if (line1.StartsWith("$"))
                    {
                        break;
                    }
                    errorProgramCheck(line1, lineNumber);
                    lineNumber++;


                }
                if (patternErrors.Count != 0)
                {
                    using (var errors = new PatterErrorsForm())
                    {
                        errors.ShowDialog(this);
                    }

                    return;
                }
                programPool.Clear();
                foreach (string linex in lineBuffer)
                {
                    E3xF3Program np = new E3xF3Program(linex);
                    programPool.Add(np);
                }
                checkAll();
                makeActiveList(0);
                buttonCopy.Visible = true;
                button1.Visible = false;
                button2.Visible = false;
                button3.Visible = false;
                button4.Visible = true;
                textBoxCopy.Visible = true;
                textBoxErr.Visible = true;
                //cbC1.Visible = true;
                //cbDR1.Visible = true;
                //cbPR.Visible = true;
                cbF1.Visible = true;
                cbF2.Visible = true;
                cbF3.Visible = true;
                cbF4.Visible = true;
                cbF5.Visible = true;
                cbC1.Visible = true;
                cbC2.Visible = true;
                cbMode.Visible = true;
                cbMode.Checked = true;
                textBoxCopy.Clear();
                copyProg = null;
            }


        }
        // ********************************************************************************

        int testVL() // return YES if VL calculate is OK
        {
            curTempVL = curTempVL + gradPerDotVL;
            switch (vModeVL)
            {
                case VAC_RUN_WAIT_TEMP:
                    if (curTempVL >= vacRunTempVL)
                    {
                        vModeVL = VAC_STOP_WAIT_TEMP;
                        xstart = xposVL;

                    }
                    break;
                case VAC_STOP_WAIT_TEMP:
                    if (curTempVL >= vacStopTempVL)
                    {
                        vModeVL = VAC_STOP_WAIT_TIME;
                    }
                    break;
                case VAC_STOP_WAIT_TIME:
                    restTimeVL = restTimeVL - secPerDotVL;
                    if (restTimeVL < 0.0)
                    {
                        xstop = xposVL;
                        vModeVL = VAC_END;
                        return YES;
                    }
                    break;
                case VAC_END:
                    return YES;
            }
            return NO;
        }
        // ********************************************************************************

        void calculateVL() //calculate xstart and xstop for draw vacuum line
        {
            int cTemp;
            float fTemp = (float)0.0;
            return;


        }


        // ********************************************************************************
        // ********************************************************************************
        private void printData(E3xF3Program up)
        {
            if (up.cur_prog_err == true)
            {
                this.button_cur_prog.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_cur_prog.ForeColor = System.Drawing.Color.Black;
            }
            this.button_cur_prog.Text = "prog : " + string.Format("{0:D3}", up.cur_prog);
            if (up.name_err == true)
            {
                this.button_name.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_name.ForeColor = System.Drawing.Color.Black;
            }
            this.button_name.Text = "Name : " + up.nameToString();















            //  *********************************************************************************************************************   F1
            if (up.F1RATE_err == true)
            {
                this.button_F1RATE.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F1RATE.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F1RATE.Text = "F1RATE : " + up.F1RATE;


            if (up.F1TEMP_err == true)
            {
                this.button_F1TEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F1TEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F1TEMP.Text = "F1TEMP : " + up.F1TEMP;


            if (up.F1TIME_err == true)
            {
                this.button_F1TIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F1TIME.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F1TIME.Text = "F1TIME : " + timeToString(up.F1TIME);

            if (up.skipF1) cbF1.Checked = true;
            else cbF1.Checked = false;
            //  *********************************************************************************************************************


            //  *********************************************************************************************************************   F2

            if (up.F2RATE_err == true)
            {
                this.button_F2RATE.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F2RATE.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F2RATE.Text = "F2RATE : " + up.F2RATE;


            if (up.F2TEMP_err == true)
            {
                this.button_F2TEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F2TEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F2TEMP.Text = "F2TEMP : " + up.F2TEMP;


            if (up.F2TIME_err == true)
            {
                this.button_F2TIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F2TIME.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F2TIME.Text = "F2TIME : " + timeToString(up.F2TIME);

            if (up.skipF2) cbF2.Checked = true;
            else cbF2.Checked = false;
            //  *********************************************************************************************************************


            //  *********************************************************************************************************************   F3

            if (up.F3RATE_err == true)
            {
                this.button_F3RATE.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F3RATE.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F3RATE.Text = "F3RATE : " + up.F3RATE;


            if (up.F3TEMP_err == true)
            {
                this.button_F3TEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F3TEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F3TEMP.Text = "F3TEMP : " + up.F3TEMP;


            if (up.F3TIME_err == true)
            {
                this.button_F3TIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F3TIME.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F3TIME.Text = "F3TIME : " + timeToString(up.F3TIME);

            if (up.skipF3) cbF3.Checked = true;
            else cbF3.Checked = false;
            //  *********************************************************************************************************************

            //  *********************************************************************************************************************   F4

            if (up.F4RATE_err == true)
            {
                this.button_F4RATE.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F4RATE.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F4RATE.Text = "F4RATE : " + up.F4RATE;


            if (up.F4TEMP_err == true)
            {
                this.button_F4TEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F4TEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F4TEMP.Text = "F4TEMP : " + up.F4TEMP;


            if (up.F4TIME_err == true)
            {
                this.button_F4TIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F4TIME.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F4TIME.Text = "F4TIME : " + timeToString(up.F4TIME);

            if (up.skipF4) cbF4.Checked = true;
            else cbF4.Checked = false;
            //  *********************************************************************************************************************

            //  *********************************************************************************************************************   F5

            if (up.F5RATE_err == true)
            {
                this.button_F5RATE.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F5RATE.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F5RATE.Text = "F5RATE : " + up.F5RATE;


            if (up.F5TEMP_err == true)
            {
                this.button_F5TEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F5TEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F5TEMP.Text = "F5TEMP : " + up.F5TEMP;


            if (up.F5TIME_err == true)
            {
                this.button_F5TIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F5TIME.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F5TIME.Text = "F5TIME : " + timeToString(up.F5TIME);

            if (up.skipF5) cbF5.Checked = true;
            else cbF5.Checked = false;
            //  *********************************************************************************************************************

            //  *********************************************************************************************************************   F6

            if (up.F6RATE_err == true)
            {
                this.button_F6RATE.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F6RATE.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F6RATE.Text = "F6RATE : " + up.F6RATE;


            if (up.F6TEMP_err == true)
            {
                this.button_F6TEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F6TEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F6TEMP.Text = "F6TEMP : " + up.F6TEMP;


            if (up.F6TIME_err == true)
            {
                this.button_F6TIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_F6TIME.ForeColor = System.Drawing.Color.Black;
            }
            this.button_F6TIME.Text = "F6TIME : " + timeToString(up.F6TIME);


            //  *********************************************************************************************************************


            //  *********************************************************************************************************************   C1

            if (up.COOL1RATE_err == true)
            {
                this.button_C1RATE.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_C1RATE.ForeColor = System.Drawing.Color.Black;
            }
            this.button_C1RATE.Text = "COOL1RATE : " + up.COOL1RATE;


            if (up.COOL1TEMP_err == true)
            {
                this.button_C1TEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_C1TEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_C1TEMP.Text = "COOL1TEMP : " + up.COOL1TEMP;


            if (up.COOL1TIME_err == true)
            {
                this.button_C1TIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_C1TIME.ForeColor = System.Drawing.Color.Black;
            }
            this.button_C1TIME.Text = "COOL1TIME : " + timeToString(up.COOL1TIME);

            if (up.skipCOOL1) cbC1.Checked = true;
            else cbC1.Checked = false;
            //  *********************************************************************************************************************

            //  *********************************************************************************************************************   C2

            if (up.COOL2RATE_err == true)
            {
                this.button_C2RATE.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_C2RATE.ForeColor = System.Drawing.Color.Black;
            }
            this.button_C2RATE.Text = "COOL2RATE : " + up.COOL2RATE;


            if (up.COOL2TEMP_err == true)
            {
                this.button_C2TEMP.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_C2TEMP.ForeColor = System.Drawing.Color.Black;
            }
            this.button_C2TEMP.Text = "COOL2TEMP : " + up.COOL2TEMP;


            if (up.COOL2TIME_err == true)
            {
                this.button_C2TIME.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                this.button_C2TIME.ForeColor = System.Drawing.Color.Black;
            }
            this.button_C2TIME.Text = "COOL2TIME : " + timeToString(up.COOL2TIME);

            if (up.skipCOOL2) cbC2.Checked = true;
            else cbC2.Checked = false;
            //  *********************************************************************************************************************

















            this.textBoxErr.Clear();
            foreach (string s in up.errors)
            {
                textBoxErr.AppendText(s + "\r\n");
            }












            button_cur_prog.Visible = true;
            button_name.Visible = true;
            // button_IDLETEMP.Visible = true;
            // button_ENTRYTEMP.Visible = true;
            // button_PREDRYTIME.Visible = true;
            // button_OPEN.Visible = true;
            // button_CLOSE.Visible = true;
            // button_DR1RATE.Visible = true;
            // button_DR1TEMP.Visible = true;
            // button_DR1TIME.Visible = true;
            button_F1RATE.Visible = true;
            button_F1TEMP.Visible = true;
            button_F1TIME.Visible = true;
            button_F2RATE.Visible = true;
            button_F2TEMP.Visible = true;
            button_F2TIME.Visible = true;
            button_F3RATE.Visible = true;
            button_F3TEMP.Visible = true;
            button_F3TIME.Visible = true;
            button_F4RATE.Visible = true;
            button_F4TEMP.Visible = true;
            button_F4TIME.Visible = true;
            button_F5RATE.Visible = true;
            button_F5TEMP.Visible = true;
            button_F5TIME.Visible = true;
            button_F6RATE.Visible = true;
            button_F6TEMP.Visible = true;
            button_F6TIME.Visible = true;
            button_C1RATE.Visible = true;
            button_C1TEMP.Visible = true;
            button_C1TIME.Visible = true;
            button_C2RATE.Visible = true;
            button_C2TEMP.Visible = true;
            button_C2TIME.Visible = true;
            // button_PRESSTIME.Visible = true;
            // button_COOLTEMP.Visible = true;
            // button_COOLTIME.Visible = true;
            // button_VRTEMP.Visible = true;
            // button_VSTEMP.Visible = true;
            // button_VSTIME.Visible = true;

            textBoxErr.Visible = true;
            pb.Visible = true;
            redraw();
        }
        private void listBoxSourcePrograms_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (!(listBoxSourcePrograms.SelectedItem is E3xF3Program selectedProgram))
            {
                return;
            }

            selIndex = listBoxSourcePrograms.SelectedIndex;
            use = E3xF3Program.clone(selectedProgram);
            printData(use);

        }
        private void noVisualAll()
        {
            button_cur_prog.Visible = false;
            button_name.Visible = false;
            // button_IDLETEMP.Visible = false;
            // button_ENTRYTEMP.Visible = false;
            // button_PREDRYTIME.Visible = false;
            // button_OPEN.Visible = false;
            // button_CLOSE.Visible = false;
            // button_DR1RATE.Visible = false;
            // button_DR1TEMP.Visible = false;
            // button_DR1TIME.Visible = false;
            button_F1RATE.Visible = false;
            button_F1TEMP.Visible = false;
            button_F1TIME.Visible = false;
            button_F2RATE.Visible = false;
            button_F2TEMP.Visible = false;
            button_F2TIME.Visible = false;
            button_F3RATE.Visible = false;
            button_F3TEMP.Visible = false;
            button_F3TIME.Visible = false;
            button_F4RATE.Visible = false;
            button_F4TEMP.Visible = false;
            button_F4TIME.Visible = false;
            button_F5RATE.Visible = false;
            button_F5TEMP.Visible = false;
            button_F5TIME.Visible = false;
            button_F6RATE.Visible = false;
            button_F6TEMP.Visible = false;
            button_F6TIME.Visible = false;
            button_C1RATE.Visible = false;
            button_C1TEMP.Visible = false;
            button_C1TIME.Visible = false;
            button_C2RATE.Visible = false;
            button_C2TEMP.Visible = false;
            button_C2TIME.Visible = false;
            // button_PRESSTIME.Visible = false;
            // button_COOLTEMP.Visible = false;
            // button_COOLTIME.Visible = false;

            // button_VRTEMP.Visible = false;
            // button_VSTEMP.Visible = false;
            // button_VSTIME.Visible = false;
            textBoxErr.Visible = false;
            buttonSave.Visible = false;

            buttonCopy.Visible = false;
            button1.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            button4.Visible = false;
            textBoxCopy.Visible = false;

            textBoxErr.Visible = false;
            // cbC1.Visible = false;
            // cbDR1.Visible = false;
            // cbPR.Visible = false;
            cbF1.Visible = false;
            cbF2.Visible = false;
            cbF3.Visible = false;
            cbF4.Visible = false;
            cbF5.Visible = false;
            cbC1.Visible = false;
            cbC2.Visible = false;
            cbMode.Visible = false;
            pb.Visible = false;

        }

        private void E3xF3ProgramEditorForm_Load(object sender, EventArgs e)
        {
            noVisualAll();
        }
        void restart()
        {
            programPool[selIndex] = use;
            checkAll();
            makeActiveList(selIndex);
        }
        private void button_name_Click(object sender, EventArgs e)
        {
            EditNameForm enf = new EditNameForm();
            enf.ShowDialog();
            restart();
        }

        private void button_IDLETEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  IDLE TEMPERATURE";
            edi.condition = "IDLETEMP < 150 || IDLETEMP > ETEMP-20";
            edi.razred = 4;
            edi.dlim = 150;
            //  edi.ulim = use.ETEMP - 20;
            //  edi.value = use.IDLETEMP;
            edi.ShowDialog();
            //  use.IDLETEMP = outInt;
            restart();
        }

        private void button_cur_prog_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  PROGRAM   NUMBER";
            edi.condition = "PROGRAM NUMBER > 250";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 250;
            edi.value = use.cur_prog;
            edi.ShowDialog();
            use.cur_prog = outInt;
            restart();
        }

        private void button_ENTRYTEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  ENTRY TEMPERATURE";
            edi.condition = "ETEMP < IDLETEMP + 20||ETEMP > DR1TEMP - 20(750)";
            edi.razred = 4;
            //edi.dlim = use.IDLETEMP + 20;

            //edi.value = use.ETEMP;
            edi.ShowDialog();
            //use.ETEMP = outInt;
            restart();
        }

        private void button_PREDRYTIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  PREDRY   TIME";
            edi.condition = "PREDRYTIME < 00:00 || PREDRYTIME > 59:59";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 3599;
            // edi.value = use.PREDRYTIME;
            edi.ShowDialog();
            //use.PREDRYTIME = outInt;
            restart();
        }

        private void button_CLOSE_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  DRY   TIME";
            edi.condition = "DRY TIME < 00:05 || DRY TIME > 59:59";
            edi.razred = 3;
            edi.dlim = 5;
            edi.ulim = 3599;
            //edi.value = use.DR1TIME;
            edi.ShowDialog();
            //use.DR1TIME = outInt;
            restart();
        }

        private void button_OPEN_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  OPEN   TIME";
            edi.condition = "OPEN TIME < 00:05 || OPEN TIME > 59:59";
            edi.razred = 3;
            edi.dlim = 5;
            edi.ulim = 3599;
            //edi.value = use.C2TIME;
            edi.ShowDialog();
            //use.C2TIME = outInt;
            restart();
        }

        private void button_DR1TIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  DRY1   TIME";
            edi.condition = "DRY1 TIME < 00:00 || DRY1 > 59:59";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 3599;
            //edi.value = use.DR2TIME;
            edi.ShowDialog();
            //use.DR2TIME = outInt;
            restart();
        }

        private void button_F1TIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  FIRE1   TIME";
            edi.condition = "00:00 < FIRE1TIME > 08:00";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 480;
            edi.value = use.F1TIME;
            edi.ShowDialog();
            use.F1TIME = outInt;
            restart();
        }

        private void button_F2TIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  FIRE2   TIME";
            edi.condition = "00:00 < FIRE2TIME > 08:00";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 480;
            edi.value = use.F2TIME;
            edi.ShowDialog();
            use.F2TIME = outInt;
            restart();
        }

        private void button_F3TIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  FIRE3   TIME";
            edi.condition = "00:00 < F3RE1TIME > 08:00";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 480;
            edi.value = use.F3TIME;
            edi.ShowDialog();
            use.F3TIME = outInt;
            restart();
        }

        private void button_PRESSTIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  PRESS   TIME";
            edi.condition = "PRESS TIME < 02:00 || PRESS TIME > 59:59";
            edi.razred = 3;
            edi.dlim = 120;
            edi.ulim = 3599;
            //edi.value = use.PTIME;
            edi.ShowDialog();
            //use.PTIME = outInt;
            restart();
        }

        private void button_COOLTIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  COOL   TIME";
            edi.condition = "COOL TIME < 00:00 || COOL TIME > 59:59";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 3599;
            //edi.value = use.C1TIME;
            edi.ShowDialog();
            //use.C1TIME = outInt;
            restart();
        }

        private void button_VSTIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  VAC STOP   TIME";
            edi.condition = "VAC STOP TIME < 00:00 || VAC STOP TIME > 59:59";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 3599;
            // edi.value = use.VSTIME;
            edi.ShowDialog();
            // use.VSTIME = outInt;
            restart();
        }

        private void button_DR1RATE_Click(object sender, EventArgs e)
        {

        }

        private void button_F1RATE_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE1 RATE";
            edi.condition = "2 < FIRE1RATE < 51";
            edi.razred = 2;
            edi.dlim = 2;
            edi.ulim = 50;
            edi.value = use.F1RATE;
            edi.ShowDialog();
            use.F1RATE = outInt;
            restart();
        }

        private void button_F2RATE_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE2 RATE";
            edi.condition = "2 < FIRE2RATE < 51";
            edi.razred = 2;
            edi.dlim = 2;
            edi.ulim = 50;
            edi.value = use.F2RATE;
            edi.ShowDialog();
            use.F2RATE = outInt;
            restart();
        }

        private void button_F3RATE_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE3 RATE";
            edi.condition = "2 < FIRE3RATE < 51";
            edi.razred = 2;
            edi.dlim = 2;
            edi.ulim = 50;
            edi.value = use.F3RATE;
            edi.ShowDialog();
            use.F3RATE = outInt;
            restart();
        }

        private void button_F4RATE_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE4 RATE";
            edi.condition = "2 < FIRE4RATE < 26";
            edi.razred = 2;
            edi.dlim = 2;
            edi.ulim = 25;
            edi.value = use.F4RATE;
            edi.ShowDialog();
            use.F4RATE = outInt;
            restart();
        }

        private void button_F5RATE_Click(object sender, EventArgs e)
        {


        }

        private void button_F6RATE_Click(object sender, EventArgs e)
        {

        }

        private void button_F5RATE_Click_1(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE5 RATE";
            edi.condition = "2 < FIRE5RATE < 26";
            edi.razred = 2;
            edi.dlim = 2;
            edi.ulim = 25;
            edi.value = use.F5RATE;
            edi.ShowDialog();
            use.F5RATE = outInt;
            restart();
        }

        private void button_F6RATE_Click_1(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE6 RATE";
            edi.condition = "2 < FIRE6RATE < 26";
            edi.razred = 2;
            edi.dlim = 2;
            edi.ulim = 25;
            edi.value = use.F6RATE;
            edi.ShowDialog();
            use.F6RATE = outInt;
            restart();

        }

        private void button_DR1TEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  DRY1 TEMPERATURE";
            edi.condition = "DR1TEMP < ETEMP + 20 || DR1TEMP > F1TEMP - 20";
            edi.razred = 4;
            //edi.dlim = use.ETEMP + 20;
            edi.ulim = use.F1TEMP - 20;
            //edi.value = use.DR2TEMP;
            edi.ShowDialog();
            //use.DR2TEMP = outInt;
            restart();
        }

        private void button_F1TEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE1 TEMPERATURE";
            edi.condition = "60 < F1TEMP < F2TEMP - 20";
            edi.razred = 4;
            edi.dlim = 60;
            edi.ulim = use.F2TEMP - 20;
            edi.value = use.F1TEMP;
            edi.ShowDialog();
            use.F1TEMP = outInt;
            restart();
        }

        private void button_F2TEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE2 TEMPERATURE";
            edi.condition = "F1TEMP + 20 < F2TEMP > F3TEMP - 20";
            edi.razred = 4;
            edi.dlim = use.F1TEMP + 20;
            edi.ulim = use.F3TEMP - 20;
            edi.value = use.F2TEMP;
            edi.ShowDialog();
            use.F2TEMP = outInt;
            restart();
        }

        private void button_F3TEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE3 TEMPERATURE";
            edi.condition = "F2TEMP + 20 < F3TEMP > F4TEMP - 20";
            edi.razred = 4;
            edi.dlim = use.F2TEMP + 20;
            edi.ulim = use.F4TEMP - 20;
            edi.value = use.F3TEMP;
            edi.ShowDialog();
            use.F3TEMP = outInt;
            restart();
        }
        private void button_F4TEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE4 TEMPERATURE";
            edi.condition = "F3TEMP + 20 < F3TEMP > F5TEMP - 20";
            edi.razred = 4;
            edi.dlim = use.F3TEMP + 20;
            edi.ulim = use.F5TEMP - 20;
            edi.value = use.F4TEMP;
            edi.ShowDialog();
            use.F4TEMP = outInt;
            restart();
        }
        private void button_F5TEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE5 TEMPERATURE";
            edi.condition = "F4TEMP + 20 < F5TEMP > F6TEMP - 20";
            edi.razred = 4;
            edi.dlim = use.F4TEMP + 20;
            edi.ulim = use.F6TEMP - 20;
            edi.value = use.F5TEMP;
            edi.ShowDialog();
            use.F5TEMP = outInt;
            restart();
        }
        private void button_VRTEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  VAC RUN TEMPERATURE";
            edi.condition = "VRTEMP > 1250";
            edi.razred = 4;
            edi.dlim = 0;
            edi.ulim = 1250;
            // edi.value = use.VRTEMP;
            edi.ShowDialog();
            // use.VRTEMP = outInt;
            restart();
        }
        private void button_F6TEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  FIRE6 TEMPERATURE";
            edi.condition = "F5TEMP + 20 < F6TEMP > 1601";
            edi.razred = 4;
            edi.dlim = use.F5TEMP + 20;
            edi.ulim = 1600;
            edi.value = use.F6TEMP;
            edi.ShowDialog();
            use.F6TEMP = outInt;
            restart();
        }
        private void button_C1TEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  COOL1 TEMPERATURE";
            edi.condition = "F6TEMP - 20 < COOL1TEMP > COOL2TEMP + 20";
            edi.razred = 4;
            edi.dlim = use.COOL2TEMP + 20;
            edi.ulim = use.F6TEMP - 20;
            edi.value = use.COOL1TEMP;
            edi.ShowDialog();
            use.COOL1TEMP = outInt;
            restart();
        }
        private void button_C2TEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  COOL2 TEMPERATURE";
            edi.condition = "COOL1TEMP - 20 < COOL1TEMP > 100";
            edi.razred = 4;
            edi.dlim = 100;
            edi.ulim = use.COOL1TEMP - 20;
            edi.value = use.COOL2TEMP;
            edi.ShowDialog();
            use.COOL2TEMP = outInt;
            restart();
        }
        private void button_VSTEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  VAC STOP TEMPERATURE";
            edi.condition = "VSTEMP > 1250";
            edi.razred = 4;
            edi.dlim = 0;
            edi.ulim = 1250;
            //edi.value = use.VSTEMP;
            edi.ShowDialog();
            //use.VSTEMP = outInt;
            restart();
        }

        private void button_COOLTEMP_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  COOL TEMPERATURE";
            edi.condition = "CTEMP < 300 || CTEMP > 1150  || CTEMP>F3TEMP";
            edi.razred = 4;
            edi.dlim = 300;
            edi.ulim = use.F3TEMP;
            //edi.value = use.C1TEMP;
            edi.ShowDialog();
            //use.C1TEMP = outInt;
            restart();
        }

        private void cbDR1_CheckedChanged(object sender, EventArgs e)
        {

            restart();
        }

        private void cbF1_CheckedChanged(object sender, EventArgs e)
        {
            if (cbF1.Checked) use.skipF1 = true;
            else use.skipF1 = false;
            restart();
        }

        private void cbF2_CheckedChanged(object sender, EventArgs e)
        {
            if (cbF2.Checked) use.skipF2 = true;
            else use.skipF2 = false;
            restart();
        }

        private void cbPR_CheckedChanged(object sender, EventArgs e)
        {

            restart();
        }

        private void cbC1_CheckedChanged(object sender, EventArgs e)
        {

            restart();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Title = " PRESSPRO file save as:";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                String fileName = saveFileDialog1.FileName;
                StreamWriter writer = new StreamWriter(fileName, false, System.Text.Encoding.UTF8);
                using (writer)
                {
                    foreach (E3xF3Program vr in programPool)
                    {
                        writer.WriteLine(vr.getTextLine());
                    }
                }
            }
        }

        private void buttonCopy_Click(object sender, EventArgs e)
        {
            copyProg = E3xF3Program.clone(use);
            textBoxCopy.Clear();
            textBoxCopy.AppendText(copyProg.ToString());
            button1.Visible = true;
            button2.Visible = true;
            button3.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (copyProg == null) return;
            programPool.Insert(selIndex, copyProg);
            checkAll();
            makeActiveList(selIndex);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (copyProg == null) return;
            programPool[selIndex] = copyProg;
            checkAll();
            makeActiveList(selIndex);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (copyProg == null) return;
            int ja = selIndex + 1;
            programPool.Insert(ja, copyProg);
            checkAll();
            makeActiveList(ja);
        }
        void redraw()
        {
            pb.Refresh();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            programPool.RemoveAt(selIndex);
            checkAll();
            makeActiveList(selIndex);
        }
        // ***************************************************************************** */

        private int rise_time_calc(int delta, int rate) // return rise time
        // in seconds
        // delta - temp. interval , rate  gradusi/min
        {
            float qqq;
            qqq = ((float)delta * 60.0f) / ((float)rate);

            return (int)qqq;
        }

        // ***************************************************************************** */
        string time_adjust() // program execution time adjust
        {
            int progtime, base_temp = 25;
            progtime = 0;
            // base_temp = use.ETEMP;
            // progtime = progtime + use.PREDRYTIME;
            // progtime = progtime + use.DR1TIME;

            // if (use.skipDR2 == false)
            // {
            //  progtime = progtime + rise_time_calc(use.DR2TEMP - base_temp, use.DR2RATE);
            // }

            //if (use.skipDR2 == false)
            //{
            //  progtime = progtime + use.DR2TIME;
            //  base_temp = use.DR2TEMP;
            //}

            if (use.skipF1 == false)
            {
                progtime = progtime + rise_time_calc(use.F1TEMP - base_temp, use.F1RATE);
            }

            if (use.skipF1 == false)
            {
                progtime = progtime + use.F1TIME * 60;
                base_temp = use.F1TEMP;
            }

            if (use.skipF2 == false)
            {
                progtime = progtime + rise_time_calc(use.F2TEMP - base_temp, use.F2RATE);
            }


            if (use.skipF2 == false)
            {
                progtime = progtime + use.F2TIME * 60;
                base_temp = use.F2TEMP;
            }
            // ***************************************************************
            if (use.skipF3 == false)
            {
                progtime = progtime + rise_time_calc(use.F3TEMP - base_temp, use.F3RATE);
            }


            if (use.skipF3 == false)
            {
                progtime = progtime + use.F3TIME * 60;
                base_temp = use.F2TEMP;
            }
            // ********************************************8

            // ***************************************************************
            if (use.skipF4 == false)
            {
                progtime = progtime + rise_time_calc(use.F4TEMP - base_temp, use.F4RATE);
            }


            if (use.skipF4 == false)
            {
                progtime = progtime + use.F4TIME * 60;
                base_temp = use.F4TEMP;
            }
            // ********************************************8

            // ***************************************************************
            if (use.skipF5 == false)
            {
                progtime = progtime + rise_time_calc(use.F5TEMP - base_temp, use.F5RATE);
            }


            if (use.skipF5 == false)
            {
                progtime = progtime + use.F5TIME * 60;
                base_temp = use.F5TEMP;
            }
            // ********************************************8

            progtime = progtime + rise_time_calc(use.F6TEMP - base_temp, use.F6RATE);

            progtime = progtime + use.F6TIME;
            base_temp = use.F6TEMP;

            // ***************************************************************
            if (use.skipCOOL1 == false)
            {
                progtime = progtime + rise_time_calc(use.COOL1TEMP - base_temp, use.COOL1RATE);
            }


            if (use.skipCOOL1 == false)
            {
                progtime = progtime + use.COOL1TIME * 60;
                base_temp = use.COOL1TEMP;
            }
            // ********************************************8

            // ***************************************************************
            if (use.skipCOOL2 == false)
            {
                progtime = progtime + rise_time_calc(use.COOL2TEMP - base_temp, use.COOL2RATE);
            }


            if (use.skipCOOL2 == false)
            {
                progtime = progtime + use.COOL2TIME * 60;
                base_temp = use.COOL2TEMP;
            }
            // ********************************************8

            // if (use.skipPress == false) progtime = progtime + use.PTIME + 25;

            //  if (use.skipCool == false)
            //  {
            //    // progtime = progtime + use.C1TIME;
            // }

            //  progtime = progtime + use.C2TIME;
            string l = "";
            int hour, min, sec;
            hour = progtime / 3600;
            sec = progtime % 3600;
            min = sec / 60;
            sec = sec % 60;
            return String.Format("{0:D2}:{1:D2}:{2:D2}", hour, min, sec);


        }

        // ***************************************************************************** */
        // ***************************************************************************** */
        private void pb_Paint(object sender, PaintEventArgs e)
        {
            if (use == null) return;
            //if (cbMode.Checked == true)
            if (true)
            {
                corectDrawParameters();
                Graphics g = e.Graphics;
                if (use.errors.Count != 0) return;
                SolidBrush brush = new SolidBrush(Color.FromArgb(253, 198, 19));
                //   if (use.skipDR2 == true)
                //   {
                //       e.Graphics.FillPolygon(brush, D2SKIP);
                //   }

                if (use.skipF1 == true)
                {
                    e.Graphics.FillPolygon(brush, F1SKIP);
                }
                if (use.skipF2 == true)
                {
                    e.Graphics.FillPolygon(brush, F2SKIP);
                }
                if (use.skipF3 == true)
                {
                    e.Graphics.FillPolygon(brush, F3SKIP);
                }
                if (use.skipF4 == true)
                {
                    e.Graphics.FillPolygon(brush, F4SKIP);
                }
                if (use.skipF5 == true)
                {
                    e.Graphics.FillPolygon(brush, F5SKIP);
                }
                if (use.skipCOOL1 == true)
                {
                    e.Graphics.FillPolygon(brush, C1SKIP);
                }
                if (use.skipCOOL2 == true)
                {
                    e.Graphics.FillPolygon(brush, C2SKIP);
                }
                // if (use.skipCool == true)
                // {
                //    e.Graphics.FillPolygon(brush, COOLSKIP);
                // }
                // if (use.skipPress == true)
                // {
                //    e.Graphics.FillPolygon(brush, PRESSSKIP);
                // }

                //      Pen pp = new Pen(Color.Gray);
                //      pp.Width = 6;
                //      g.DrawLine(pp, use.VRTEMP, 10, use.VSTEMP, 10);
                // Create pen.
                Pen blackPen = new Pen(Color.Black, 3);



                // Draw polygon curve to screen.
                e.Graphics.DrawPolygon(blackPen, contur);

                blackPen.Dispose();
                brush.Dispose();
                //Pen redkPen = new Pen(Color.Red, 6);
                //g.DrawLine(redkPen, PRESS, COOL);
                //redkPen.Dispose();

                Point a = new Point((xPH + xCOOL) / 2 - 5, yPH + 3);
                Point b = new Point((xPH + xCOOL) / 2 + 5, yPH + 3);
                Point c = new Point((xPH + xCOOL) / 2, yPH + 15);
                Point[] redt =
             {
                 a,
                 b,
                 c


             };
                //   SolidBrush brushR = new SolidBrush(Color.Red);
                //   e.Graphics.FillPolygon(brushR, redt);
                //   brushR.Dispose();
                //   calculateVL();
                // Create string to draw.
                String drawString = time_adjust();

                // Create font and brush.
                Font drawFont = new Font("Arial", 12);
                SolidBrush drawBrush = new SolidBrush(Color.Black);

                // Create point for upper-left corner of drawing.
                PointF drawPoint = new PointF(20, 20);

                // Draw string to screen.
                g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                drawBrush.Dispose();
                if (xstart <= 10 || xstop <= 10) return;
                Pen bluePen = new Pen(Color.Blue, 3);
                g.DrawLine(bluePen, xstart, yEND + 10, xstart, yPH - 10);
                g.DrawLine(bluePen, xstop, yEND + 10, xstop, yPH - 10);
                //  drawRectangle(xstart, xstop, yEND + 5, yEND + 10, color_blue, FILL);
                //  drawLine(xstart, xstart, yPH, yEND + 10, color_blue);
                //  drawLine(xstop, xstop, yPH, yEND + 10, color_blue);
                Pen bigPen = new Pen(Color.Blue, 8);
                g.DrawLine(bigPen, xstart, yEND - 10, xstop, yEND - 10);
                bluePen.Dispose();
                bigPen.Dispose();


            }
            else
            {
                Graphics g = e.Graphics;
                return; // true graphics disable
                if (use.errors.Count != 0) return;
                float xSections = 5.0f;
                float ySections = 1.0f;
                //  if (!use.skipDR2)
                //  {
                //     xSections = xSections + 2.0f;
                //     ySections = ySections + 1.0f;
                //  }
                //  if (!use.skipF1)
                //  {
                //     xSections = xSections + 2.0f;
                //     ySections = ySections + 1.0f;
                // }
                if (!use.skipF2)
                {
                    xSections = xSections + 2.0f;
                    ySections = ySections + 1.0f;
                }
                //  if (!use.skipPress)
                //  {
                //    xSections = xSections + 1.0f;
                //  ySections = ySections + 1;
                //  }
                //  if (!use.skipCool)
                //  {
                //     xSections = xSections + 1.0f;
                //  ySections = ySections + 1;
                // }
                int yMax = pb.Size.Height;
                int xMax = pb.Size.Width;
                xStep = (int)((xMax - 10) / xSections);
                int yStep = (int)((yMax - 10) / ySections);

                int x = 5; // draw oredry
                int y = yMax - 5;
                int xEnd = x + xStep;
                int yEnd = y;
                Pen pp = new Pen(Color.Gray);
                pp.Width = 6;
                g.DrawLine(pp, x, y, xEnd, yEnd);
                // Create string to draw.
                String drawString = "PREDRY";

                // Create font and brush.
                Font drawFont = new Font("Arial", 12);
                SolidBrush drawBrush = new SolidBrush(Color.Gray);

                // Create point for upper-left corner of drawing.
                PointF drawPoint = new PointF(x + 10, y - 20);

                // Draw string to screen.
                g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                drawBrush.Dispose();

                pp.Dispose();

                x = xEnd;
                y = yEnd;
                xEnd = x + xStep;
                yEnd = y;
                pp = new Pen(Color.Black);
                pp.Width = 6;
                g.DrawLine(pp, x, y, xEnd, yEnd);
                // Create string to draw.
                drawString = "DRY";

                // Create font and brush.
                drawFont = new Font("Arial", 12);
                drawBrush = new SolidBrush(Color.Black);

                // Create point for upper-left corner of drawing.
                drawPoint = new PointF(x + 10, y - 20);

                // Draw string to screen.
                g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                drawBrush.Dispose();
                pp.Dispose();


                xVacStartSearch = xEnd;
                xVacEndSearch = -1;
                xVacStart = -1;
                xVacEnd = -1;
                //tVacStartSearch = use.ETEMP;
                tVacEndSearch = use.F1TEMP;
                /*
                if (!use.skipDR2)
                {
                    x = xEnd; // dry2 rise
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y - yStep;
                    pp = new Pen(Color.Cyan);
                    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);
                    //     pp.Dispose();

                    x = xEnd; // dry2 hold
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y;
                    //    pp = new Pen(Color.Cyan);
                    //    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);

                    xVacStartSearch = xEnd;
                    //tVacStartSearch = use.DR2TEMP;


                    // Create string to draw.
                    drawString = "DRY1";

                    // Create font and brush.
                    drawFont = new Font("Arial", 12);
                    drawBrush = new SolidBrush(Color.Cyan);

                    // Create point for upper-left corner of drawing.
                    drawPoint = new PointF(x + 10, y - 20);

                    // Draw string to screen.
                    g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                    drawBrush.Dispose();
                    pp.Dispose();
                }
                */
                if (!use.skipF1)
                {
                    x = xEnd; // fire1 rise
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y - yStep;
                    pp = new Pen(Color.LightPink);
                    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);
                    //     pp.Dispose();

                    x = xEnd; // fire1 hold
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y;
                    //    pp = new Pen(Color.Cyan);
                    //    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);

                    //       xVacStartSearch = xEnd;
                    //       tVacStartSearch = use.upi.fire1Temp;
                    // Create string to draw.
                    drawString = "FIRE1";

                    // Create font and brush.
                    drawFont = new Font("Arial", 12);
                    drawBrush = new SolidBrush(Color.LightPink);

                    // Create point for upper-left corner of drawing.
                    drawPoint = new PointF(x + 10, y - 20);

                    // Draw string to screen.
                    g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                    drawBrush.Dispose();
                    pp.Dispose();
                }
                if (!use.skipF2)
                {
                    x = xEnd; // fire2 rise
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y - yStep;
                    pp = new Pen(Color.Green);
                    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);
                    //     pp.Dispose();

                    x = xEnd; // fire1 hold
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y;
                    //    pp = new Pen(Color.Cyan);
                    //    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);

                    //       xVacStartSearch = xEnd;
                    //       tVacStartSearch = use.upi.fire1Temp;
                    // Create string to draw.
                    drawString = "FIRE2";

                    // Create font and brush.
                    drawFont = new Font("Arial", 12);
                    drawBrush = new SolidBrush(Color.Green);

                    // Create point for upper-left corner of drawing.
                    drawPoint = new PointF(x + 10, y - 20);

                    // Draw string to screen.
                    g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                    drawBrush.Dispose();
                    pp.Dispose();
                }
                x = xEnd; // fire3 rise
                y = yEnd;
                xEnd = x + xStep;
                yEnd = y - yStep;
                pp = new Pen(Color.Red);
                pp.Width = 6;
                g.DrawLine(pp, x, y, xEnd, yEnd);
                //     pp.Dispose();

                x = xEnd; // fire2 hold
                y = yEnd;
                xEnd = x + xStep;
                yEnd = y;
                //    pp = new Pen(Color.Cyan);
                //    pp.Width = 6;
                g.DrawLine(pp, x, y, xEnd, yEnd);

                xVacEndSearch = xEnd;


                // Create string to draw.
                drawString = "FIRE3";

                // Create font and brush.
                drawFont = new Font("Arial", 12);
                drawBrush = new SolidBrush(Color.Red);

                // Create point for upper-left corner of drawing.
                drawPoint = new PointF(x + 10, y + 10);

                // Draw string to screen.
                g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                drawBrush.Dispose();
                pp.Dispose();
                /*
                if (!use.skipPress)
                {


                    x = xEnd; // press hold
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y;
                    pp = new Pen(Color.RoyalBlue);
                    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);
                    xVacEndSearch = xEnd;
                    // Create string to draw.
                    drawString = "PRESS";

                    // Create font and brush.
                    drawFont = new Font("Arial", 12);
                    drawBrush = new SolidBrush(Color.RoyalBlue);

                    // Create point for upper-left corner of drawing.
                    drawPoint = new PointF(x + 10, y + 10);

                    // Draw string to screen.
                    g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                    drawBrush.Dispose();
                    pp.Dispose();
                }
                */
                /*
                if (!use.skipCool)
                {
                    x = xEnd; // cool1 fall
                    y = yEnd;
                    xEnd = x + xStep;
                    yEnd = y + (int)(yStep * 0.5f);
                    pp = new Pen(Color.Purple);
                    pp.Width = 6;
                    g.DrawLine(pp, x, y, xEnd, yEnd);
                    // Create string to draw.
                    drawString = "COOL";

                    // Create font and brush.
                    drawFont = new Font("Arial", 12);
                    drawBrush = new SolidBrush(Color.Purple);

                    // Create point for upper-left corner of drawing.
                    drawPoint = new PointF(x + 25, y - 5);

                    // Draw string to screen.
                    g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                    drawBrush.Dispose();
                    pp.Dispose();


                }
                */
                x = xEnd; // open
                y = yEnd;
                xEnd = x + xStep;
                yEnd = yMax - 5;
                pp = new Pen(Color.LightGreen);
                pp.Width = 6;
                g.DrawLine(pp, x, y, xEnd, yEnd);
                // Create string to draw.
                drawString = "OPEN";

                // Create font and brush.
                drawFont = new Font("Arial", 12);
                drawBrush = new SolidBrush(Color.LightGreen);

                // Create point for upper-left corner of drawing.
                drawPoint = new PointF(x + 20, y - 5);

                // Draw string to screen.
                g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                drawBrush.Dispose();
                pp.Dispose();

                // Create string to draw.
                String drawString1 = time_adjust();

                // Create font and brush.
                Font drawFont1 = new Font("Arial", 12);
                SolidBrush drawBrush1 = new SolidBrush(Color.Black);

                // Create point for upper-left corner of drawing.
                PointF drawPoint1 = new PointF(20, 20);

                // Draw string to screen.
                g.DrawString(drawString1, drawFont1, drawBrush1, drawPoint1);
                drawBrush1.Dispose();


                //  draw vacuum line here
                /*
                if (!use.skipPress)
                {
                    xVacEnd = xVacEndSearch;
                    xVacStart = xVacStartSearch;
                }
             
                else
                {
                    //   xVacEnd = xVacEndSearch;
                    //   xVacStart = xVacStartSearch;
                    makeVacuum();

                }
                */

                //drawVacLine(g);

            }
        }

        private void cbMode_CheckedChanged(object sender, EventArgs e)
        {
            printData(use);
        }
        void drawVacLine(Graphics g)  // draw vac line from xVacStart to xVacEnd
        {
            if (xVacStart < 0 || xVacEnd < 0) return;
            int yMax = pb.Size.Height;
            Pen pp = new Pen(Color.Black);
            pp.Width = 2;
            g.DrawLine(pp, xVacStart, 5, xVacStart, yMax - 5);
            g.DrawLine(pp, xVacEnd, 5, xVacEnd, yMax - 5);
            pp.Width = 8;
            g.DrawLine(pp, xVacStart, yMax - 15, xVacEnd, yMax - 15);
            pp.Dispose();
            /*
            string drawString = tVacStartSearch.ToString();

            // Create font and brush.
            Font drawFont = new Font("Arial", 12);
            SolidBrush drawBrush = new SolidBrush(Color.Black);

            // Create point for upper-left corner of drawing.
            PointF drawPoint = new PointF(20, 20);

            // Draw string to screen.
            g.DrawString(drawString, drawFont, drawBrush, drawPoint);
            drawBrush.Dispose();
             */
            // pp.Dispose();

        }
        static int vacMode;
        static int xCur;
        static float tCur;
        static float clock;
        static float clockLimit;
        void rise(int startT, int endT, int rate)
        {
            int j;
            float time = ((float)endT - (float)startT) / ((float)rate / 60.0f);
            float deltaTime = time / xStep;
            float deltaTemp = ((float)endT - (float)startT) / xStep;
            for (j = 0; j < xStep; j++)
            {
                tCur = tCur + deltaTemp;
                xCur++;
                clock = clock + deltaTime;
                vacControl();
            }
        }
        void hold(int startT, int timeT)
        {
            int j;
            float time = (float)timeT;
            float deltaTime = time / xStep;
            for (j = 0; j < xStep; j++)
            {
                tCur = startT;
                xCur++;
                clock = clock + deltaTime;
                vacControl();
            }
        }
        void vacControl()
        {

        }
        void makeVacuum()
        {

        }

        private void button_C1RATE_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  COOL1 RATE";
            edi.condition = "2 < COOL1RATE < 51";
            edi.razred = 2;
            edi.dlim = 2;
            edi.ulim = 50;
            edi.value = use.COOL1RATE;
            edi.ShowDialog();
            use.COOL1RATE = outInt;
            restart();
        }

        private void button_C2RATE_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.Text = "EDIT  COOL2 RATE";
            edi.condition = "2 < COOL2RATE < 16";
            edi.razred = 2;
            edi.dlim = 2;
            edi.ulim = 15;
            edi.value = use.COOL2RATE;
            edi.ShowDialog();
            use.COOL2RATE = outInt;
            restart();
        }

        private void button_F4TIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  FIRE4   TIME";
            edi.condition = "00:00 < F4TIME > 08:00";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 480;
            edi.value = use.F4TIME;
            edi.ShowDialog();
            use.F4TIME = outInt;
            restart();
        }

        private void button_F5TIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  FIRE5   TIME";
            edi.condition = "00:00 < F5TIME > 08:00";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 480;
            edi.value = use.F5TIME;
            edi.ShowDialog();
            use.F5TIME = outInt;
            restart();
        }

        private void button_F6TIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  FIRE6   TIME";
            edi.condition = "00:00 < F3RE6TIME > 08:00";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 480;
            edi.value = use.F6TIME;
            edi.ShowDialog();
            use.F6TIME = outInt;
            restart();
        }

        private void button_C1TIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  COOL1   TIME";
            edi.condition = "00:00 < COOL1TIME > 08:00";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 480;
            edi.value = use.COOL1TIME;
            edi.ShowDialog();
            use.COOL1TIME = outInt;
            restart();
        }

        private void button_C2TIME_Click(object sender, EventArgs e)
        {
            EditInt edi = new EditInt();
            edi.time = true;
            edi.Text = "EDIT  COOL2   TIME";
            edi.condition = "00:00 < COOL2TIME > 08:00";
            edi.razred = 3;
            edi.dlim = 0;
            edi.ulim = 480;
            edi.value = use.COOL2TIME;
            edi.ShowDialog();
            use.COOL2TIME = outInt;
            restart();
        }

        private void cbF3_CheckedChanged(object sender, EventArgs e)
        {
            if (cbF3.Checked) use.skipF3 = true;
            else use.skipF3 = false;
            restart();
        }

        private void cbF4_CheckedChanged(object sender, EventArgs e)
        {
            if (cbF4.Checked) use.skipF4 = true;
            else use.skipF4 = false;
            restart();

        }

        private void cbF5_CheckedChanged(object sender, EventArgs e)
        {
            if (cbF5.Checked) use.skipF5 = true;
            else use.skipF5 = false;
            restart();
        }

        private void cbC1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (cbC1.Checked) use.skipCOOL1 = true;
            else use.skipCOOL1 = false;
            restart();
        }

        private void cbC2_CheckedChanged(object sender, EventArgs e)
        {
            if (cbC2.Checked) use.skipCOOL2 = true;
            else use.skipCOOL2 = false;
            restart();
        }

        private void pb_Click(object sender, EventArgs e)
        {

        }
    }

}


