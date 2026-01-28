using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Runtime.Remoting.Messaging;
using System.Windows.Forms;



namespace LouisMannComputer
{
     public class CPU
    {
        //CPU attributes
        private int clockSpeed;
        public int ClockSpeed
        {
            get { return clockSpeed; }
            set
            {
                clockSpeed = value;
            }
        }
        private int memorySize;
        public int MemorySize
        {
            get { return memorySize; }
            set { memorySize = value; }
        }
        private int numberBase;
        public int NumberBase
        {
            get { return numberBase; }
            set { numberBase = value; }
        }
        private int[] memory;
        public int[] Memory
        {
            get { return memory; }
            set { memory = value; }
        }
        private bool isRunning;
        public bool IsRunning
        {
            get { return isRunning; }
            set
            {
                isRunning = value;
                if (value == true)
                {
                    menu.StatusLabel = "On";
                }
                else
                {
                    menu.StatusLabel = "Off";
                };
            }
        }
        private bool waitingForInput;
        public bool WaitingForInput
        {
            get { return waitingForInput; }
            set
            {
                waitingForInput = value;
                if (value == true)
                {
                    menu.StatusLabel = "INP";
                }
                else
                {
                    menu.StatusLabel = "On";
                };
            }
        }
        private int cycleNumber;
        public int CycleNumber
        {
            get { return cycleNumber; }
            set
            {
                cycleNumber = value;
                menu.CyclesLabel = NumberFormat(value);
            }
        }
        private int currentProcess;
        public int CurrentProcess
        {
            get { return currentProcess; }
            set { currentProcess = value; }
        }
        private simMenuTest menu;
        public simMenuTest Menu
        {
            get { return menu; }
            set { menu = value; }
        }
        //CPU attributes for register objects
        private Register mar;
        public Register Mar
        {
            get { return mar; }
            set { mar = value; }
        }
        private Register mdr;
        public Register Mdr
        {
            get { return mdr; }
            set { mdr = value; }
        }
        private Register cir;
        public Register Cir
        {
            get { return cir; }
            set { cir = value; }
        }
        private Accumulator accumulator;
        public Accumulator Accumulator
        {
            get { return accumulator; }
            set { accumulator = value; }
        }
        private PC pc;
        public PC Pc
        {
            get { return pc; }
            set { pc = value; }
        }
        private ALU alu;
        public ALU Alu
        {
            get { return alu; }
            set { alu = value; }
        }
        private Decoder cpuDecoder;
        public Decoder CpuDecoder
        {
            get { return cpuDecoder; }
            set { cpuDecoder = value; }
        }
        //CPU class constructor (uses a settings object to set values)
        public CPU(simMenuTest cpuMenu)
        {
            Menu = cpuMenu;
            ClockSpeed = Settings.ClockSpeed;
            MemorySize = Settings.MemorySize;
            NumberBase = Settings.NumberBase;
            Memory = new int[Settings.MemorySize];
            IsRunning = false;
            WaitingForInput = false;
            Mar = new MAR(cpuMenu);
            Mdr = new MDR(cpuMenu);
            Cir = new CIR(cpuMenu);
            Accumulator = new Accumulator(cpuMenu);
            Pc = new PC(cpuMenu);
            Alu = new ALU(cpuMenu);
            CpuDecoder = new Decoder(cpuMenu);
            CycleNumber = 0;
        }
        //CPU methods

        public void ResetMem() //sets everything in the memory array to 0
        {
            for (int i = 0; i < Memory.Length; i++)
            {
                Memory[i] = 0;
            }
        }
        public void UpdateMemUI() //Updates the buttons to set the memory labels to the values of the memory
        {
            for (int i = 0; i < Memory.Length; i++)
            {
                Menu.MemoryButtons[i].Text = (Convert.ToString(i) + "\n" + NumberFormat(Memory[i]));
            }
        }
        public void ResetReg() //sets every register in the CPU to 0
        {
            Mar.RegValue = 0;
            Mdr.RegValue = 0;
            Cir.RegValue = 0;
            Accumulator.RegValue = 0;
            Pc.RegValue = 0;
            Alu.RegValue = 0;
        }
        public string NumberFormat(int num) //Selects which number format to use based on what is stored in NumberBase
        {
            switch (NumberBase)
            {
                case (2):
                    return IntToBinary(num);
                case (16):
                    return IntToHex(num);
                default:
                    return IntToString(num);
            }
        }
        public string IntToString(int num) //converts an integer into a 4 digit string of denary
        {
            if (num >= 0) //checks if number is positive so that it can format the sign
            {
                return ("0000" + num).Substring(Convert.ToString(num).Length, 4);
            }
            else
            {
                return "-" + ("0000" + (num * -1)).Substring(Convert.ToString(num).Length - 1, 4);
            }

        }
        public string IntToBinary(int num) //converts an integer into a 16 digit string of binary
        {
            //if (num >= 0) //checks if number is positive so that it can format the sign
            //{
                return ("0000000000000000" + Convert.ToString(num, 2)).Substring(Convert.ToString(num, 2).Length, 16);
            //}
            //else
            //{
            //    return "-" + ("0000000000000000" + Convert.ToString(num, 2)).Substring(Convert.ToString(num, 2).Length - 1, 16);
            //}

        }
        public string IntToHex(int num) //converts an integer into a 4 digit string of hex
        {
            //if (num >= 0) //checks if number is positive so that it can format the sign
            //{
                return ("0000" + (Convert.ToString(num, 16)).ToUpper()).Substring(Convert.ToString(num, 16).Length, 4);
            //}
            //else
            //{
            //    return "-" + ("0000" + (Convert.ToString(num, 16)).ToUpper()).Substring(Convert.ToString(num, 16).Length - 1, 4);
            //}
        }
        public void GetRam(Register mar) //Used to get a value from RAM using the MAR
        {
            mdr.RegValue = Memory[mar.RegValue];
        }
        public void SetRam(Register mar, Register mdr) //Used to get a set from RAM using the MAR and MDR
        {
            Memory[mar.RegValue] = mdr.RegValue;
            UpdateMemUI();
        }
        public void Input() //Stops the CPU so a value can be input
        {
            this.WaitingForInput = true;
        }
        public void Output() //Outputs the number stored in the accumulator
        {
            menu.OutputTxt += Environment.NewLine + NumberFormat(Accumulator.RegValue);
        }
        public void OutputChar() //Outputs the number stored in the accumulator as an ascii character
        {
            menu.OutputTxt += Convert.ToChar(Accumulator.RegValue);
        }
        public void Halt() //Stops the CPU
        {
            IsRunning = false;
        }
        public void Add(int data) //Adds the number in position in RAM to accumulator
        {
            Mar.RegValue = data;
            GetRam(Mar); //Loads value of memory position
            Alu.Add(Mdr.RegValue, Accumulator);
        }
        public void Subtract(int data)  //Subtracts the number in position in RAM to accumulator
        {
            Mar.RegValue = data;
            GetRam(menu.cpu.Mar); //Loads value of memory position
            Alu.Subtract(Mdr.RegValue, Accumulator);
        }
        public void Store(int data) //Stores value stored in accumulator in position in RAM
        {
            Accumulator.PassValue(Mdr);
            Mar.RegValue = data;
            SetRam(Mar, Mdr); //uses SetRam method after setting mar and mdr values
        }
        public void Load(int data) //Loads value from position in RAM to the accumulator
        {
            Mar.RegValue = data;
            GetRam(Mar); //uses GetRam method after setting mar values
            Mdr.PassValue(Accumulator);
        }
        public void BranchAlways(int data) //Branches to memory positon
        {
            Pc.RegValue = data; //set PC value to data
        }
        public void BranchIfZero(int data)
        {
            if (Alu.IsZero(Accumulator)) //uses the ALU to decide if the accumulators value is 0
            {
                Pc.RegValue = data;
            }
        }
        public void BranchIfPositive(int data)
        {
            if (Alu.IsPositive(Accumulator)) //uses the ALU to decide if the accumulators value is > 0
            {
                Pc.RegValue = data;
            }
        }
        public void Fetch(simMenuTest sim) //The first stage of the FDE cycle
        {
            //passing values and incrementing pc
            pc.PassValue(mar);
            pc.Increment();
            GetRam(mar);
            mdr.PassValue(cir);
        }
        public void DecodeExecute(simMenuTest sim) //Passes the CIR value to the decoder which 
        {
            cpuDecoder.DecodeExecute(cir);
        }
    }

}