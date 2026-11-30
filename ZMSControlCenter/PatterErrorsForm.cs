using System;
using System.Windows.Forms;

namespace E3000Communicator
{
    public partial class PatterErrorsForm : Form
    {
        public PatterErrorsForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PatterErrorsForm_Load(object sender, EventArgs e)
        {
            textBox1.Clear();
            foreach (string l in E3xF3ProgramEditorForm.patternErrors)
            {
                textBox1.AppendText(l + "\r\n");
            }
        }
    }
}
