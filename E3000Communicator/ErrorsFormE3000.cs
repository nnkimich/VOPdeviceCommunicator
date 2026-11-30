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
    public partial class ErrorsFormE3000 : Form
    {
        public ErrorsFormE3000()
        {
            InitializeComponent();
        }

        private void ErrorsFormE3000_Load(object sender, EventArgs e)
        {
            foreach (string sa in MainE15CommForm.errorsProgramFile)
            {
                textBoxErrors.AppendText(sa + "\r\n");
            }
        }
    }
}
