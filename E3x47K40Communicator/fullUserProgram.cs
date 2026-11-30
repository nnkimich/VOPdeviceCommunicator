using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace E3000Communicator
{
    public class fullUserProgram
    {
        public string text = "";
        public UserProgramItem[] programs = new UserProgramItem[251];
        SerialPortTest.FurnaceType furnaceModel = SerialPortTest.SerialPortTest.furnaceType;
        public int errorsCount = 0;
        public int activePrograms = 0;
        public void MakeErrorsCount()
        {
            this.errorsCount = 0;
            this.activePrograms = 0;
            for (int i = 0; i < 251; i++)
            {
                if (!this.programs[i].isEmpty)
                {
                    this.errorsCount += this.programs[i].errors.Count;
                    this.activePrograms++;
                }
                else
                {

                }
            }
        }
        public fullUserProgram()
        {
            for (int i = 0; i < 251; i++)
            {
                this.programs[i] = new UserProgramItem();
                this.programs[i].number = i;
            }
            this.MakeErrorsCount();
        }
        public void AddTextLines(List<String> textLines)
        {
            foreach (string line in textLines)
            {
                if (line.Contains("$"))
                {
                    continue;
                }
                UserProgramItem upi = new UserProgramItem(line);
                if (!upi.isEmpty && upi.furnace != SerialPortTest.FurnaceType.none && upi.furnace != this.furnaceModel)
                {
                    upi.errors.Clear();
                    UserProgramError upr = new UserProgramError(203, "Furnace type mismatch in line : " + line);
                    upi.errors.Add(upr);
                }
                this.programs[upi.number] = upi;
            }
            this.MakeErrorsCount();
        }
        public fullUserProgram(List<String> textLines)
            : this()
        {
            this.AddTextLines(textLines);
            this.MakeErrorsCount();
        }

    }

}
