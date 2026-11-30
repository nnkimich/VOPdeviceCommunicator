using System;
using System.Windows.Forms;

namespace E3000Communicator
{
    public partial class EditInt : Form
    {
        public bool time = false;
        public int dlim = 0;
        public int ulim = 200;
        public int razred = 3;
        public int value = 100;
        static string r3 = "{0:D3}";
        static string r4 = "{0:D4}";
        public string condition;
        static string xxp;
        int val;
        string pa;
        public EditInt()
        {
            InitializeComponent();
        }

        private void EditInt_Load(object sender, EventArgs e)
        {
            E3xF3ProgramEditorForm.outInt = value;
            if (razred == 3)
            {
                xxp = r3;
            }
            else if (razred == 4)
            {
                xxp = r4;
            }
            else
            {
                xxp = "{0:D2}";
            }
            if (time == false)
            {
                textBoxDown.AppendText(String.Format(xxp, dlim));
                textBoxUP.AppendText(String.Format(xxp, ulim));
                textBoxValue.AppendText(String.Format(xxp, value));
                textBoxCondition.AppendText(condition);
            }
            else
            {
                textBoxDown.AppendText(printTime(dlim));
                textBoxUP.AppendText(printTime(ulim));
                textBoxValue.AppendText(printTime(value));
                textBoxCondition.AppendText(condition);
            }
        }
        string printTime(int tt)
        {
            return string.Format("{0:D2}:{1:D2}", tt / 60, tt % 60);
        }
        bool isd(char p)
        {
            if (p > 0x39 || p < 0x30) return false;
            return true;
        }
        int timeToInt(string xx)
        {
            int qq = 0;
            string ll = xx.Trim();
            if (ll.Length != 5) return -1;
            if (ll[2] != ':') return -1;
            if (!isd(ll[0])) return -1;
            if (!isd(ll[1])) return -1;
            if (!isd(ll[3])) return -1;
            if (!isd(ll[4])) return -1;
            qq = int.Parse(ll.Substring(0, 2)) * 60;
            qq = qq + int.Parse(ll.Substring(3, 2));
            return qq;
        }
        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (time == false)
            {
                pa = textBoxValue.Text;
                textBoxErrors.Clear();
                try
                {
                    val = Int16.Parse(pa);
                }
                catch
                {
                    textBoxErrors.AppendText("Bad syntax : " + pa);
                    return;
                }
                if (val > ulim || val < dlim)
                {
                    textBoxErrors.AppendText("Bad value  : " + pa);
                    return;
                }
                E3xF3ProgramEditorForm.outInt = val;
                this.Close();
            }
            else
            {
                pa = textBoxValue.Text;
                textBoxErrors.Clear();
                val = timeToInt(pa);
                if (val < 0)
                {
                    textBoxErrors.AppendText("Bad syntax : " + pa);
                    return;
                }
                if (val > ulim || val < dlim)
                {
                    textBoxErrors.AppendText("Bad value  : " + pa);
                    return;
                }
                E3xF3ProgramEditorForm.outInt = val;
                this.Close();
            }
        }

        private void textBoxValue_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxValue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                buttonOK_Click(this, new EventArgs());
            }
        }

        private void textBoxUP_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxDown_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
