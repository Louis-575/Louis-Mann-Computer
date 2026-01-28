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

}