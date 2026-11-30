using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace E1000Communicator
{
    public partial class SelectForm : Form
    {
        public SelectForm()
        {
            InitializeComponent();
        }
        void makeList()
        {
            if (FormEditorUserPrograms.isMultipleSelect)
            {
                this.listBox1.SelectionMode = SelectionMode.MultiExtended;
            }
            else
            {
                this.listBox1.SelectionMode = SelectionMode.One;
            }
            this.listBox1.Items.Clear();
            for (int i = 0; i < 200; i++)
            {
              
                    this.listBox1.Items.Add(FormEditorUserPrograms.E1000P.programs[i]);
                

            }
            this.listBox1.SelectedIndex = -1;
        }
        private void SelectForm_Load(object sender, EventArgs e)
        {
            makeList();
        }

        private void buttonDeselect_Click(object sender, EventArgs e)
        {
            this.listBox1.SelectedIndex = -1;
        }

        private void buttonCansel_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void buttonDoIt_Click(object sender, EventArgs e)
        {
            if (this.listBox1.SelectedIndex == -1)
            {
                this.Close();
            }
            FormEditorUserPrograms.selectedIndexses = new List<int>();
            foreach (int x in listBox1.SelectedIndices)
            {
                FormEditorUserPrograms.selectedIndexses.Add(x);
            }
            this.Close();
        }
    }
}
