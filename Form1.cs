using System;
using System.Windows.Forms;

namespace GenderSelectionApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radioMale_CheckedChanged(object sender, EventArgs e)
        {
            if (radioMale.Checked)
            {
                textBoxMessage.Text = "You selected Male";
            }
        }

        private void radioFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (radioFemale.Checked)
            {
                textBoxMessage.Text = "You selected Female";
            }
        }
    }
}
