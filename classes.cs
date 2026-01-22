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
            set { clockSpeed = value; }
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

    public class Register
    {
        //Register attributes

        private int regValue; //field
        public int RegValue //property
        {
            get { return regValue; }
            set
            {
                regValue = value;
                UpdateUI();
            }
        }
        private simMenuTest menu;
        public simMenuTest Menu
        {
            get { return menu; }
            set { menu = value; }
        }
        //Register class constructor
        public Register(simMenuTest regMenu)
        {
            Menu = regMenu;
        }
        //Register methods
        public void PassValue(Register nextRegister)
        {
            nextRegister.RegValue = RegValue;
        }
        public virtual void UpdateUI() //updates the UI when a value is set to the register
        {

        }
    }
    //Derived classes from the register class
    public class PC : Register
    {
        public void Increment()
        {
            RegValue++;
        }
        public override void UpdateUI() //overrides updateui method to update label when regvalue property is set
        {
            Menu.PcLabel = Menu.cpu.NumberFormat(RegValue);
        }
        public PC(simMenuTest regMenu) : base(regMenu) //constructor
        {
        }
    }
    public class MAR : Register
    {
        public override void UpdateUI() //overrides updateui method to update label when regvalue property is set
        {
            Menu.MarLabel = Menu.cpu.NumberFormat(RegValue);
        }
        public MAR(simMenuTest regMenu) : base(regMenu) //constructor
        {
        }
    }
    public class MDR : Register
    {
        public override void UpdateUI() //overrides updateui method to update label when regvalue property is set
        {
            Menu.MdrLabel = Menu.cpu.NumberFormat(RegValue);
        }
        public MDR(simMenuTest regMenu) : base(regMenu) //constructor
        {
        }
    }
    public class CIR : Register
    {
        public override void UpdateUI() //overrides updateui method to update label when regvalue property is set
        {
            Menu.CirLabel = Menu.cpu.NumberFormat(RegValue);
        }
        public CIR(simMenuTest regMenu) : base(regMenu) //constructor
        {
        }

    }
    public class Accumulator : Register
    {
        public override void UpdateUI() //overrides updateui method to update label when regvalue property is set
        {
            Menu.AccLabel = Menu.cpu.NumberFormat(RegValue);
        }
        public Accumulator(simMenuTest regMenu) : base(regMenu) //constructor
        {
        }

    }
    public class ALU : Register
    {
        public override void UpdateUI() //overrides updateui method to update label when regvalue property is set
        {
            Menu.AluLabel = Menu.cpu.NumberFormat(RegValue);
        }
        public void Add(int variable, Register accumulator) //add method
        {
            RegValue = accumulator.RegValue;
            RegValue += variable;
            accumulator.RegValue = RegValue;
        }
        public void Subtract(int variable, Register accumulator) //subtract method
        {
            RegValue = accumulator.RegValue;
            RegValue -= variable;
            accumulator.RegValue = RegValue;
        }
        public bool IsPositive(Register accumulator)
        {
            RegValue = accumulator.RegValue;
            if (RegValue >= 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool IsZero(Register accumulator)
        {
            RegValue = accumulator.RegValue;
            if (RegValue == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public ALU(simMenuTest regMenu) : base(regMenu) //constructor
        {
        }
    }

    public class Decoder
    {
        private simMenuTest menu;
        public simMenuTest Menu
        {
            get { return menu; }
            set { menu = value; }
        }
        public void DecodeExecute(Register cir)
        {
            //Parses value of cir into instruction number and data
            int instructionNumber = Convert.ToInt32((menu.cpu.IntToString(Math.Abs(cir.RegValue))).Substring(0, 1)); ;
            int data = Convert.ToInt32((menu.cpu.IntToString(Math.Abs(cir.RegValue))).Substring(1, 3));
            menu.cpu.CurrentProcess = instructionNumber;
            switch (instructionNumber) //Choses instructions and executes code
            {
                case 0: //Halt 
                    menu.cpu.Halt();
                    break;
                case 1: //Add
                    menu.cpu.Add(data);
                    break;
                case 2: //Subtract
                    menu.cpu.Subtract(data);
                    break;
                case 3: //Store
                    menu.cpu.Store(data);
                    break;
                case 5: //Load
                    menu.cpu.Load(data);
                    break;
                case 6: //Branch always
                    menu.cpu.BranchAlways(data);
                    break;
                case 7: //Branch if 0
                    menu.cpu.BranchIfZero(data);
                    break;
                case 8: //Branch if positive
                    menu.cpu.BranchIfPositive(data);
                    break;
                case 9: //Input if data is 1, output if data is 0, output character if data = 22
                    switch (data)
                    {
                        case 1:
                            menu.cpu.Input();
                            break;
                        case 0:
                            menu.cpu.Output();
                            break;
                        case 22:
                            menu.cpu.OutputChar();
                            break;
                    }
                    break;
            }
        }
        public Decoder(simMenuTest menu)
        {
            Menu = menu;
        }
    }

    static class Settings
    {
        //settings attributes
        static private int numberBase;
        static public int NumberBase
        {
            get { return numberBase; }
            set { numberBase = value; }
        }
        static private int clockSpeed;
        static public int ClockSpeed
        {
            get { return clockSpeed; }
            set { clockSpeed = value; }
        }
        static private int memorySize;
        static public int MemorySize
        {
            get { return memorySize; }
            set { memorySize = value; }
        }
        static private int volume;
        static public int Volume
        {
            get { return volume; }
            set { volume = value; }
        }
        //This method loads the settings from the file
        static public void load()
        {
            StreamReader stream = new StreamReader("config.txt");
            NumberBase = Convert.ToInt32(stream.ReadLine());
            ClockSpeed = Convert.ToInt32(stream.ReadLine());
            MemorySize = Convert.ToInt32(stream.ReadLine());
            Volume = Convert.ToInt32(stream.ReadLine());
            stream.Close();
        }
        //This method will save the settings to the file
        static public void save(optionsMenu menu)
        {
            NumberBase = menu.TxtBase;
            ClockSpeed = menu.TxtClock;
            MemorySize = menu.TxtMemory;
            Volume = menu.TxtVolume;
            string writeText = NumberBase + "\n" + ClockSpeed + "\n" + MemorySize + "\n" + Volume;
            File.WriteAllText("config.txt", writeText);
        }
    }

    static class Compiler
    {
        private static string sourceCode; //Stores the sourcecode taken from the textbox
        public static string SourceCode
        {
            get { return sourceCode; }
            set { sourceCode = value; }
        }

        private static string[] parsedSourceCode; //The sourcecode split into indiviudual lines
        public static string[] ParsedSourceCode
        {
            get { return parsedSourceCode; }
            set { parsedSourceCode = value; }
        }

        private static int[] compiledCode; //The translation of each line of assembly 
        public static int[] CompiledCode
        {
            get { return compiledCode; }
            set { compiledCode = value; }
        }

        private static List<string> pointers; //Stores the pointers when they are defined in the code
        public static List<string> Pointers
        {
            get { return pointers; }
            set { pointers = value; }
        }
        private static List<int> pointerAddresses; //Stores the addresses of pointers when they are used in the code
        public static List<int> PointerAddresses
        {
            get { return pointerAddresses; }
            set { pointerAddresses = value; }
        }

        public static string[] Reset(string[] array) //Sets all values in an array to 0
        {
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = "0";
            }
            return array;
        }
        public static int[] Reset(int[] array) //Sets all values in an array to 0 (overload for int array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = 0;
            }
            return array;
        }

        public static void GetCode(simMenuTest menu) //Gets the code from the textbox and resets all arrays to prepare for compilation
        {
            SourceCode = menu.CodeTxt;
            ParsedSourceCode = new string[menu.cpu.MemorySize];
            ParsedSourceCode = Reset(ParsedSourceCode);
            CompiledCode = new int[menu.cpu.MemorySize];
            CompiledCode = Reset(CompiledCode);
            Pointers = new List<string>();
            PointerAddresses = new List<int>();
        }

        public static void Parse() //Splits the code into lines and stores in ParsedSourceCode
        {
            ParsedSourceCode = SourceCode.Split(Convert.ToChar("\n"));
            for (int i = 0; i < ParsedSourceCode.Length; i++)
            {
                ParsedSourceCode[i] = ParsedSourceCode[i].Replace("\r", string.Empty);
            }
        }
        public static void Load(simMenuTest menu) //Loads the compiled code into the CPU memory
        {
            for (int i = 0; i < ParsedSourceCode.Length; i++)
            {
                menu.cpu.Memory[i] = CompiledCode[i];
            }
            menu.cpu.UpdateMemUI();
        }
        public static void Compile() //Compiles Code
        {
            for (int i = 0; i < ParsedSourceCode.Length; i++) //Loops through code to find pointers
            {
                if (parsedSourceCode[i] != "/n")
                {
                    string[] line = ParsedSourceCode[i].Split(Convert.ToChar(" ")); //Splits line into individual strings
                    if (hasPointers(line)) //if there is a pointer in the code
                    {
                        Pointers.Add(line[0]); //adds word to pointer list
                        PointerAddresses.Add(i); //adds address to pointer list
                    }
                }
            }

            for (int i = 0; i < ParsedSourceCode.Length; i++) //Loops through code to replace code with instructions
            {
                string[] line = ParsedSourceCode[i].Split(Convert.ToChar(" ")); //Splits line into individual strings
                if (hasPointers(line)) //if there is a pointer in the line
                {
                    //Decides if the 3rd element in the array should be passed or not.
                    //Passed for instructions with data e.g. passed for STA and not passed for INP
                    CompiledCode[i] = selectInstructions(line[1], line.Length == 2 ? null : line[2]);
                }
                else //If there is no pointers in the line
                {
                    //Decides if the 2nd element in the array should be passed or not.
                    //Passed for instructions with data e.g. passed for STA and not passed for INP
                    CompiledCode[i] = selectInstructions(line[0], line.Length == 1 ? null: line[1]);
                }
            }
        }
    private static bool hasPointers(string[] line)
        {
         return line[0] == "INP" || line[0] == "OUT" || line[0] == "OTC" || //Checks if input is not an instruction
                line[0] == "HLT" || line[0] == "LDA" || line[0] == "STA" ||
                line[0] == "ADD" || line[0] == "SUB" || line[0] == "BRA" ||
                line[0] == "BRZ" || line[0] == "BRP" || line[0] == "DAT" ? false : true; //Returns true or false using conditional operator
        }

    private static int selectInstructions(string instruction, string data)
        {
            switch (instruction)
            {
                case "INP":
                    return 9001;
                case "OUT":
                    return 9000; 
                case "OTC":
                    return 9022;
                case "HLT":
                    return 0000;
                case "LDA":
                    return insertPointers(5, data);
                case "STA":
                    return insertPointers(3, data);
                case "ADD":
                    return insertPointers(1, data);
                case "SUB":
                    return insertPointers(2, data);
                case "BRA":
                    return insertPointers(6, data);
                case "BRZ":
                    return insertPointers(7, data);
                case "BRP":
                    return insertPointers(8, data);
                case "DAT":
                    return Convert.ToInt32(data);
            }
            return 0;
        }

    private static int insertPointers(int code, string data) //Checks the pointer list to see if the pointer has been defined and inserts it if it has
    {
        int address;
        if (Pointers.Contains(data))
        {
            address = PointerAddresses[Pointers.IndexOf(data)];
            return (code * 1000 + address); //Returns the code times 1000 so it is the most significant number of the instruction
        }
        else
        {
            address = Convert.ToInt32(data);
            return (code * 1000 + address);  //Returns the code times 1000 so it is the most significant number of the instruction
        }
    }
}

    static class FileManager
    {
        public static void SaveToFile(string code)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "txt files (*.txt)|*.txt|all files (*.)|*.";
            save.FilterIndex = 1;
            save.RestoreDirectory = true;

            if (save.ShowDialog() == DialogResult.OK)
            {
                string filename = save.FileName;
                StreamWriter writer = new StreamWriter(filename);
                writer.WriteLine(code);
                writer.Close();
            }
        }

        public static string LoadFromFile()
        {

            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "txt files (*.txt)|*.txt|all files (*.)|*.";
            open.FilterIndex = 1;
            open.RestoreDirectory = true;

            if (open.ShowDialog() == DialogResult.OK)
            {
                string filename = open.FileName;
                StreamReader reader = new StreamReader(filename);
                string code = reader.ReadToEnd();
                reader.Close();
                return code.Substring(0, code.Length - 2);
            }
            return "";
        }
    }
}