using System;
using System.Windows.Forms;

namespace E3000Communicator
{
    public partial class EditNameForm : Form
    {
        public EditNameForm()
        {
            InitializeComponent();
        }

        private void EditNameForm_Load(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.AppendText(E3xF3ProgramEditorForm.use.nameToString());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // String xxx = textBox1.Text+"                                                                                 ";
            String xxx = textBox1.Text;
            xxx = xxx.TrimEnd();
            xxx = xxx.TrimStart();
            xxx = xxx + "                                                                                 ";
            if (xxx.Length > 24)
            {
                xxx = xxx.Substring(0, 24);
            }
            for (int j = 0; j < 24; j++)
            {
                E3xF3ProgramEditorForm.use.name[j] = xxx[j];
            }
            this.Close();
        }

        private void EditNameForm_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void EditNameForm_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                String xxx = textBox1.Text + "                                                                                 ";
                xxx = xxx.Substring(0, 24);
                for (int j = 0; j < 24; j++)
                {
                    E3xF3ProgramEditorForm.use.name[j] = xxx[j];
                }
                this.Close();
            }
        }
    }
}
