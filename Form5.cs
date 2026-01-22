using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LouisMannComputer
{
    public partial class simMenuTest : Form
    {
        public simMenuTest()
        {
            InitializeComponent();
        }
        //global attributes
        public CPU cpu; //creates cpu object
        List<Button> memoryButtons = new List<Button>(); //created list of buttons for memory

        private void Form5_Load(object sender, EventArgs e)
        {
            Settings.load(); //loads settings
            cpu = new CPU(this); //constructs cpu
            cpuClock.Interval = (1000 / cpu.ClockSpeed); //sets the clock speed of the timer
            for (int i = 0; i < cpu.MemorySize; i++) //Loops through the size of the memory
            {
                Button button = new Button(); //Creates a button and adds attributes to it
                button.Name = ("memorylabel" + Convert.ToString(i));
                button.Text = (Convert.ToString(i) + "\n0000");
                button.Font = new Font("Consolas", 12);
                button.TextAlign = ContentAlignment.MiddleCenter;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 3;
                button.FlatAppearance.BorderColor = System.Drawing.Color.Black;
                //button.AutoSize = true;
                button.AutoSize = false;
                button.Size = new Size(70, 55);
                button.Margin = new Padding(3, 3, 3, 3);
                button.Click += button_Click; //Allows for the button to run code when clicked
                memoryButtons.Add(button);
                this.flowContainerRam.Controls.Add(button); //Adds the button to the flow container
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        
        private void flowContainerRam_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void containerBorderMar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void labelMarValue_Click(object sender, EventArgs e)
        {

        }

        //sets the cpu running to true and starts the clock
        private void buttonRun_Click(object sender, EventArgs e)
        {
            cpu.IsRunning = true;
            cpu.WaitingForInput = false;
            cpuClock.Enabled = true;
            
        }



        private void cpuClock_Tick(object sender, EventArgs e) //all cpu running code goes here
        {
                cpu.Fetch(this);
                cpu.DecodeExecute(this);
            if (cpu.IsRunning == false || cpu.WaitingForInput == true) //Checks if the CPU is running and if the CPU is waiting for input
            {
                cpuClock.Enabled = false; //Turns the clock off
            }
                cpu.CycleNumber++; //Increments the cycle number
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            FileManager.SaveToFile(CodeTxt);
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            CodeTxt = FileManager.LoadFromFile();
        }

        private void button_Click(object sender, EventArgs e)
        {
            var button = (Button)sender; 
            button.FlatAppearance.BorderColor = System.Drawing.Color.Red;
        }

        private void containerIO_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void buttonInput_Click(object sender, EventArgs e) //Event for input button
        {
            
        }
        //Get and set methods for controls in the form
        public List<Button> MemoryButtons
        {
            get { return memoryButtons; }
            set { memoryButtons = value; }
        }
        public string PcLabel
        {
            get { return labelPcValue.Text; }
            set { labelPcValue.Text = value; }
        }
        public string MarLabel
        {
            get { return labelMarValue.Text; }
            set { labelMarValue.Text = value; }
        }
        public string MdrLabel
        {
            get { return labelMdrValue.Text; }
            set { labelMdrValue.Text = value; }
        }
        public string CirLabel
        {
            get { return labelCirValue.Text; }
            set { labelCirValue.Text = value; }
        }
        public string AluLabel
        {
            get { return labelAluValue.Text; }
            set { labelAluValue.Text = value; }
        }
        public string AccLabel
        {
            get { return labelAccValue.Text; }
            set { labelAccValue.Text = value; }
        }
        public string OutputTxt
        {
            get { return txtOutput.Text; }
            set { txtOutput.Text = value; }
        }
        public string InputTxt
        {
            get { return txtInput.Text; }
            set { txtInput.Text = value; }
        }
        public string CyclesLabel
        {
            get { return labelCyclesValue.Text; }
            set { labelCyclesValue.Text = value; }
        }
        public string StatusLabel
        {
            get { return labelStatusValue.Text; }
            set { labelStatusValue.Text = value; }
        }
        public string CodeTxt
        {
            get { return txtCode.Text; }
            set { txtCode.Text = value; }
        }
        private void buttonTitle_Click(object sender, EventArgs e)
        {

        }

        private void buttonRam_Click(object sender, EventArgs e) //Compiles and Loads Code to RAM
        {
            if (cpu.IsRunning == false && cpu.WaitingForInput == false) //Checks if CPU is running or waiting for input
            {
                cpu.Pc.RegValue = 0;
                cpu.Accumulator.RegValue = 0;
                OutputTxt = "";
                cpu.ResetMem();
                Compiler.GetCode(this);
                Compiler.Parse();
                Compiler.Compile();
                Compiler.Load(this);
            }
        }

        private void containerMain_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        public void TempCodeLoad() //Temporary method to load code into the RAM
        {
            string[] codeArray = txtCode.Text.Split(Convert.ToChar("\n"));
            
            for (int i = 0; i < codeArray.Length; i++)
            {
                cpu.Memory[i] = Convert.ToInt32(codeArray[i].Replace("\r", string.Empty));
            }
            cpu.UpdateMemUI();
        }

        private void buttonStop_Click(object sender, EventArgs e) //Stops CPU, opposite to run
        {
            cpu.WaitingForInput = false;
            cpu.IsRunning = false;
            cpuClock.Enabled = false;
        }

        private void buttonReset_Click(object sender, EventArgs e) //Resets CPU
        {
            if (cpu.IsRunning == false && cpu.WaitingForInput == false) //Checks if CPU is running or waiting for input
            {
                cpu.Pc.RegValue = 0;
                cpu.Accumulator.RegValue = 0;
                
                OutputTxt = "";
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {

        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            helpMenu help = new helpMenu();
            help.Show();
        }

        private void containerInputTextBorder_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonInput2_Click(object sender, EventArgs e)
        {
            cpu.Accumulator.RegValue = Convert.ToInt32(txtInput.Text); //Puts text in input box into the Accumulator
            //Stops the CPU from waiting and re-enables the clock
            cpu.WaitingForInput = false;
            cpuClock.Enabled = true;
        }
    }
}
