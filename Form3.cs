using System;
using System.Windows.Forms;

namespace LouisMannComputer
{
    public partial class simMenu : Form
    {
        public simMenu()
        {
            InitializeComponent();
        }
        //Creates a settings object
        private void Form3_Load(object sender, EventArgs e)
        {
            Settings.load(); //loads the settings

        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void boxPc_Click(object sender, EventArgs e)
        {

        }

        private void buttonTitle_Click(object sender, EventArgs e)
        {

        }

        private void boxMar_Click(object sender, EventArgs e)
        {

        }

        private void boxMdr_Click(object sender, EventArgs e)
        {
        }

        private void button14_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click_1(object sender, EventArgs e)
        {
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {

        }
    }
}
