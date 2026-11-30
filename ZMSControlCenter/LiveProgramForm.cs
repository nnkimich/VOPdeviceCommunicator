using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E3000Communicator
{
    public partial class LiveProgramForm : Form
    {
        E3000UserProgram prog;
        List<string> errList = new List<string>();
        int idleTemp;
        int dryTemp;
        int fireRate;
        int fireTemp;
        int vacRunTemp;
        int vacStopTemp;
        int preDrytime;
        int dryTime;
        int coolTime;
        int openTime;
        int fireTime;
        int vacRunTime;
        int vacStopTime;
        int curProg;
        public LiveProgramForm()
        {
            InitializeComponent();
        }

        private readonly OvenSerialConnection connection = E1000CommunicatorData.Connection;
        private CancellationTokenSource communication;

        private async void LiveProgramForm_Load(object sender, EventArgs e)
        {
            await ReadProgramAsync();
        }

        internal void CancelCommunication()
        {
            communication?.Cancel();
            communication = null;
            SetCommunicationButtons(true);
        }

        private void SetCommunicationButtons(bool enabled)
        {
            buttonRead.Enabled = enabled;
            buttonWrite.Enabled = enabled;
            buttonCheck.Enabled = enabled;
        }

        private async Task CommunicateAsync(Func<CancellationToken, Task> operation)
        {
            if (communication != null)
            {
                return;
            }

            using (var current = new CancellationTokenSource())
            {
                communication = current;
                SetCommunicationButtons(false);
                textBoxCheck.Text = "Waiting for the oven…";
                try
                {
                    await operation(current.Token);
                }
                catch (OperationCanceledException) when (current.IsCancellationRequested)
                {
                }
                catch (Exception error) when (OvenSerialConnection.IsPortError(error) || error is FormatException)
                {
                    if (!current.IsCancellationRequested)
                    {
                        textBoxCheck.Text = error.Message;
                    }
                }
                finally
                {
                    if (communication == current)
                    {
                        communication = null;
                        SetCommunicationButtons(true);
                    }
                }
            }
        }

        private Task ReadProgramAsync(string selectProgram = null)
        {
            return CommunicateAsync(async cancellation =>
            {
                string reply = await connection.ExchangeAsync("$J*", 300, cancellation, selectProgram);
                cancellation.ThrowIfCancellationRequested();
                OvenSerialConnection.ValidateReply(reply, 'J', 56);
                prog = new E3000UserProgram(reply);
                visual();
                textBoxCheck.Text = "Read from E20 - OK";
            });
        }

        private async void buttonRead_Click(object sender, EventArgs e)
        {
            if (!short.TryParse(textBoxProgNumber.Text, out short number))
            {
                textBoxProgNumber.Text = "badFormat";
            }
            else if (number < 0 || number >= 203)
            {
                textBoxProgNumber.Text = "badValue";
            }
            else
            {
                await ReadProgramAsync(string.Format("$K{0:D3}*", number));
            }
        }
        void visual()
        {
            buttonWrite.Visible = false;
            textBoxProgNumber.Clear();
            textBoxProgNumber.AppendText(prog.curProg.ToString());
            textBoxProgName.Clear();
            string ll = "";
            for (int i = 0; i < 8; i++)
            {
                ll = ll + prog.name[i];
            }
            textBoxProgName.AppendText(ll);
            textBoxDryTemp.Clear();
            textBoxDryTemp.AppendText(string.Format("{0:D4}", prog.entryTemp));
            textBoxPreDryTime.Clear();
            textBoxPreDryTime.AppendText(prog.prTime(prog.preDryTime));
            textBoxDryTime.Clear();
            textBoxDryTime.AppendText(prog.prTime(prog.dryTime));
            textBoxRiseRate.Clear();
            textBoxRiseRate.AppendText(string.Format("{0:D3}", prog.fireRate));
            textBoxFireTemp.Clear();
            textBoxFireTemp.AppendText(string.Format("{0:D4}", prog.fireTemp));
            textBoxFireTime.Clear();
            textBoxFireTime.AppendText(prog.prTime(prog.fireTime));
            textBoxCoolTime.Clear();
            textBoxCoolTime.AppendText(prog.prTime(prog.cool1Time));
            textBoxOpenTime.Clear();
            textBoxOpenTime.AppendText(prog.prTime(prog.cool2Time));

            textBoxVacRunTemp.Clear();
            textBoxVacRunTemp.AppendText(string.Format("{0:D4}", prog.vacRunTemp));
            textBoxVacRunTime.Clear();
            textBoxVacRunTime.AppendText(prog.prTime(prog.vacRunTime));

            textBoxVacStopTemp.Clear();
            textBoxVacStopTemp.AppendText(string.Format("{0:D4}", prog.vacStopTemp));
            textBoxVacStopTime.Clear();
            textBoxVacStopTime.AppendText(prog.prTime(prog.vacStopTime));

            textBoxIdleTemp.Clear();
            textBoxIdleTemp.AppendText(string.Format("{0:D4}", prog.idleTemp));

        }
        int programTime()
        {
            int pTime = 0;
            pTime = prog.preDryTime + prog.fireTime + prog.cool1Time;
            if (prog.dryTime < 10)
            {
                pTime = pTime + 10;
                prog.dryTimeTrue = 10;
            }
            else
            {
                pTime = pTime + prog.dryTime;
                prog.dryTimeTrue = prog.dryTime;
            }
            if (prog.cool2Time < 7)
            {
                pTime = pTime + 7;
                prog.openTime = 7;
            }
            else
            {
                pTime = pTime + prog.cool2Time;
                prog.openTime = prog.cool2Time;
            }
            float riseTime = ((prog.fireTemp - prog.entryTemp) * 60.0f) / prog.fireRate;
            pTime = pTime + (int)riseTime;
            return pTime;
        }
        int vacStartTime()
        {
            int pTime = 0;
            int temp;
            float riseTime;
            int preCool1Time;
            if (prog.vacRunTemp > prog.fireTemp) return 0;
            if (prog.vacRunTemp < prog.entryTemp)
            {
                temp = prog.preDryTime + prog.dryTimeTrue;
            }
            else
            {
                riseTime = ((prog.vacRunTemp - prog.entryTemp) * 60.0f) / prog.fireRate;
                temp = prog.preDryTime + prog.dryTimeTrue + (int)riseTime;
            }
            temp = temp + prog.vacRunTime;
            preCool1Time = prog.preDryTime + prog.dryTimeTrue + (int)(((prog.fireTemp - prog.entryTemp) * 60.0f) / prog.fireRate) + prog.fireTime;
            if (temp > preCool1Time) return 0;
            return temp;

        }
        int vacEndTime()
        {
            int pTime = 0;
            int temp;
            float riseTime;
            int preCool1Time = prog.preDryTime + prog.dryTimeTrue + (int)(((prog.fireTemp - prog.entryTemp) * 60.0f) / prog.fireRate) + prog.fireTime;
            if (prog.vacStopTemp > prog.fireTemp) return preCool1Time;
            if (prog.vacStopTemp < prog.entryTemp)
            {
                temp = prog.preDryTime + prog.dryTimeTrue;
            }
            else
            {
                riseTime = ((prog.vacStopTemp - prog.entryTemp) * 60.0f) / prog.fireRate;
                temp = prog.preDryTime + prog.dryTimeTrue + (int)riseTime;
            }
            temp = temp + prog.vacStopTime;
            if (temp > preCool1Time) return preCool1Time;
            return temp;

        }
        private void pictureBoxGrafic_Paint(object sender, PaintEventArgs e)
        {
            if (prog == null)
            {
                return;
            }

            Graphics g = e.Graphics;
            int fTime = programTime();
            int yMax = pictureBoxGrafic.Size.Height;
            int xMax = pictureBoxGrafic.Size.Width;
            int yFireTemp = (int)(yMax * 0.02f);
            int yDryTemp = (int)(yMax * 0.92f);
            int yCoolTemp = (int)(yMax * 0.10f);
            int xStart = (int)(xMax * 0.01f);
            int xEnd = (int)(xMax * 0.99f);
            float xK = ((float)(xEnd - xStart)) / fTime;
            int xPreDry = (int)(prog.preDryTime * xK) + xStart;
            int xDry = (int)(prog.dryTimeTrue * xK) + xPreDry;
            int riseTime = (int)(((prog.fireTemp - prog.entryTemp) * 60.0f) / prog.fireRate);
            int xFire = (int)(riseTime * xK) + xDry;
            int xFireEnd = (int)(prog.fireTime * xK) + xFire;
            int xCool1 = (int)(prog.cool1Time * xK) + xFireEnd;
            Pen pp = new Pen(Color.LightSlateGray);
            pp.Width = 6;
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
                int xStartV = (int)(vacStart * xK);
                int xEndV = (int)(vacStop * xK);
                pp = new Pen(Color.Blue);
                pp.Width = 10;
                g.DrawLine(pp, xStartV, yDryTemp + 5, xEndV, yDryTemp + 5);
                pp.Width = 1;
                g.DrawLine(pp, xEndV, yDryTemp + 5, xEndV, 0);
                pp.Dispose();
            }

        }
        int checkTemp(TextBox t)
        {
            int q = 0;
            try
            {
                q = int.Parse(t.Text);
            }
            catch
            {
                string mm;
                int index = t.Name.IndexOf("textBox");
                if (index < 0)
                {
                    mm = t.Name;
                }
                else
                {
                    mm = t.Name.Substring("textBox".Length);
                }
                errList.Add(mm + " -> Format Error");
                return -1;
            }
            return q;
        }
        int checkTimeFormat(TextBox t)
        {
            int min;
            int sec;
            string ss = t.Text;
            int index = ss.IndexOf(":");
            if (index < 0)
            {
                string mm;
                int indexA = t.Name.IndexOf("textBox");
                if (indexA < 0)
                {
                    mm = t.Name;
                }
                else
                {
                    mm = t.Name.Substring("textBox".Length);
                }
                errList.Add(mm + " -> Time Format Error");
                return -1;
            }
            string minutes = ss.Substring(0, index);
            string seconds = ss.Substring(index + 1);

            try
            {
                min = Int16.Parse(minutes);
            }
            catch
            {
                string mm;
                int indexA = t.Name.IndexOf("textBox");
                if (indexA < 0)
                {
                    mm = t.Name;
                }
                else
                {
                    mm = t.Name.Substring("textBox".Length);
                }
                errList.Add(mm + " -> Time Format Error in Minutes");
                return -1;
            }
            try
            {
                sec = Int16.Parse(seconds);
            }
            catch
            {
                string mm;
                int indexA = t.Name.IndexOf("textBox");
                if (indexA < 0)
                {
                    mm = t.Name;
                }
                else
                {
                    mm = t.Name.Substring("textBox".Length);
                }
                errList.Add(mm + " -> Time Format Error in Seconds");
                return -1;
            }


            if (min > 59)
            {
                string mm;
                int indexA = t.Name.IndexOf("textBox");
                if (indexA < 0)
                {
                    mm = t.Name;
                }
                else
                {
                    mm = t.Name.Substring("textBox".Length);
                }
                errList.Add(mm + " -> Bad Value Error in Minuts");
                return -1;
            }

            if (sec > 59)
            {
                string mm;
                int indexA = t.Name.IndexOf("textBox");
                if (indexA < 0)
                {
                    mm = t.Name;
                }
                else
                {
                    mm = t.Name.Substring("textBox".Length);
                }
                errList.Add(mm + " -> Bad Value Error in Seconds");
                return -1;
            }
            return min * 60 + sec;

        }
        public void checkValueErrors()
        {
            errList.Clear();
            textBoxCheck.Clear();

            if ((idleTemp < 150) || (idleTemp > dryTemp - 20) || (idleTemp > 600))
            {
                string upr = "Idle temp error (<150 or >600 or >entryTemp-20) IdleTemp= "
                    + idleTemp + " EntryTemp= " + dryTemp;
                errList.Add(upr);
            }
            if ((dryTemp > 750) || (dryTemp < this.idleTemp + 20) || (dryTemp > this.fireTemp - 20))
            {
                string upr = "Entry temp error (>750 or <idleTemp+25 or >fireTemp-20) FireTemp= "
                    + fireTemp + " EntryTemp= " + dryTemp + " IdleTemp=" + idleTemp;
                errList.Add(upr);
            }
            if ((fireRate < 30) || (fireRate > 200))
            {
                string upr = "Fire Rate error (<30 or >200) FireRate= "
                    + fireRate;
                errList.Add(upr);
            }
            if (fireTemp > 1200)
            {
                string upr = "Fire temp error (Fire Temp > 1200) FireTemp= "
                    + fireTemp;
                errList.Add(upr);
            }
            if (fireTime > 1800)
            {
                string upr = "Fire time error (Fire Time > 30:00) FireTime= "
                    + fireTime;
                errList.Add(upr);
            }
            if (prog.vacLevel > 901)
            {
                string upr = "Vacuum Level error (VacLev Temp > 901) VacLev= "
                    + prog.vacLevel;
                errList.Add(upr);
            }
            if (prog.vacLevel < 400)
            {
                string upr = "Vacuum Level error (VacLev Temp < 400) VacLev= "
                    + prog.vacLevel;
                errList.Add(upr);
            }
            if (curProg < 0 || curProg > 200)
            {
                string upr = "Bad value for program number [0 - 200] = "
                    + curProg;
                errList.Add(upr);
            }
            if (vacRunTemp >= vacStopTemp)
            {
                string upr = "vacRunTemp > = vacStopTemp"
                    + vacRunTemp + "  " + vacStopTemp;
                errList.Add(upr);
            }
            if (vacRunTemp > 1250)
            {
                string upr = "vacRunTemp > 1250  "
                    + vacRunTemp;
                errList.Add(upr);
            }
            if (vacStopTemp > 1250)
            {
                string upr = "vacStopTemp > 1250  "
                     + vacStopTemp;
                errList.Add(upr);
            }
        }
        void checkAll()
        {
            if (prog == null)
            {
                textBoxCheck.Text = "Read a program from the oven first.";
                buttonWrite.Visible = false;
                return;
            }

            errList.Clear();
            textBoxCheck.Clear();
            curProg = checkTemp(textBoxProgNumber);
            dryTemp = checkTemp(textBoxDryTemp);
            idleTemp = checkTemp(textBoxIdleTemp);
            fireRate = checkTemp(textBoxRiseRate);
            fireTemp = checkTemp(textBoxFireTemp);
            vacRunTemp = checkTemp(textBoxVacRunTemp);
            vacStopTemp = checkTemp(textBoxVacStopTemp);
            preDrytime = checkTimeFormat(textBoxPreDryTime);
            dryTime = checkTimeFormat(textBoxDryTime);
            fireTime = checkTimeFormat(textBoxFireTime);
            coolTime = checkTimeFormat(textBoxCoolTime);
            openTime = checkTimeFormat(textBoxOpenTime);
            vacRunTime = checkTimeFormat(textBoxVacRunTime);
            vacStopTime = checkTimeFormat(textBoxVacStopTime);
            if (errList.Count != 0)
            {

                foreach (string l in errList)
                {
                    textBoxCheck.AppendText(l + "\r\n");
                }
                buttonWrite.Visible = false;
                return;
            }
            checkValueErrors();
            if (textBoxProgName.Text.Length > 8)
            {
                errList.Add("Program name too long > 8 ");
            }
            if (errList.Count != 0)
            {

                foreach (string l in errList)
                {
                    textBoxCheck.AppendText(l + "\r\n");
                }
                buttonWrite.Visible = false;
                return;
            }
            prog.entryTemp = dryTemp;
            prog.idleTemp = idleTemp;
            prog.fireRate = fireRate;
            prog.fireTemp = fireTemp;
            prog.vacRunTemp = vacRunTemp;
            prog.vacStopTemp = vacStopTemp;
            prog.preDryTime = preDrytime;
            prog.dryTime = dryTime;
            prog.fireTime = fireTime;
            prog.cool1Time = coolTime;
            prog.cool2Time = openTime;
            prog.vacRunTime = vacRunTime;
            prog.vacStopTime = vacStopTime;
            prog.dryTimeTrue = prog.dryTime;
            prog.curProg = curProg;
            if (prog.dryTimeTrue < 10)
                prog.dryTimeTrue = 10;
            for (int i = 0; i < 8; i++)
            {
                prog.name[i] = ' ';
            }
            int j = 0;
            foreach (char p in textBoxProgName.Text)
            {
                prog.name[j] = p;
                j++;
            }
            pictureBoxGrafic.Refresh();
            buttonWrite.Visible = true;
        }
        private void buttonCheck_Click(object sender, EventArgs e)
        {
            checkAll();
        }

        private async void buttonWrite_Click(object sender, EventArgs e)
        {
            checkAll();
            if (buttonWrite.Visible)
            {
                string command;
                command = string.Format("$L{0:X2}", prog.curProg);
                for (int i = 0; i < 8; i++)
                    command = command + prog.name[i];
                command = command + string.Format("{0:X3}{1:X3}{2:X3}{3:X3}{4:X2}{5:X3}{6:X3}", prog.idleTemp, prog.entryTemp, prog.preDryTime, prog.dryTime, prog.fireRate, prog.fireTemp, prog.fireTime);
                command = command + string.Format("{0:X3}{1:X3}{2:X3}{3:X3}{4:X3}{5:X3}{6:X3}*", prog.cool1Time, prog.cool2Time, prog.vacLevel, prog.vacRunTemp, prog.vacRunTime, prog.vacStopTemp, prog.vacStopTime);
                await CommunicateAsync(async cancellation =>
                {
                    string reply = await connection.ExchangeAsync(command, 500, cancellation);
                    cancellation.ThrowIfCancellationRequested();
                    if (reply == null)
                    {
                        textBoxCheck.Text = "No response from the oven. Write result unknown.";
                    }
                    else
                    {
                        textBoxCheck.Text = reply == "$L*" ? "Write to E20 - OK" : "Write error: " + reply;
                    }
                });
            }
        }
    }
}
