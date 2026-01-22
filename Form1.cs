using System;
using System.Windows.Forms;

namespace LouisMannComputer
{

    public partial class mainMenu : Form
    {
        public mainMenu()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void buttonOptions_Click(object sender, EventArgs e)
        {
            optionsMenu options = new optionsMenu();
            options.Show();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            this.Hide();
            simMenuTest sim = new simMenuTest();
            sim.ShowDialog();
            sim = null;
            this.Show();

        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            helpMenu help = new helpMenu();
            help.Show();
        }

        private void buttonTest_Click(object sender, EventArgs e)
        {
            
        }
    }
}
