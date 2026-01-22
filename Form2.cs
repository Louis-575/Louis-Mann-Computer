using System;
using System.Windows.Forms;

namespace LouisMannComputer
{
    public partial class optionsMenu : Form
    {
        public optionsMenu()
        {

            InitializeComponent();
        }
        private void optionsMenu_Load(object sender, EventArgs e)
        {
            Settings.load();
            displaySettings();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            //checks if inputs are integers (and other conditions) before passing to settings save method
            //will make flagged settings red
            int temp;
            bool safe = true;
            try { temp = Convert.ToInt32(txtBase.Text); }
            catch { safe = false; buttonBase.FlatAppearance.BorderColor = System.Drawing.Color.Red; }
            try { temp = Convert.ToInt32(txtClock.Text); }
            catch { safe = false; buttonClock.FlatAppearance.BorderColor = System.Drawing.Color.Red; }
            try { temp = Convert.ToInt32(txtMemory.Text); }
            catch { safe = false; buttonMemory.FlatAppearance.BorderColor = System.Drawing.Color.Red; }
            try { temp = Convert.ToInt32(txtVolume.Text); }
            catch { safe = false; buttonVolume.FlatAppearance.BorderColor = System.Drawing.Color.Red; }

            if (safe == true)
            {
                //sets setting colours back to black
                buttonBase.FlatAppearance.BorderColor = System.Drawing.Color.Black;
                buttonClock.FlatAppearance.BorderColor = System.Drawing.Color.Black;
                buttonMemory.FlatAppearance.BorderColor = System.Drawing.Color.Black;
                buttonVolume.FlatAppearance.BorderColor = System.Drawing.Color.Black;
                Settings.save(this);
            }
        }

        private void txtBase_TextChanged(object sender, EventArgs e)
        {

        }
        //Get and set methods for the text in the settings textboxes
        public int TxtBase
        {
            get
            {
                return Convert.ToInt32(txtBase.Text);
            }
            set { txtBase.Text = Convert.ToString(value); }
        }
        public int TxtClock
        {
            get
            {
                return Convert.ToInt32(txtClock.Text);
            }
            set { txtClock.Text = Convert.ToString(value); }
        }
        public int TxtMemory
        {
            get
            {
                return Convert.ToInt32(txtMemory.Text);
            }
            set { txtMemory.Text = Convert.ToString(value); }
        }
        public int TxtVolume
        {
            get
            {
                return Convert.ToInt32(txtVolume.Text);
            }
            set { txtVolume.Text = Convert.ToString(value); }
        }
        void displaySettings()
        {
            TxtBase = Settings.NumberBase;
            TxtClock = Settings.ClockSpeed;
            TxtMemory = Settings.MemorySize;
            TxtVolume = Settings.Volume;
        }
    }
}
