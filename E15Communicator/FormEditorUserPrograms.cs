using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace E15Communicator
{
    public partial class FormEditorUserPrograms : Form
    {
        public  fullUserProgram E1000P = new fullUserProgram();
        public FormEditorUserPrograms()
        {
            InitializeComponent();
            E1000P.programs[0].isEmpty = false;
            E1000P.programs[0].setName("000Programs");
            if (MainE15CommForm.sendProgramFile.Count != 0)
            {
                E1000P = new fullUserProgram(MainE15CommForm.sendProgramFile);
                this.listBoxSourcePrograms.Items.Clear();
                for (int i = 0; i < 100; i++)
                {
                    this.listBoxSourcePrograms.Items.Add(E1000P.programs[i]);

                }
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            E1000P.programs[1].idleTemp++;
            this.listBoxSourcePrograms.Refresh();
           // this.listBoxSourcePrograms.Items[1] = E1000P.programs[1];
           
        }

    }
}
