using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        Settings settings = new Settings();
        private void Form3_Load(object sender, EventArgs e)
        {
            settings.load(); //loads the settings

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
    }
}
