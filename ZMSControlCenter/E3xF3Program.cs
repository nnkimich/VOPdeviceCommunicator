using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace E3000Communicator
{
    [Serializable]
    public class E3xF3Program
    {
        public List<string> errors = new List<string>();
        public string textLine = "";
        public char[] name = new char[24] { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ' };
        // public int ETEMP = 450; // entry point temperature A
        // public int DR1TIME = 30; // dry close table time B
        // public int DR2RATE = 60; // fire2 temp rate C
        // public int DR2TEMP = 500; // fire2 hold temperature D
        // public int DR2TIME = 60; // fire2 hold time  E
        public int F1RATE = 10; // fire1 temp rate A
        public int F1TEMP = 100;// fire1 hold temperature B
        public int F1TIME = 1; // fire1 hold time  C
        public int F2RATE = 10; // fire2 temp rate D
        public int F2TEMP = 200; // fire2 hold temperature E
        public int F2TIME = 1; // fire2 hold time  F
        public int F3RATE = 10; // fire3 temp rate G
        public int F3TEMP = 300; // fire3 hold temperature H
        public int F3TIME = 1; // fire3 hold time  I

        public int F4RATE = 10; // fire1 temp rate J
        public int F4TEMP = 400;// fire1 hold temperature K
        public int F4TIME = 1; // fire1 hold time  L
        public int F5RATE = 10; // fire2 temp rate M
        public int F5TEMP = 500; // fire2 hold temperature N
        public int F5TIME = 1; // fire2 hold time  O
        public int F6RATE = 10; // fire3 temp rate P
        public int F6TEMP = 600; // fire3 hold temperature Q
        public int F6TIME = 1; // fire3 hold time  R

        public int COOL1RATE = 10; // fire3 temp rate P
        public int COOL2TEMP = 500; // fire3 hold temperature Q
        public int COOL1TIME = 1; // fire3 hold time  R

        public int COOL2RATE = 10; // fire3 temp rate P
        public int COOL1TEMP = 450; // fire3 hold temperature Q
        public int COOL2TIME = 1; // fire3 hold time  R

        //public int PTIME = 120; //  press time  O
        // public int C1TIME = 120; // cool1 time P
        // public int C1TEMP = 800; // cool1 temp Q
        // public int C2TIME = 30; // open table time R
        //public int VRTEMP = 1200; // vacuum run temperature S
        //public int VSTIME = 60; // vacuum stop delay time T
        //public int VSTEMP = 800; // vacuum stop temperature U
        //public int PREDRYTIME = 30; // predry time V
        //public int IDLETEMP = 300; // idle temp W
        public int cur_prog = 0;

        //public bool ETEMP_err = false;
        //public bool DR1TIME_err = false;
        //public bool DR2RATE_err = false;
        //public bool DR2TEMP_err = false;
        //public bool DR2TIME_err = false;
        public bool F1RATE_err = false;
        public bool F1TEMP_err = false;
        public bool F1TIME_err = false;
        public bool F2RATE_err = false;
        public bool F2TEMP_err = false;
        public bool F2TIME_err = false;
        public bool F3RATE_err = false;
        public bool F3TEMP_err = false;
        public bool F3TIME_err = false;
        public bool F4RATE_err = false;
        public bool F4TEMP_err = false;
        public bool F4TIME_err = false;
        public bool F5RATE_err = false;
        public bool F5TEMP_err = false;
        public bool F5TIME_err = false;
        public bool F6RATE_err = false;
        public bool F6TEMP_err = false;
        public bool F6TIME_err = false;

        public bool COOL1RATE_err = false;
        public bool COOL1TEMP_err = false;
        public bool COOL1TIME_err = false;
        public bool COOL2RATE_err = false;
        public bool COOL2TEMP_err = false;
        public bool COOL2TIME_err = false;
        //public bool PTIME_err = false;
        //public bool C1TIME_err = false;
        //public bool C1TEMP_err = false;
        //public bool C2TIME_err = false;
        //public bool VRTEMP_err = false;
        //public bool VSTIME_err = false;
        //public bool VSTEMP_err = false;
        //public bool PREDRYTIME_err = false;
        //public bool IDLETEMP_err = false;
        public bool cur_prog_err = false;
        public bool name_err = false;


        public bool skipF1 = false;
        public bool skipF2 = false;
        public bool skipF3 = false;
        public bool skipF4 = false;
        public bool skipF5 = false;
        public bool skipCOOL1 = false;
        public bool skipCOOL2 = false;
        public int check()
        {
            //this.ETEMP_err = false;
            //this.DR1TIME_err = false;
            //this.DR2RATE_err = false;
            //this.DR2TEMP_err = false;
            //this.DR2TIME_err = false;
            this.F1RATE_err = false;
            this.F1TEMP_err = false;
            this.F1TIME_err = false;
            this.F2RATE_err = false;
            this.F2TEMP_err = false;
            this.F2TIME_err = false;
            this.F3RATE_err = false;
            this.F3TEMP_err = false;
            this.F3TIME_err = false;

            this.F4RATE_err = false;
            this.F4TEMP_err = false;
            this.F4TIME_err = false;
            this.F5RATE_err = false;
            this.F5TEMP_err = false;
            this.F5TIME_err = false;
            this.F6RATE_err = false;
            this.F6TEMP_err = false;
            this.F6TIME_err = false;

            this.COOL1RATE_err = false;
            this.COOL1TEMP_err = false;
            this.COOL1TIME_err = false;
            this.COOL2RATE_err = false;
            this.COOL2TEMP_err = false;
            this.COOL2TIME_err = false;
            //this.PTIME_err = false;
            //this.C1TIME_err = false;
            //this.C1TEMP_err = false;
            //this.C2TIME_err = false;
            //this.VRTEMP_err = false;
            //this.VSTIME_err = false;
            //this.VSTEMP_err = false;
            //this.PREDRYTIME_err = false;
            //this.IDLETEMP_err = false;
            this.cur_prog_err = false;
            this.errors.Clear();
            return this.errors.Count;
        }
        public E3xF3Program()
        {

        }

        public E3xF3Program(string line)
            : this()
        {
            this.textLine = line;
            this.F1RATE = dig2(line, 30); // fire1 temp rate A
            this.F1TEMP = dig4(line, 33); // fire1 hold temperature B
            this.F1TIME = dig3(line, 38); // fire1 hold time  C

            this.F2RATE = dig2(line, 42); // fire2 temp rate D
            this.F2TEMP = dig4(line, 45); // fire2 hold temperature E
            this.F2TIME = dig3(line, 50); // fire2 hold time  F

            this.F3RATE = dig2(line, 54); // fire3 temp rate G
            this.F3TEMP = dig4(line, 57); // fire3 hold temperature H
            this.F3TIME = dig3(line, 62); // fire3 hold time  I

            this.F4RATE = dig2(line, 66); // fire1 temp rate J
            this.F4TEMP = dig4(line, 69); // fire1 hold temperature K
            this.F4TIME = dig3(line, 74); // fire1 hold time  L

            this.F5RATE = dig2(line, 78); // fire2 temp rate M
            this.F5TEMP = dig4(line, 81); // fire2 hold temperature N
            this.F5TIME = dig3(line, 86); // fire2 hold time  O

            this.F6RATE = dig2(line, 90); // fire3 temp rate P
            this.F6TEMP = dig4(line, 93); // fire3 hold temperature Q
            this.F6TIME = dig3(line, 98); // fire3 hold time  R

            this.COOL1RATE = dig2(line, 102); // fire3 temp rate S
            this.COOL1TEMP = dig4(line, 105); // fire3 hold temperature T
            this.COOL1TIME = dig3(line, 110); // fire3 hold time  U

            this.COOL2RATE = dig2(line, 114); // fire3 temp rate V
            this.COOL2TEMP = dig4(line, 117); // fire3 hold temperature W
            this.COOL2TIME = dig3(line, 122); // fire3 hold time  X
            this.cur_prog = dig3(line, 1);
            string namex = line.Substring(5, 24);
            for (int i = 0; i < 24; i++)
            {
                this.name[i] = namex[i];
            }
            int skip = dig3(line, 126);
            this.skipF1 = false;
            this.skipF2 = false;
            this.skipF3 = false;
            this.skipF4 = false;
            this.skipF5 = false;
            this.skipCOOL1 = false;
            this.skipCOOL2 = false;
            // char pp = (char)skip;
            if ((skip & 0x40) != 0)
            {
                this.skipCOOL2 = true;
            }
            if ((skip & 0x20) != 0)
            {
                this.skipCOOL1 = true;
            }
            if ((skip & 0x10) != 0)
            {
                this.skipF5 = true;
            }
            if ((skip & 0x08) != 0)
            {
                this.skipF4 = true;
            }
            if ((skip & 0x04) != 0)
            {
                this.skipF3 = true;
            }
            if ((skip & 0x02) != 0)
            {
                this.skipF2 = true;
            }
            if ((skip & 0x01) != 0)
            {
                this.skipF1 = true;
            }
        }
        public override String ToString()
        {
            String num = String.Format("  {0:D3}  ", this.cur_prog) + this.nameToString(); ;
            if (this.errors.Count == 0)
            {
                num = "  " + num;
            }
            else
            {
                num = "!!" + num;
            }
            return num;


        }
        public int checkProgram()
        {
            // this.ETEMP_err = false;
            // this.DR1TIME_err = false;
            // this.DR2RATE_err = false;
            // this.DR2TEMP_err = false;
            // this.DR2TIME_err = false;
            this.F1RATE_err = false;
            this.F1TEMP_err = false;
            this.F1TIME_err = false;
            this.F2RATE_err = false;
            this.F2TEMP_err = false;
            this.F2TIME_err = false;
            this.F3RATE_err = false;
            this.F3TEMP_err = false;
            this.F3TIME_err = false;

            this.F4RATE_err = false;
            this.F4TEMP_err = false;
            this.F4TIME_err = false;
            this.F5RATE_err = false;
            this.F5TEMP_err = false;
            this.F5TIME_err = false;
            this.F6RATE_err = false;
            this.F6TEMP_err = false;
            this.F6TIME_err = false;

            this.COOL1RATE_err = false;
            this.COOL1TEMP_err = false;
            this.COOL1TIME_err = false;
            this.COOL2RATE_err = false;
            this.COOL2TEMP_err = false;
            this.COOL2TIME_err = false;
            //this.PTIME_err = false;
            //this.C1TIME_err = false;
            //this.C1TEMP_err = false;
            //this.C2TIME_err = false;
            //this.VRTEMP_err = false;
            //this.VSTIME_err = false;
            //this.VSTEMP_err = false;
            //this.PREDRYTIME_err = false;
            //this.IDLETEMP_err = false;
            this.cur_prog_err = false;
            this.name_err = false;
            this.errors.Clear();
            if (this.cur_prog > 253)
            {
                this.errors.Add("CURPROG > 253");
                this.cur_prog_err = true;
            }

            if (this.F1RATE < 2 || this.F1RATE > 50)
            {
                this.errors.Add("2<F1RATE<50");
                this.F1RATE_err = true;
            }
            if (this.F2RATE < 2 || this.F2RATE > 50)
            {
                this.errors.Add("2<F2RATE<50");
                this.F2RATE_err = true;
            }
            if (this.F3RATE < 2 || this.F3RATE > 50)
            {
                this.errors.Add("2<F3RATE<50");
                this.F3RATE_err = true;
            }

            if (this.F4RATE < 2 || this.F4RATE > 25)
            {
                this.errors.Add("2<F4RATE<25");
                this.F4RATE_err = true;
            }
            if (this.F5RATE < 2 || this.F5RATE > 25)
            {
                this.errors.Add("2<F5RATE<25");
                this.F5RATE_err = true;
            }
            if (this.F6RATE < 2 || this.F6RATE > 25)
            {
                this.errors.Add("2<F6RATE<25");
                this.F6RATE_err = true;
            }
            if (this.COOL1RATE < 2 || this.COOL1RATE > 50)
            {
                this.errors.Add("2<COOOL1RATE<50");
                this.COOL1RATE_err = true;
            }
            if (this.COOL2RATE < 2 || this.COOL2RATE > 15)
            {
                this.errors.Add("2<COOOL2RATE<15");
                this.COOL2RATE_err = true;
            }




            if (this.F1TIME < 0 || this.F1TIME > 480)
            {
                this.errors.Add("F1TIME < 0 || F1TIME > 480");
                this.F1TIME_err = true;
            }
            if (this.F2TIME < 0 || this.F2TIME > 480)
            {
                this.errors.Add("F2TIME < 0 || F2TIME > 480");
                this.F2TIME_err = true;
            }
            if (this.F3TIME < 0 || this.F3TIME > 480)
            {
                this.errors.Add("F3TIME < 0 || F3TIME > 480");
                this.F3TIME_err = true;
            }
            if (this.F4TIME < 0 || this.F4TIME > 480)
            {
                this.errors.Add("F4TIME < 0 || F4TIME > 480");
                this.F4TIME_err = true;
            }
            if (this.F5TIME < 0 || this.F5TIME > 480)
            {
                this.errors.Add("F5TIME < 0 || F5TIME > 480");
                this.F5TIME_err = true;
            }
            if (this.F6TIME < 0 || this.F6TIME > 480)
            {
                this.errors.Add("F6TIME < 0 || F6TIME > 480");
                this.F6TIME_err = true;
            }
            if (this.COOL1TIME < 0 || this.COOL1TIME > 480)
            {
                this.errors.Add("COOL1TIME < 0 || COOL1TIME > 480");
                this.COOL1TIME_err = true;
            }
            if (this.COOL2TIME < 0 || this.COOL2TIME > 480)
            {
                this.errors.Add("COOL2TIME < 0 || COOL2TIME > 480");
                this.COOL2TIME_err = true;
            }


            if (this.F6TEMP > 1600)
            {
                this.errors.Add("F6TEMP > 1600");
                this.F6TEMP_err = true;
            }
            if (this.F1TEMP < 60)
            {
                this.errors.Add("F1TEMP < 60");
                this.F1TEMP_err = true;
            }

            if (this.F5TEMP > this.F6TEMP - 20)
            {
                this.errors.Add("F5TEMP > F6TEMP-20");
                this.F5TEMP_err = true;
            }
            if (this.F4TEMP > this.F5TEMP - 20)
            {
                this.errors.Add("F4TEMP > F5TEMP-20");
                this.F4TEMP_err = true;
            }
            if (this.F3TEMP > this.F4TEMP - 20)
            {
                this.errors.Add("F3TEMP > F4TEMP-20");
                this.F3TEMP_err = true;
            }
            if (this.F2TEMP > this.F3TEMP - 20)
            {
                this.errors.Add("F2TEMP > F3TEMP-20");
                this.F2TEMP_err = true;
            }
            if (this.F1TEMP > this.F2TEMP - 20)
            {
                this.errors.Add("F1TEMP > F2TEMP-20");
                this.F1TEMP_err = true;
            }







            string zz = "";
            for (int j = 0; j < 24; j++)
            {
                if (this.name[j] == 0x20) continue;
                if (this.name[j] < 0x30)
                {
                    zz = zz + string.Format("{0:D2}", j) + this.name[j] + "/ ";
                }

            }
            if (zz.Length != 0)
            {
                this.name_err = true;
                this.errors.Add(zz + " - bad chars");
            }
            return this.errors.Count;
        }
        // ************************************************************************

        int dig4(string line, int index) // convert 4 chars to int
        {
            int i;

            i = 0;
            i = i + (line[index] - 0x30) * 1000;
            i = i + (line[index + 1] - 0x30) * 100;
            i = i + (line[index + 2] - 0x30) * 10;
            i = i + (line[index + 3] - 0x30);
            return i;

        }
        // ************************************************************************
        // ************************************************************************

        int dig3(string line, int index) // convert 4 chars to int
        {
            int i;

            i = 0;
            i = i + (line[index] - 0x30) * 100;
            i = i + (line[index + 1] - 0x30) * 10;
            i = i + (line[index + 2] - 0x30);
            return i;

        }
        // ************************************************************************
        // ************************************************************************

        int dig2(string line, int index) // convert 2 chars to int
        {
            int i;

            i = 0;
            i = i + (line[index] - 0x30) * 10;
            i = i + (line[index + 1] - 0x30);
            return i;

        }
        // ************************************************************************
        // ************************************************************************
        void rs4(string q, int m)
        {
            this.textLine = this.textLine + q + String.Format("{0:D4}", m);
        }

        void rs3(string q, int m)
        {
            this.textLine = this.textLine + q + String.Format("{0:D3}", m);
        }

        void rs2(string q, int m)
        {
            this.textLine = this.textLine + q + String.Format("{0:D2}", m);
        }
        // ************************************************************************
        public string getTextLine()
        {
            this.textLine = "";

            rs3("P", this.cur_prog);
            this.textLine = this.textLine + "N";
            this.textLine = this.textLine + nameToString();


            rs2("A", F1RATE);
            rs4("B", F1TEMP);
            rs3("C", F1TIME);

            rs2("D", F2RATE);
            rs4("E", F2TEMP);
            rs3("F", F2TIME);


            rs2("G", F3RATE);
            rs4("H", F3TEMP);
            rs3("I", F3TIME);

            rs2("J", F4RATE);
            rs4("K", F4TEMP);
            rs3("L", F4TIME);

            rs2("M", F5RATE);
            rs4("N", F5TEMP);
            rs3("O", F5TIME);

            rs2("P", F6RATE);
            rs4("Q", F6TEMP);
            rs3("R", F6TIME);

            rs2("S", COOL1RATE);
            rs4("T", COOL1TEMP);
            rs3("U", COOL1TIME);

            rs2("V", COOL2RATE);
            rs4("W", COOL2TEMP);
            rs3("X", COOL2TIME);



            int j = 0;
            //if (skipF1 == true) j = j + 1;

            //if (skipF2 == true) j = j + 8;

            if (skipF1 == true) j = j + 1;
            if (skipF2 == true) j = j + 2;
            if (skipF3 == true) j = j + 4;
            if (skipF4 == true) j = j + 8;
            if (skipF5 == true) j = j + 16;
            if (skipCOOL1 == true) j = j + 32;
            if (skipCOOL2 == true) j = j + 64;

            rs3("Y", j);
            this.textLine = this.textLine + "#";
            return this.textLine;
        }
        // ************************************************************************
        public string nameToString()
        {
            string s = "";
            for (int i = 0; i < 24; i++)
            {
                s = s + this.name[i];
            }
            return s;
        }
        // ************************************************************************
        public static E3xF3Program clone(E3xF3Program inGames)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                IFormatter bf = new BinaryFormatter();

                bf.Serialize(ms, inGames);
                ms.Position = 0;

                return (E3xF3Program)bf.Deserialize(ms);
            }



        }
        // ************************************************************************
    }
}
