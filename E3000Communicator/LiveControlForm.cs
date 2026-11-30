using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace E3000Communicator
{
    public partial class LiveControlForm : Form
    {
        public int curProg = 999;
        public int curProgStatus = 1000;
        public bool isPosValid = true;
        int tablePosition = 0;
        public static int dryTemp = 0;
        public static int dryTime = 0;
        public static int dryTimeTrue = 0;
        public static int idleTemp = 0;
        public static int predryTime = 0;
        public static int fireRate = 0;
        public static int fireTemp = 0;
        public static int fireTime = 0;
        public static int cool1Time = 0;
        public static int cool2Time = 0;
        public static int vacRunTime = 0;
        public static int vacRunTemp = 0;
        public static int vacStopTime = 0;
        public static int vacStopTemp = 0;
        public static bool viewTrueTemp = false;
        public static int oldCheckSum = 99999;
        public static int newCheckSum=100000;
        public static int percent;
        public static int str2hex(string sa, int index)
        {
            
            return Convert.ToInt32(sa.Substring(index,2),16);
            
        }
        public int str3hex(string sa, int index)
        {

            return Convert.ToInt32(sa.Substring(index, 3), 16);

        }
        public int str4hex(string sa, int index)
        {

            return Convert.ToInt32(sa.Substring(index, 4), 16);

        }
        public string prTime(int t)
        {
            int hour, min,time;
            string z="";
            time = t;
            if (time > 3600)
            {
                z=string.Format("{0:D1}:",time/3600);
                time = time % 3600;
            }
            hour = time / 60;
            min = time % 60;
            return z+string.Format("{0:D2}:{1:D2}", hour, min);
        }
        public void processProgramData(string sa)
        {

            if (sa[0] != 'J'||sa.Length!=56) return;
            textBox1ProgramData.Clear();
            curProg = str2hex(sa, 1);
            textBox1ProgramData.AppendText("CurProg=" + curProg.ToString() + "   PrgName=" + sa.Substring(3, 8) + "|\r\n");
            dryTemp = str3hex(sa, 14);
            dryTime = str3hex(sa, 20);
            idleTemp = str3hex(sa, 11);
            predryTime = str3hex(sa, 17);
            textBox1ProgramData.AppendText("IdleTemp=" + idleTemp.ToString()  + "\r\n");
            textBox1ProgramData.AppendText("DryTemp=" + dryTemp.ToString() + "  PreDryTime=" + prTime(predryTime) + " DryTime=" + prTime(dryTime) + "\r\n");
            fireRate = str2hex(sa, 23);
            fireTemp = str3hex(sa, 25);
            fireTime = str3hex(sa, 28);
            textBox1ProgramData.AppendText("RiseRate=" + fireRate.ToString() + "  FireTemp=" + fireTemp.ToString() + " FireTime=" + prTime(fireTime) + "\r\n");
            cool1Time = str3hex(sa, 31);
            cool2Time = str3hex(sa, 34);
            textBox1ProgramData.AppendText("Cool1Time=" + prTime(cool1Time) + "  Cool2Time=" + prTime(cool2Time)  + "\r\n");
            vacRunTime = str3hex(sa, 43);
            vacRunTemp = str3hex(sa, 40);
            textBox1ProgramData.AppendText("VacRunTemp=" + vacRunTemp.ToString() + "  VacRunTime=" + prTime(vacRunTime) + "\r\n");
            vacStopTime = str3hex(sa, 49);
            vacStopTemp = str3hex(sa, 46);
            textBox1ProgramData.AppendText("VacStopTemp=" + vacStopTemp.ToString() + "  VacStopTime=" + prTime(vacStopTime) + "\r\n");
            newCheckSum = str4hex(sa, 52);
            pictureBoxGrafic.Refresh();
            richTextBoxParam.Clear();
            labelPredry.ForeColor = Color.LightSlateGray;
            labelPredry.BackColor = Color.White;
            labelPredry.Text = "PreDryTemp=" + dryTemp.ToString() + " PreDryTime=" + prTime(predryTime)+" -> predrying";
            labelDry.ForeColor = Color.Black;
            labelDry.BackColor = Color.White;
            labelDry.Text = "DryTemp=" + dryTemp.ToString() + " DryTime=" + prTime(dryTime)+" ->closing";
            labelRising.ForeColor = Color.Orange;
            labelRising.BackColor = Color.White;
            labelRising.Text = "RiseRate=" + fireRate.ToString() + " C/min to  FireTemp=" + fireTemp.ToString() + " ->rising to FireTemp";
            labelFiring.ForeColor = Color.Red;
            labelFiring.BackColor = Color.White;
            labelFiring.Text = "FireTemp=" + fireTemp.ToString() + " FireTime=" + prTime(fireTime)+" ->firing";
            labelCool1.ForeColor = Color.LightGreen;
            labelCool1.BackColor = Color.White;
            labelCool1.Text = "Cool1Time=" + prTime(cool1Time) + " -> cooling";
            labelOpen.ForeColor = Color.Green;
            labelOpen.BackColor = Color.White;
            labelOpen.Text = "Cool2Time=" + prTime(cool2Time) + " -> opening";
            labelVacStart.ForeColor = Color.Blue;
            labelVacStart.BackColor = Color.White;
            labelVacStart.Text = "VacRunTemp=" + vacRunTemp.ToString() + "  VacRunTime=" + prTime(vacRunTime) + " -> start Vacuum";
            labelVacStop.ForeColor = Color.Blue;
            labelVacStop.BackColor = Color.White;
            labelVacStop.Text = "VacStopTemp=" + vacStopTemp.ToString() + "  VacStopTime=" + prTime(vacStopTime) + " -> stop Vacuum";
           

           
        }
        void butonsControl(int mode)
        {
            int q = mode % 16;
            buttonGetData.Visible = false;
            textBoxLiveControl.Visible = false;
            if (q == 0)
            {
                buttonUp.Visible = true;
                buttonDown.Visible = true;
                buttonStart.Visible = true;
                buttonStop.Visible = true;
                butonProgramSet.Visible = true;
                textBoxProgramNumber.Visible = true;
                labelProgramSet.Visible = true;
            }
            else
            {
                buttonUp.Visible = false;
                buttonDown.Visible = false;
                buttonStart.Visible = false;
                buttonStop.Visible = true;
                butonProgramSet.Visible = false;
                textBoxProgramNumber.Visible = false;
                labelProgramSet.Visible = false;
            }
        }
        public void processStatus(string sa)
        {

            if (sa[0] != 'I' || sa.Length != 32) return;
            int curTemp = str3hex(sa, 18);
            if (viewTrueTemp)
            {
                curTemp = str3hex(sa, 21);
            }
            textBoxTemp.Clear();
            textBoxTemp.AppendText(string.Format("{0:D4}",curTemp));
            int curVac = str2hex(sa, 9);
            textBoxVac.Clear();
            textBoxVac.AppendText(string.Format("{0:D3}", curVac));
            int fullTimer = str4hex(sa, 24);
            newCheckSum = str4hex(sa, 28);
            int timer = fullTimer-str4hex(sa, 14);
            textBoxProgramTimer.Clear();
            percent = (int)(((float)timer * 100.0f) / ((float)fullTimer));
            textBoxProgramTimer.AppendText(prTime(timer) + " " + prTime(fullTimer)+" "+string.Format("{0:D3}%",percent));
            int modeA = str2hex(sa, 3);
            byte stageMode = (byte)modeA;
            if ((stageMode & 128)>0 )
            {
                pictureBoxSensorUp.BackColor = Color.LightGreen;
            }
            else
            {
                pictureBoxSensorUp.BackColor = Color.White;
            }
            if ((stageMode & 64) > 0)
            {
                pictureBoxSensorDown.BackColor = Color.LightGreen;
            }
            else
            {
                pictureBoxSensorDown.BackColor = Color.White;
            }
            if ((stageMode & 32) > 0)
            {
                pictureBoxSensorDry.BackColor = Color.LightGreen;
            }
            else
            {
                pictureBoxSensorDry.BackColor = Color.White;
            }
            
            if ((stageMode & 16) > 0)
            {
                isPosValid = true;
            }
            else
            {
                isPosValid = false;
            }
            tablePosition = str2hex(sa, 7);
            if (isPosValid)
            {
                textBoxPosition.Clear();
                textBoxPosition.AppendText(string.Format("{0:D4}",tablePosition));
            }
            else
            {
                textBoxPosition.Clear();
                textBoxPosition.AppendText("xxxx");
            }
            byte vacMode = (byte)str2hex(sa, 5);
            if ((vacMode & 128) > 0)
            {
                pictureBoxVent.BackColor = Color.LightGreen;
            }
            else
            {
                pictureBoxVent.BackColor = Color.White;
            }
            if ((vacMode & 64) > 0)
            {
                pictureBoxPump.BackColor = Color.LightGreen;
            }
            else
            {
                pictureBoxPump.BackColor = Color.White;
            }
            if ((vacMode & 32) > 0)
            {
                pictureBoxAutoCal.BackColor = Color.LightGreen;
            }
            else
            {
                pictureBoxAutoCal.BackColor = Color.White;
            }
            if ((vacMode & 16) > 0)
            {
                pictureBoxReady.BackColor = Color.LightGreen;
            }
            else
            {
                pictureBoxReady.BackColor = Color.Red;
            }
            curProgStatus = str2hex(sa, 1);
            pictureBoxPosition.Refresh();
            int sm = (int)stageMode;
            sm = sm % 16;
            string q = "";
            if (sm == 0)
            {
                q = "StandBy";
            }
            else if (sm == 1)
            {
                q = "MoveDown";
            }
            else if (sm == 2)
            {
                q = "MoveUp";
            }
            else if (sm == 4)
            {
                q = "PreDry";
            }
            else if (sm == 5)
            {
                q = "Close";
            }
            else if (sm == 10)
            {
                q = "Rise";
            }
            else if (sm == 11)
            {
                q = "Hold";
            }
            else if (sm == 13)
            {
                q = "Cool";
            }
            else if (sm == 14)
            {
                q = "Open";
            }
            else 
            {
                q = "unknown";
            }
            textBoxMode.Clear();
            textBoxMode.AppendText(q);
            int curStageTimer = str3hex(sa, 11);
            textBoxModeTimer.Clear();
            textBoxModeTimer.AppendText(prTime(curStageTimer));
            sm = (int)vacMode;
            sm = sm % 16;
            if (sm == 0)
            {
                q = "VacRunWaitTemp";
            }
            else if (sm == 1)
            {
                q = "VacRunWaitTime";
            }
            else if (sm == 2)
            {
                q = "VacStopWaitTemp";
            }
            else if (sm == 3)
            {
                q = "VacStopWaitTime";
            }
            else if (sm == 4)
            {
                q = "VacClear";
            }
            else if (sm == 5)
            {
                q = "NoVac";
            }
            else
            {
                q = "unknown";
            }
            textBoxVacuumMode.Clear();
            textBoxVacuumMode.AppendText(q);
            butonsControl(modeA);
            pictureBoxRunBar.Refresh();
            pictureBoxGrafic.Refresh();
            /*
            textBox1ProgramData.Clear();
            curProg = str2hex(sa, 1);
            textBox1ProgramData.AppendText("CurProg=" + curProg.ToString() + "   PrgName=" + sa.Substring(3, 8) + "|\r\n");
            int dryTemp = str3hex(sa, 14);
            int dryTime = str3hex(sa, 20);
            int idleTemp = str3hex(sa, 11);
            int predryTime = str3hex(sa, 17);
            textBox1ProgramData.AppendText("IdleTemp=" + idleTemp.ToString() + "\r\n");
            textBox1ProgramData.AppendText("DryTemp=" + dryTemp.ToString() + "  PreDryTime=" + prTime(predryTime) + " DryTime=" + prTime(dryTime) + "\r\n");
            int fireRate = str2hex(sa, 23);
            int fireTemp = str3hex(sa, 25);
            int fireTime = str3hex(sa, 28);
            textBox1ProgramData.AppendText("RiseRate=" + fireRate.ToString() + "  FireTemp=" + fireTemp.ToString() + " FireTime=" + prTime(fireTime) + "\r\n");
            int cool1Time = str3hex(sa, 31);
            int cool2Time = str3hex(sa, 34);
            textBox1ProgramData.AppendText("Cool1Time=" + prTime(cool1Time) + "  Cool2Time=" + prTime(cool2Time) + "\r\n");
            int vacRunTime = str3hex(sa, 43);
            int vacRunTemp = str3hex(sa, 40);
            textBox1ProgramData.AppendText("VacRunTemp=" + vacRunTemp.ToString() + "  VacRunTime=" + prTime(vacRunTime) + "\r\n");
            int vacStopTime = str3hex(sa, 49);
            int vacStopTemp = str3hex(sa, 46);
            textBox1ProgramData.AppendText("VacStopTemp=" + vacStopTemp.ToString() + "  VacStopTime=" + prTime(vacStopTime) + "\r\n");
             */
        }
        public LiveControlForm()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
           // SerialPortTest.SerialPortTest.myPort.WriteLine("");
            String sa = null;
            SerialPortTest.SerialPortTest.clearRxBuffer();
            while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
            SerialPortTest.SerialPortTest.myPort.WriteLine("$I*");
            sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(300);
            if (sa != null)
            {
                //textBoxLiveControl.AppendText(sa + "LEN=" + sa.Length.ToString() + "\r\n");
                // processProgramData(sa);
                processStatus(sa);
                if (curProg != curProgStatus||oldCheckSum!=newCheckSum)
                {
                    //textBoxLiveControl.AppendText(curProg.ToString()+"   "+curProgStatus.ToString());
                    SerialPortTest.SerialPortTest.clearRxBuffer();
                    while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
                    SerialPortTest.SerialPortTest.myPort.WriteLine("$J*");
                    sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(300);
                    if (sa != null)
                    {
                        //textBoxLiveControl.AppendText(sa + "LEN=" + sa.Length.ToString() + "\r\n");
                        processProgramData(sa);
                        oldCheckSum = newCheckSum;
                    }
                }
                

            }
        }

        private void LiveControlForm_Load(object sender, EventArgs e)
        {
            String sa = null;
            this.Text = "Ceramicmaster E20 live control via USB serial port " + E1000CommunicatorData.port;
            SerialPortTest.SerialPortTest.clearRxBuffer();
            while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
            SerialPortTest.SerialPortTest.myPort.WriteLine("$J*");
            sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(300);
            if (sa != null)
            {
                //textBoxLiveControl.AppendText(sa + "LEN=" + sa.Length.ToString() + "\r\n");
                 processProgramData(sa);
                 oldCheckSum = newCheckSum;
               // processStatus(sa);
            }
            timer1.Enabled = true;
            timer1.Start();

        }

        private void LiveControlForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            timer1.Stop();
        }

        private void buttonUp_Click(object sender, EventArgs e)
        {
            String sa = null;
            SerialPortTest.SerialPortTest.clearRxBuffer();
            while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
            SerialPortTest.SerialPortTest.myPort.WriteLine("$E*");
            sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(100);
        }

        private void buttonDown_Click(object sender, EventArgs e)
        {
            String sa = null;
            SerialPortTest.SerialPortTest.clearRxBuffer();
            while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
            SerialPortTest.SerialPortTest.myPort.WriteLine("$F*");
            sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(100);

        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            String sa = null;
            SerialPortTest.SerialPortTest.clearRxBuffer();
            while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
            SerialPortTest.SerialPortTest.myPort.WriteLine("$G*");
            sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(100);
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            String sa = null;
            SerialPortTest.SerialPortTest.clearRxBuffer();
            while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
            SerialPortTest.SerialPortTest.myPort.WriteLine("$H*");
            sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(100);
        }

        private void buttonGetData_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            return;
            String sa = null;
            SerialPortTest.SerialPortTest.clearRxBuffer();
            while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
            SerialPortTest.SerialPortTest.myPort.WriteLine("$I*");
            sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(300);
            if (sa != null)
            {
                //textBoxLiveControl.AppendText(sa + "LEN="+sa.Length.ToString()+"\r\n");
               // processProgramData(sa);
                processStatus(sa);
              
            }
        }

        private void textBoxVac_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelPump_Click(object sender, EventArgs e)
        {

        }

        private void labelVacMode_Click(object sender, EventArgs e)
        {

        }

        private void pictureBoxPosition_Paint(object sender, PaintEventArgs e)
        {
            if (isPosValid)
            {
                Graphics g = e.Graphics;
                int xSize = pictureBoxPosition.Size.Width;
                int ySize = pictureBoxPosition.Size.Height - xSize;
                float ySizeF = (float)ySize;
                int yy = (int)((ySizeF / 100.0f) * (100 - tablePosition));
                Brush bb = new SolidBrush(Color.Red);
                g.FillRectangle(bb, 0, yy, xSize, xSize);
                bb.Dispose();
            }
        }
      
        int programTime()
        {
            int pTime=0;
            pTime = predryTime+fireTime+cool1Time;
            if (dryTime < 10) pTime = pTime + 10;
            else pTime = pTime + dryTime;
            if (cool2Time < 7) pTime = pTime + 7;
            else pTime = pTime + cool2Time;
            float riseTime = ((fireTemp - dryTemp) * 60.0f) / fireRate;
            pTime = pTime + (int)riseTime;
            return pTime;
        }
        int vacStartTime()  
        {
            int pTime = 0;
            int temp;
            float riseTime;
            int preCool1Time;
            if (vacRunTemp > fireTemp) return 0;
            if (vacRunTemp < dryTemp)
            {
                temp = predryTime+dryTimeTrue;
            }
            else
            {
                riseTime = ((vacRunTemp - dryTemp) * 60.0f) / fireRate;
                temp = predryTime + dryTimeTrue + (int)riseTime;
            }
            temp = temp + vacRunTime;
            preCool1Time = predryTime + dryTimeTrue + (int)(((fireTemp - dryTemp) * 60.0f) / fireRate) + fireTime;
            if (temp > preCool1Time) return 0;
            return temp;
                    
        }
        int vacEndTime()
        {
            int pTime = 0;
            int temp;
            float riseTime;
            int preCool1Time = predryTime + dryTimeTrue + (int)(((fireTemp - dryTemp) * 60.0f) / fireRate) + fireTime; 
            if (vacStopTemp > fireTemp) return preCool1Time;
            if (vacStopTemp < dryTemp)
            {
                temp = predryTime + dryTimeTrue;
            }
            else
            {
                riseTime = ((vacStopTemp - dryTemp) * 60.0f) / fireRate;
                temp = predryTime + dryTimeTrue + (int)riseTime;
            }
            temp = temp + vacStopTime;
            if (temp > preCool1Time) return preCool1Time;
            return temp;

        }
        private void pictureBoxGrafic_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int fTime = programTime();
            int yMax = pictureBoxGrafic.Size.Height;
            int xMax = pictureBoxGrafic.Size.Width;
            int yFireTemp =(int) (yMax * 0.02f);
            int yDryTemp = (int)(yMax * 0.92f);
            int yCoolTemp = (int)(yMax * 0.10f);
            int xStart = (int)(xMax * 0.01f);
            int xEnd = (int)(xMax * 0.99f);
            float xK = ((float)(xEnd - xStart)) / fTime;
            int xPreDry = (int)(predryTime*xK)+xStart;
            dryTimeTrue = dryTime;
            if (dryTimeTrue < 10) dryTimeTrue = 10;
            int xDry = (int)(dryTimeTrue * xK) + xPreDry;
            int riseTime =(int) (((fireTemp - dryTemp) * 60.0f) / fireRate);
            int xFire = (int)(riseTime * xK) + xDry;
            int xFireEnd = (int)(fireTime * xK) + xFire;
            int xCool1 = (int)(cool1Time * xK) + xFireEnd;
            Pen pp = new Pen(Color.LightSlateGray);
            pp.Width=6;
            g.DrawLine(pp, xStart, yDryTemp, xPreDry, yDryTemp);
            pp.Dispose();
            pp = new Pen(Color.Black);
            pp.Width = 6;
            g.DrawLine(pp, xPreDry, yDryTemp, xDry, yDryTemp);
            pp.Dispose();
            pp = new Pen(Color.Orange);
            pp.Width = 6;
            g.DrawLine(pp, xDry, yDryTemp, xFire, yFireTemp);
            pp.Dispose();
            pp = new Pen(Color.Red);
            pp.Width = 6;
            g.DrawLine(pp, xFire, yFireTemp, xFireEnd, yFireTemp);
            pp.Dispose();
            pp = new Pen(Color.LightGreen);
            pp.Width = 6;
            g.DrawLine(pp, xFireEnd, yFireTemp, xCool1, yCoolTemp);
            pp.Dispose();
            pp = new Pen(Color.Green);
            pp.Width = 6;
            g.DrawLine(pp, xCool1, yCoolTemp, xEnd, yDryTemp);
            pp.Dispose();
            int vacStart = vacStartTime();
            if (vacStart != 0)
            {
                int vacStop = vacEndTime();
                int xStartV = (int)(vacStart * xK) ;
                int xEndV = (int)(vacStop * xK);
                pp = new Pen(Color.Blue);
                pp.Width = 10;
                g.DrawLine(pp, xStartV, yDryTemp+5, xEndV, yDryTemp+5);
                pp.Width = 1;
                g.DrawLine(pp, xEndV, yDryTemp + 5,xEndV,0);
                pp.Dispose();
            }
            float per=(float)percent/100.0f;
            per=per*(xEnd+xStart)+xStart;
           // int xCur = (int)((float(percent)/100.f) + xStart;
            int xCur = (int)per;
        //    textBoxVacuumMode.AppendText(" " + xCur.ToString());
            pp = new Pen(Color.Red);
            pp.Width = 1;
            g.DrawLine(pp, xCur, 2, xCur, yMax-2);
            pp.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int prog;
            try
            {
                prog = Int16.Parse(textBoxProgramNumber.Text);
            }
            catch
            {
                textBoxProgramNumber.Clear();
                textBoxProgramNumber.AppendText("badFormat");
                return;
            }
            if (prog < 203 && prog >= 0)
            {
                string q = "$K" + String.Format("{0:D3}", prog) + "*";
                timer1.Stop();
                SerialPortTest.SerialPortTest.myPort.WriteLine(q);
                MainE15CommForm.delayMs(100);
                timer1.Start();

            }
            else if (prog == 9191)
            {
                viewTrueTemp = !viewTrueTemp;
                if (viewTrueTemp)
                {
                    labelTemp.Text = "Temp[C] true";
                }
                else
                {
                    labelTemp.Text = "Temp[C]";
                }
            }
            else
            {
                textBoxProgramNumber.Clear();
                textBoxProgramNumber.AppendText("badValue");
            }
        }

        private void pictureBoxRunBar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int fTime = programTime();
            int yMax = pictureBoxRunBar.Size.Height;
            int xMax = pictureBoxRunBar.Size.Width;
            int xStart = (int)(xMax * 0.01f);
            int xEnd = (int)(xMax * 0.99f);
            float xK = ((float)(xEnd - xStart)) / fTime;
            int xSizeF =(int) (((float)percent / 100.0f) *(xEnd - xStart) + xStart); ;
             Brush bb = new SolidBrush(Color.Red);
             if (percent > 20)
             {
                 g.FillRectangle(bb, xStart, 0, xSizeF, yMax);
             }
             else
             {
                 g.FillRectangle(bb, xStart, 0, xSizeF, yMax-1);
             }
            bb.Dispose();
        }

        private void labelAutoCal_Click(object sender, EventArgs e)
        {

        }

        private void pictureBoxReady_Click(object sender, EventArgs e)
        {

        }
        
    }
}
