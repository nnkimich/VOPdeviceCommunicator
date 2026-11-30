using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace E1000Communicator
{
    public partial class FormEditorUserPrograms : Form
    {
        public  static fullUserProgram E1000P = new fullUserProgram();
        public static List<int> selectedIndexses = new List<int>();
        public static bool isMultipleSelect = false;
        public UserProgramForEdit use;
        public static List<string> syntaxErrors = new List<string>();
        static int selIndex = 0;
        static bool makeVerify = true;
        static int xVacStartSearch = -1;
        static int xVacEndSearch = -1;
        static int xVacStart = -1;
        static int xVacEnd = -1;
        static int tVacStartSearch = -1;
        static int tVacEndSearch = -1;
        static int xStep = -1;
        void makeActiveList(int num)
        {
             this.listBoxSourcePrograms.Items.Clear();
                for (int i = 0; i < 200; i++)
                {
                    if (!E1000P.programs[i].isEmpty)
                    {
                        this.listBoxSourcePrograms.Items.Add(E1000P.programs[i]);
                    }

                }
                
                if (this.listBoxSourcePrograms.Items.Count != 0)
                {
                    this.listBoxSourcePrograms.SelectedIndex = num;
                }
                else
                {
                    this.listBoxSourcePrograms.SelectedIndex = -1;
                }


        }
        public FormEditorUserPrograms()
        {
            InitializeComponent();
         //   E1000P.programs[0].isEmpty = false;
         //   E1000P.programs[0].setName("000Programs");
            if (Form2.sendProgramFile.Count != 0)
            {
                E1000P = new fullUserProgram(Form2.sendProgramFile);
                makeActiveList(0);
               
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            E1000P.programs[1].idleTemp++;
            this.listBoxSourcePrograms.Refresh();
           // this.listBoxSourcePrograms.Items[1] = E1000P.programs[1];
           
        }

        private void FormEditorUserPrograms_Load(object sender, EventArgs e)
        {

        }

        private void buttonEnAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 200; i++)
            {
                E1000P.programs[i].isEmpty = false;
            }
            makeActiveList(0);
        }

        private void buttonDisAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 200; i++)
            {
                E1000P.programs[i].isEmpty = true;
            }
            makeActiveList(0);
        }

        private void buttonCopy_Click(object sender, EventArgs e)
        {
            if (listBoxSourcePrograms.SelectedIndex < 0) return;
            UserProgramItem usp = (UserProgramItem)(listBoxSourcePrograms.Items[listBoxSourcePrograms.SelectedIndex]);
            int sourceNum = usp.number;
            selectedIndexses = null;
            isMultipleSelect = true;
            SelectForm sf = new SelectForm();
            sf.label1.Text = " Copy prg. " + sourceNum + " to selected programs";
            sf.Text = " COPY PROGRAM";
            sf.ShowDialog();
            if (selectedIndexses == null)
            {
                return;
            }
            usp = UserProgramItem.clone(E1000P.programs[sourceNum]);
            foreach (int x in selectedIndexses)
            {
                UserProgramItem usa = UserProgramItem.clone(E1000P.programs[sourceNum]);
                usa.number = x;
                E1000P.programs[x] = usa;
            }
            makeActiveList(0);

        }

        private void buttonMove_Click(object sender, EventArgs e)
        {
            if (listBoxSourcePrograms.SelectedIndex < 0) return;
            UserProgramItem usp = (UserProgramItem)(listBoxSourcePrograms.Items[listBoxSourcePrograms.SelectedIndex]);
            int sourceNum = usp.number;
            selectedIndexses = null;
            isMultipleSelect = true;
            SelectForm sf = new SelectForm();
            sf.label1.Text = " Move prg. " + sourceNum + " to selected programs";
            sf.Text = " MOVE PROGRAM";
            sf.ShowDialog();
            if (selectedIndexses == null)
            {
                return;
            }
            usp = UserProgramItem.clone(E1000P.programs[sourceNum]);
            foreach (int x in selectedIndexses)
            {
                UserProgramItem usa = UserProgramItem.clone(E1000P.programs[sourceNum]);
                usa.number = x;
                E1000P.programs[x] = usa;
            }
            E1000P.programs[sourceNum].isEmpty = true;
            makeActiveList(0);
        }

        private void buttonExchange_Click(object sender, EventArgs e)
        {
            if (listBoxSourcePrograms.SelectedIndex < 0) return;
            UserProgramItem usp = (UserProgramItem)(listBoxSourcePrograms.Items[listBoxSourcePrograms.SelectedIndex]);
            int sourceNum = usp.number;
            selectedIndexses = null;
            isMultipleSelect = false;
            SelectForm sf = new SelectForm();
            sf.label1.Text = " Exchange prg. " + sourceNum + " to selected program";
            sf.Text = " EXCHANGE PROGRAM";
            sf.ShowDialog();
            if (selectedIndexses == null)
            {
                return;
            }
            int x=selectedIndexses[0];
            usp = UserProgramItem.clone(E1000P.programs[sourceNum]);
            usp.number = x;
            UserProgramItem usa = UserProgramItem.clone(E1000P.programs[x]);
            usa.number = sourceNum;
            E1000P.programs[sourceNum] = usa;
            E1000P.programs[x] = usp;
            makeActiveList(0);

        }

        private void buttonSelEn_Click(object sender, EventArgs e)
        {
          
          
            selectedIndexses = null;
            isMultipleSelect = true;
            SelectForm sf = new SelectForm();
            sf.label1.Text = " Enable all selected programs";
            sf.Text = " ENABLE PROGRAMS";
            sf.ShowDialog();
            if (selectedIndexses == null)
            {
                return;
            }
         
            foreach (int x in selectedIndexses)
            {

                E1000P.programs[x].isEmpty = false;
            }
        
            makeActiveList(0);

        }

        private void buttonSelDis_Click(object sender, EventArgs e)
        {
            selectedIndexses = null;
            isMultipleSelect = true;
            SelectForm sf = new SelectForm();
            sf.label1.Text = " Disable all selected programs";
            sf.Text = " DISABLE PROGRAMS";
            sf.ShowDialog();
            if (selectedIndexses == null)
            {
                return;
            }

            foreach (int x in selectedIndexses)
            {

                E1000P.programs[x].isEmpty = true;
            }

            makeActiveList(0);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void listBoxSourcePrograms_SelectedIndexChanged(object sender, EventArgs e)
        {
            makeVerify = false;
            selIndex = listBoxSourcePrograms.SelectedIndex;
            use = new UserProgramForEdit(( UserProgramItem) listBoxSourcePrograms.Items[listBoxSourcePrograms.SelectedIndex]);
            printData(use);
            makeVerify = true;
        }
        private void redraw(UserProgramForEdit u)
        {
            pb.Refresh();
        }
        private void printData(UserProgramForEdit up)
        {
            this.tbIdleTempTxt.Clear();
            this.tbIdleTempTxt.AppendText(String.Format("Idle Temp {0:0000}-{1:0000} C",up.lim.dIdleTemp,up.lim.uIdleTemp));
            this.tbIdleTempVal.Clear();
            this.tbIdleTempVal.AppendText(String.Format("{0:0000}", up.upi.idleTemp));

            this.tbStandbyTempTxt.Clear();
            this.tbStandbyTempTxt.AppendText(String.Format("Entry Temp {0:0000}-{1:0000} C", up.lim.dEntryTemp, up.lim.uEntryTemp));
            this.tbStandbyTempVal.Clear();
            this.tbStandbyTempVal.AppendText(String.Format("{0:0000}", up.upi.entryTemp));

            this.tbDry2TempTxt.Clear();
            this.tbDry2TempTxt.AppendText(String.Format("Dry2 Temp {0:0000}-{1:0000} C", up.lim.dDr2Temp, up.lim.uDry2Temp));
            this.tbDry2TempVal.Clear();
            this.tbDry2TempVal.AppendText(String.Format("{0:0000}", up.upi.dry2Temp));

            this.tbFire1TempTxt.Clear();
            this.tbFire1TempTxt.AppendText(String.Format("Fire1 Temp {0:0000}-{1:0000} C", up.lim.dFire1Temp, up.lim.uFire1Temp));
            this.tbFire1TempVal.Clear();
            this.tbFire1TempVal.AppendText(String.Format("{0:0000}", up.upi.fire1Temp));

            this.tbFire2TempTxt.Clear();
            this.tbFire2TempTxt.AppendText(String.Format("Fire2 Temp {0:0000}-{1:0000} C", up.lim.dFire2Temp, up.lim.uFire2Temp));
            this.tbFire2TempVal.Clear();
            this.tbFire2TempVal.AppendText(String.Format("{0:0000}", up.upi.fire2Temp));

            this.tbCool1TempTxt.Clear();
            this.tbCool1TempTxt.AppendText(String.Format("Cool1 Temp {0:0000}-{1:0000} C", up.lim.dCool1Temp, up.lim.uCool1Temp));
            this.tbCool1TempVal.Clear();
            this.tbCool1TempVal.AppendText(String.Format("{0:0000}", up.upi.cool1Temp));

            this.tbVacRunTempVal.Clear();
            this.tbVacRunTempVal.AppendText(String.Format("{0:0000}", up.upi.vacRunTemp));

            this.tbVacStopTempVal.Clear();
            this.tbVacStopTempVal.AppendText(String.Format("{0:0000}", up.upi.vacStopTemp));


            this.tbPredryTimeVal.Clear();
            this.tbPredryTimeVal.AppendText(up.upi.timeToString(up.upi.preDryTime));

            this.tbDryTimeVal.Clear();
            this.tbDryTimeVal.AppendText(up.upi.timeToString(up.upi.dry1Time));

            this.tbDry2TimeVal.Clear();
            this.tbDry2TimeVal.AppendText(up.upi.timeToString(up.upi.dry2Time));

            this.tbFire1TimeVal.Clear();
            this.tbFire1TimeVal.AppendText(up.upi.timeToString(up.upi.fire1Time));

            this.tbFire2TimeVal.Clear();
            this.tbFire2TimeVal.AppendText(up.upi.timeToString(up.upi.fire2Time));

            this.tbCool1TimeVal.Clear();
            this.tbCool1TimeVal.AppendText(up.upi.timeToString(up.upi.cool1Time));

            this.tbCool2TimeVal.Clear();
            this.tbCool2TimeVal.AppendText(up.upi.timeToString(up.upi.cool2Time));

            this.tbPressTimeVal.Clear();
            this.tbPressTimeVal.AppendText(up.upi.timeToString(up.upi.pressTime));

            this.tbVacRunTimeVal.Clear();
            this.tbVacRunTimeVal.AppendText(up.upi.timeToString(up.upi.vacRunTime));

            this.tbVacStopTimeVal.Clear();
            this.tbVacStopTimeVal.AppendText(up.upi.timeToString(up.upi.vacStopTime));

            this.tbDry2RateVal.Clear();
            this.tbDry2RateVal.AppendText(String.Format("{0:000}", up.upi.dry2Rate));

            this.tbFire2RateVal.Clear();
            this.tbFire2RateVal.AppendText(String.Format("{0:000}", up.upi.fire2Rate));

            this.tbFire1RateVal.Clear();
            this.tbFire1RateVal.AppendText(String.Format("{0:000}", up.upi.fire1Rate));

            this.tbPressForceVal.Clear();
            this.tbPressForceVal.AppendText(String.Format("{0:00}", up.upi.pressRate));

            this.tbStopSpeedVal.Clear();
            this.tbStopSpeedVal.AppendText(String.Format("{0:000}", up.upi.stopSpeed));

            this.tbVacLevelVal.Clear();
            this.tbVacLevelVal.AppendText(String.Format("{0:000}", up.upi.vacLevel));

            string qq = "";
            for (int i = 0; i < 8; i++) qq = qq + up.upi.name[i];

            this.tbProgramNameVal.Clear();
            this.tbProgramNameVal.AppendText(qq);

           
            if (up.upi.dry2Skip == false)
            {
                this.cbDry2.Checked = false;
            }
            else
            {
                this.cbDry2.Checked = true;
            }

           
            if (!up.upi.fire1Skip)
            {
                this.cbFire1.Checked = false;
            }
            else
            {
                this.cbFire1.Checked = true;
            }

          
            if (!up.upi.pressSkip)
            {
                this.cbPress.Checked = false;
            }
            else
            {
                this.cbPress.Checked = true;
            }

           
            if (!up.upi.cool1Skip)
            {
                this.cbCool1.Checked = false;
            }
            else
            {
                this.cbCool1.Checked = true;
            }

           
            if (!up.upi.vacSkip)
            {
                this.cbVac.Checked = false;
            }
            else
            {
                this.cbVac.Checked = true;
            }
            if (use.upi.errors.Count != 0) return;
            verifyDisable();
            redraw(use);

        }

        private void cbDry2_CheckedChanged(object sender, EventArgs e)
        {
            if (cbDry2.Checked)
            {
                this.use.upi.dry2Skip = true;
            }
            else
            {
                this.use.upi.dry2Skip = false;
            }
            verifying();
         //   redraw(use);
        }

        private void cbFire1_CheckedChanged(object sender, EventArgs e)
        {
            if (cbFire1.Checked)
            {
                this.use.upi.fire1Skip = true;
            }
            else
            {
                this.use.upi.fire1Skip = false;
            }
            verifying();
         //   redraw(use);
        }

        private void cbCool1_CheckedChanged(object sender, EventArgs e)
        {
            if (cbCool1.Checked)
            {
                this.use.upi.cool1Skip = true;
            }
            else
            {
                this.use.upi.cool1Skip = false;
            }
            verifying();
       //     redraw(use);

        }

        private void cbPress_CheckedChanged(object sender, EventArgs e)
        {
            if (cbPress.Checked)
            {
                this.use.upi.pressSkip = true;
            }
            else
            {
                this.use.upi.pressSkip = false;
            }
            verifying();
        //    redraw(use);

        }

        private void cbVac_CheckedChanged(object sender, EventArgs e)
        {
            if (cbVac.Checked)
            {
                this.use.upi.vacSkip = true;
            }
            else
            {
                this.use.upi.vacSkip = false;
            }
            verifying();
      //      redraw(use);

        }
        private void verifyEnable()
        {
            buttonVerify.Visible = true;
            buttonRestore.Visible = true;
            buttonSave.Visible = false;
            buttonExit.Visible = false;
            cbDry2.Enabled = false;
            cbFire1.Enabled = false;
            cbPress.Enabled = false;
            cbCool1.Enabled = false;
            cbVac.Enabled = false;
        }
        private void verifyDisable()
        {
            buttonVerify.Visible = false;
            buttonRestore.Visible = false;
            buttonSave.Visible = true;
            buttonExit.Visible = true;
            cbDry2.Enabled = true;
            cbFire1.Enabled = true;
            cbPress.Enabled = true;
            cbCool1.Enabled = true;
            cbVac.Enabled = true;
        }
        private void tbIdleTempVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbPredryTimeVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbDryTimeVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbDry2RateVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbDry2TempVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbDry2TimeVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbFire1RateVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbFire1TempVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbFire1TimeVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbFire2RateVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbFire2TempVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbFire2TimeVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbCool1TempVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbCool1TimeVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbCool2TimeVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbProgramNameVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbPressForceVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbStopSpeedVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbPressTimeVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbVacRunTempVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbVacRunTimeVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbVacStopTempVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbVacStopTimeVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }

        private void tbVacLevelVal_TextChanged(object sender, EventArgs e)
        {
            verifyEnable();
        }
        void syntaxName()
        {
            bool isError = false;
            string n = tbProgramNameVal.Text.TrimEnd();
            tbProgramNameVal.Clear();
            tbProgramNameVal.AppendText(n);
            if (n.Length > 8)
            {
                syntaxErrors.Add(" Program name > 8 chars : "+n);
            }
            int i = 1;
            foreach (char ch in n)
            {
                if (ch > 'z' || ch < ' ')
                {
                    syntaxErrors.Add(" Bad character in program name : " + i);
                    return;
                }
                else if (ch > ' ' && ch < '0')
                {
                    syntaxErrors.Add(" Bad character in program name : " + i);
                    return;
                }
                i++;
            }
        }
        void syntaxDigit(TextBox tb, string mess)
        {
            string l = tb.Text.Trim();
            try
            {
                int j = Int16.Parse(l);
            }
            catch
            {
                syntaxErrors.Add("Syntax error in " + mess);
            }

        }

        void syntaxTime(TextBox tb, string mess)
        {
            bool isError = false;
            string l = tb.Text.Trim();
            if (l.Length != 5 || l[2] != ':')
            {
                isError = true;
            }
            else
            {
                try
                {
                    int j = Int16.Parse(l.Substring(0,2));
                }
                catch
                {
                    isError = true;
                }
                try
                {
                    int j = Int16.Parse(l.Substring(3, 2));
                }
                catch
                {
                    isError = true;
                }
            }
            if (isError)
            {
                syntaxErrors.Add("Syntax error in " + mess);
            }

        }

        private void buttonRestore_Click(object sender, EventArgs e)
        {
            use = new UserProgramForEdit((UserProgramItem)listBoxSourcePrograms.Items[listBoxSourcePrograms.SelectedIndex]);
            printData(use);
            tbMain.Clear();
        }
        int setI(TextBox t, string l)
        {
            string lx = t.Text.Trim();
            return Int16.Parse(lx);
           
        }
        int setT(TextBox t, string l)
        {
            string lx = t.Text.Trim();
            int j = Int16.Parse(lx.Substring(0, 2))*60;
            return j + Int16.Parse(lx.Substring(3, 2));
        }
        string setTT(TextBox t, string l)
        {
            return t.Text.Trim();
          
        }
        void verifying()
        {
            if (makeVerify == false) return;
            syntaxErrors.Clear();
            tbMain.Clear();
            syntaxDigit(tbIdleTempVal, "Idle Temp");
            syntaxDigit(tbStandbyTempVal, "Entry Temp");
            syntaxTime(tbPredryTimeVal, "Predry Time");
            syntaxTime(tbDryTimeVal, "Close Time");

            syntaxDigit(tbDry2RateVal, "Dry2 Rate");
            syntaxDigit(tbDry2TempVal, "Dry2 Temp");
            syntaxTime(tbDry2TimeVal, "Dry2 Time");

            syntaxDigit(tbFire1RateVal, "Fire1 Rate");
            syntaxDigit(tbFire1TempVal, "Fire1 Temp");
            syntaxTime(tbFire1TimeVal, "Fire1 Time");

            syntaxDigit(tbFire2RateVal, "Fire2 Rate");
            syntaxDigit(tbFire2TempVal, "Fire2 Temp");
            syntaxTime(tbFire2TimeVal, "Fire2 Time");

            syntaxDigit(tbCool1TempVal, "Cool1 Temp");
            syntaxTime(tbCool1TimeVal, "Cool1 Time");

            syntaxTime(tbCool2TimeVal, "Open Time");

            syntaxDigit(tbPressForceVal, "Press Force");
            syntaxDigit(tbStopSpeedVal, "Stop Speed");
            syntaxTime(tbPressTimeVal, "Press Time");

            syntaxDigit(tbVacRunTempVal, "Vac Run Temp");
            syntaxTime(tbVacRunTimeVal, "Vac Run Time");
            syntaxDigit(tbVacStopTempVal, "Vac Stop Temp");
            syntaxTime(tbVacStopTimeVal, "Vac Stop Time");
            syntaxDigit(tbVacLevelVal, "Vac Level");
            syntaxName();


            if (syntaxErrors.Count != 0)
            {
                foreach (string h in syntaxErrors)
                {
                    tbMain.AppendText(h + "\r\n");

                }
                return;
            }
            use.upi.idleTemp = setI(tbIdleTempVal, "Idle Temp");
            use.upi.entryTemp = setI(tbStandbyTempVal, "Entry Temp");
            use.upi.preDryTime = setT(tbPredryTimeVal, "Predry Time");
            use.upi.preDryTimeText = setTT(tbPredryTimeVal, "Predry Time");
            use.upi.dry1Time = setT(tbDryTimeVal, "Close Time");
            use.upi.dry1TimeText = setTT(tbDryTimeVal, "Close Time");

            use.upi.dry2Rate = setI(tbDry2RateVal, "Dry2 Rate");
            use.upi.dry2Temp = setI(tbDry2TempVal, "Dry2 Temp");
            use.upi.dry2Time = setT(tbDry2TimeVal, "Dry2 Time");
            use.upi.dry2TimeText = setTT(tbDry2TimeVal, "Dry2 Time");

            use.upi.fire1Rate = setI(tbFire1RateVal, "Fire1 Rate");
            use.upi.fire1Temp = setI(tbFire1TempVal, "Fire1 Temp");
            use.upi.fire1Time = setT(tbFire1TimeVal, "Fire1 Time");
            use.upi.fire1TimeText = setTT(tbFire1TimeVal, "Fire1 Time");

            use.upi.fire2Rate = setI(tbFire2RateVal, "Fire2 Rate");
            use.upi.fire2Temp = setI(tbFire2TempVal, "Fire2 Temp");
            use.upi.fire2Time = setT(tbFire2TimeVal, "Fire2 Time");
            use.upi.fire2TimeText = setTT(tbFire2TimeVal, "Fire2 Time");

            use.upi.cool1Temp = setI(tbCool1TempVal, "Cool1 Temp");
            use.upi.cool1Time = setT(tbCool1TimeVal, "Cool1 Time");
            use.upi.cool1TimeText = setTT(tbCool1TimeVal, "Cool1 Time");

            use.upi.cool2Time = setT(tbCool2TimeVal, "Open Time");
            use.upi.cool2TimeText = setTT(tbCool2TimeVal, "Open Time");

            use.upi.pressRate = setI(tbPressForceVal, "Press Force");
            use.upi.stopSpeed = setI(tbStopSpeedVal, "Stop Speed");
            use.upi.pressTime = setT(tbPressTimeVal, "Press Time");
            use.upi.pressTimeText = setTT(tbPressTimeVal, "Press Time");

            use.upi.vacRunTemp = setI(tbVacRunTempVal, "Vac Run Temp");
            use.upi.vacRunTime = setT(tbVacRunTimeVal, "Vac Run Time");
            use.upi.vacRunTimeText = setTT(tbVacRunTimeVal, "Vac Run Time");
            use.upi.vacStopTemp = setI(tbVacStopTempVal, "Vac Stop Temp");
            use.upi.vacStopTime = setT(tbVacStopTimeVal, "Vac Stop Time");
            use.upi.vacStopTimeText = setTT(tbVacStopTimeVal, "Vac Stop Time");
            use.upi.vacLevel = setI(tbVacLevelVal, "Vac Level");
            string zz = tbProgramNameVal.Text.TrimEnd();
            int ii;
            for (ii = 0; ii < 8; ii++)
            {
                use.upi.name[ii] = ' ';
            }
            for (ii = 0; ii < zz.Length; ii++)
            {
                use.upi.name[ii] = zz[ii];
            }
            use.upi.checkForErrors();
            use.lim = new Limits(use.upi);
            printData(use);

            tbMain.Clear();
            if (use.upi.errors.Count != 0)
            {
                foreach (UserProgramError h in use.upi.errors)
                {
                    tbMain.AppendText(h.discription + "\r\n");

                }
                return;
            }
        //    int qq = use.upi.number;
            int qq = listBoxSourcePrograms.SelectedIndex;
            E1000P.programs[use.upi.number] = use.upi;
            makeActiveList(qq);
            //  listBoxSourcePrograms.Items[listBoxSourcePrograms.SelectedIndex] = use.upi;
            //  listBoxSourcePrograms.SelectedIndex = selIndex;
            //   listBoxSourcePrograms.SelectedIndex = qq;
            redraw(use);
            verifyDisable();
            tbVacLevelTxt.SelectionLength = 0;
        }
        private void buttonVerify_Click(object sender, EventArgs e)
        {
            verifying();

        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        void returnDataToForm2()
        {
            Form2.sendProgramFile.Clear();
            for (int i = 0; i < 200; i++)
            {
                if (!E1000P.programs[i].isEmpty)
                {
                    Form2.sendProgramFile.Add(E1000P.programs[i].getTextLine());
                }
            }
            Form2.sendProgramFile.Add("$");
        }
        private void buttonExit_Click(object sender, EventArgs e)
        {
            returnDataToForm2();
            this.Close();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            returnDataToForm2();
            saveFileDialog1.Title = "Editted User programs file  save as:";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                String fileName = saveFileDialog1.FileName;
                StreamWriter writer = new StreamWriter(fileName, false, System.Text.Encoding.UTF8);
                using (writer)
                {
                    foreach (String vr in Form2.sendProgramFile)
                    {
                        writer.WriteLine(vr);
                    }
                }
                this.Close();
            }
        }

        private void pb_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            float xSections = 5.0f;
            float ySections = 1.0f;
            if (!use.upi.dry2Skip)
            {
                xSections = xSections + 2.0f;
                ySections = ySections + 1.0f;
            }
            if (!use.upi.fire1Skip)
            {
                xSections = xSections + 2.0f;
                ySections = ySections + 1.0f;
            }
            if (!use.upi.pressSkip)
            {
                xSections = xSections + 1.0f;
              //  ySections = ySections + 1;
            }
            if (!use.upi.cool1Skip)
            {
                xSections = xSections + 1.0f;
              //  ySections = ySections + 1;
            }
            int yMax = pb.Size.Height;
            int xMax = pb.Size.Width;
            xStep = (int)((xMax - 10) / xSections);
            int yStep = (int)((yMax - 10) / ySections);

            int x =  5; // draw oredry
            int y = yMax - 5;
            int xEnd = x + xStep;
            int yEnd = y;
            Pen pp = new Pen(Color.Gray);
            pp.Width = 6;
            g.DrawLine(pp, x, y, xEnd, yEnd);
            // Create string to draw.
            String drawString = "preDry";

            // Create font and brush.
            Font drawFont = new Font("Arial", 12);
            SolidBrush drawBrush = new SolidBrush(Color.Gray);

            // Create point for upper-left corner of drawing.
            PointF drawPoint = new PointF(x+10, y-20);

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
            drawString = "Close";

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
            tVacStartSearch = use.upi.entryTemp;
            tVacEndSearch = use.upi.fire2Temp;
            if (!use.upi.dry2Skip)
            {
                x = xEnd; // dry2 rise
                y = yEnd;
                xEnd = x + xStep;
                yEnd = y-yStep;
                pp = new Pen(Color.Cyan);
                pp.Width = 6;
                g.DrawLine(pp, x, y, xEnd, yEnd);
           //     pp.Dispose();

                x = xEnd; // dry2 hold
                y = yEnd;
                xEnd = x + xStep;
                yEnd = y ;
            //    pp = new Pen(Color.Cyan);
            //    pp.Width = 6;
                g.DrawLine(pp, x, y, xEnd, yEnd);

                xVacStartSearch = xEnd;
                tVacStartSearch = use.upi.dry2Temp;


                // Create string to draw.
                drawString = "Dry2";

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
            if (!use.upi.fire1Skip)
            {
                x = xEnd; // fire1 rise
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
                drawString = "Fire1";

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

            x = xEnd; // fire2 rise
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
            drawString = "Fire2";

            // Create font and brush.
            drawFont = new Font("Arial", 12);
            drawBrush = new SolidBrush(Color.Red);

            // Create point for upper-left corner of drawing.
            drawPoint = new PointF(x + 10, y + 10);

            // Draw string to screen.
            g.DrawString(drawString, drawFont, drawBrush, drawPoint);
            drawBrush.Dispose();
            pp.Dispose();

            if (!use.upi.pressSkip)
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
                drawString = "Press";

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

            if (!use.upi.cool1Skip)
            {
                x = xEnd; // cool1 fall
                y = yEnd;
                xEnd = x + xStep;
                yEnd = y + (int)(yStep*0.5f);
                pp = new Pen(Color.LightBlue);
                pp.Width = 6;
                g.DrawLine(pp, x, y, xEnd, yEnd);
                // Create string to draw.
                drawString = "Cool1";

                // Create font and brush.
                drawFont = new Font("Arial", 12);
                drawBrush = new SolidBrush(Color.LightBlue);

                // Create point for upper-left corner of drawing.
                drawPoint = new PointF(x + 25, y-5 );

                // Draw string to screen.
                g.DrawString(drawString, drawFont, drawBrush, drawPoint);
                drawBrush.Dispose();
                pp.Dispose();

              
            }

            x = xEnd; // open
            y = yEnd;
            xEnd = x + xStep;
            yEnd = yMax - 5;
            pp = new Pen(Color.LightGreen);
            pp.Width = 6;
            g.DrawLine(pp, x, y, xEnd, yEnd);
            // Create string to draw.
            drawString = "Open";

            // Create font and brush.
            drawFont = new Font("Arial", 12);
            drawBrush = new SolidBrush(Color.LightGreen);

            // Create point for upper-left corner of drawing.
            drawPoint = new PointF(x + 20, y-5 );

            // Draw string to screen.
            g.DrawString(drawString, drawFont, drawBrush, drawPoint);
            drawBrush.Dispose();
            pp.Dispose();

            //  draw vacuum line here
            if (!use.upi.pressSkip)
            {
                xVacEnd = xVacEndSearch;
                xVacStart = xVacStartSearch;
            }
            else if (use.upi.vacRunTemp > use.upi.fire2Temp || use.upi.vacSkip)
            {
                return;
            }
            else
            {
             //   xVacEnd = xVacEndSearch;
             //   xVacStart = xVacStartSearch;
                makeVacuum();
                
            }

           
            drawVacLine(g);
        }

        void drawVacLine(Graphics g)  // draw vac line from xVacStart to xVacEnd
        {
            if (xVacStart < 0 || xVacEnd < 0) return;
            int yMax = pb.Size.Height;
            Pen pp = new Pen(Color.Black);
            pp.Width = 2;
            g.DrawLine(pp, xVacStart, 5, xVacStart, yMax-5);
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
            float time = ((float)endT - (float)startT) / ((float)rate/60.0f);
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
            if (vacMode == 0)
            {
                if (tCur > (float)use.upi.vacRunTemp)
                {
                    vacMode = 1;
                    clockLimit = clock + (float)use.upi.vacRunTime;
                }
            }
            else if (vacMode == 1)
            {
                if (clock > clockLimit)
                {
                    xVacStart = xCur;
                    vacMode = 2;
                }
            }
            else if (vacMode == 2)
            {
                if (tCur > (float)use.upi.vacStopTemp)
                {
                    vacMode = 3;
                    clockLimit = clock + (float)use.upi.vacStopTime;
                }
            }
            else if (vacMode == 3)
            {
                if (clock > clockLimit)
                {
                    xVacEnd = xCur;
                    vacMode = 5;
                }
            }
            else
            {
            }
        }
        void makeVacuum()
        {
            vacMode = 0;
            xCur = xVacStartSearch;
            tCur = tVacStartSearch;
            xVacStart = -1;
            xVacEnd = xVacEndSearch;
            clock = 0.0f;
            if (!use.upi.fire1Skip)
            {
                rise(tVacStartSearch, use.upi.fire1Temp, use.upi.fire1Rate);
                hold(use.upi.fire1Temp, use.upi.fire1Time);
            }
            rise((int)tCur, use.upi.fire2Temp, use.upi.fire2Rate);
            hold(use.upi.fire2Temp, use.upi.fire2Time);
        }

    }
}
