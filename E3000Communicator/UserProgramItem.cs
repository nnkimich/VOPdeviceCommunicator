using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SerialPortTest;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

namespace E3000Communicator
{
    [Serializable]
    public class UserProgramItem
    {
        public SerialPortTest.FurnaceType furnace = SerialPortTest.FurnaceType.none;
        public string text = "";
        public bool isEmpty = true;
        public char[] name = new char[24] { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ' };
        public int idleTemp = 300;
        public int preDryTime = 0;
        public string preDryTimeText = "00:00";
        public int entryTemp = 500;
        public int dry1Time = 0;
        public string dry1TimeText = "00:00";

        public bool dry2Skip = true;
        public int fire1Rate = 50;
        public int fire1Temp = 600;
        public int fire1Time = 0;
        public string fire1TimeText = "00:00";
        public bool fire1Skip = false;
        public int fire2Rate = 60;
        public int fire2Temp = 955;
        public int fire2Time = 60;
        public string fire2TimeText = "01:00";
        public int cool1Temp = 800;
        public int cool1Time = 0;
        public string cool1TimeText = "00:00";
        public bool cool1Skip = false;
        public int cool2Time = 0;
        public string cool2TimeText = "00:00";
        public int vacRunTemp = 600;
        public int vacRunTime = 0;
        public string vacRunTimeText = "00:00";
        public int vacStopTemp = 1500;
        public int vacStopTime = 0;
        public string vacStopTimeText = "00:00";
        public int vacLevel = 800;
        public bool vacSkip = false;
        public int pressTime = 0;
        public string pressTimeText = "00:00";
        public int pressRate = 20;
        public int stopSpeed = 300;
        public bool pressSkip = false;
        public int number = 0;
        public string originalLine = "";
        public string textLine = "";
        public List<UserProgramError> errors = new List<UserProgramError>();
        public static string E10pattern = "Pxx N=aaaaaaaa IDTP=xxxx PRTM=xx:xx DRTP=xxxx DRTM=xx:xx FRS=xxx FTP=xxxx FTM=xx:xx C1TM=xx:xx C2TM=xx:xx VL=xxx VRTP=xxxx VRTM=xx:xx VSTP=xxxx VSTM=xx:xx#";
        public static string E1000pattern = "xxx IDTP=xxxx PRTM=xx:xx D1TP=xxxx D1TM=xx:xx D2RS~xxx D2TP=xxxx D2TM=xx:xx F1RS~xxx F1TP=xxxx F1TM=xx:xx F2RS=xxx F2TP=xxxx F2TM=xx:xx C1TP~xxxx C1TM=xx:xx C2TM=xx:xx VL~xxx VRTP=xxxx VRTM=xx:xx VSTP=xxxx VSTM=xx:xx N=aaaaaaaa PR=xx PTM~xx:xx PSTM=xxxx#";
        public static string E3000pattern = "PxxxNaaaaaaaaaaaaaaaaaaaaaaaaTIxxxxVSxxxxTExxxxVDxxxxRAxxxTAxxxxVAxxxxRBxxxTBxxxxVBxxxxVPxxxxTCxxxxVCxxxxVOxxxxTQxxxxTWxxxxVWxxxxSx#";
        string pr232_ms(int val)
        {
            string s = "";
            int qq;
            qq = val / (60);
            s = s + pr232digit(qq, 2);
            s = s + (":");
            qq = val % (60);
            s = s + pr232digit(qq, 2);
            return s;
        }
        string pr232digit(int val, int num)
        {
            if (num == 3)
            {
                return string.Format("{0:000}", val);
            }
            else if (num == 4)
            {
                return string.Format("{0:0000}", val);
            }
            return string.Format("{0:00}", val);
        }
        public string getTextLine()
        {
            string s = "P";

            {
                int j = 0;

                if (this.fire1Skip) j = j + 1;
                if (this.pressSkip) j = j + 2;
                if (this.cool1Skip) j = j + 4;


                s = s + pr232digit(this.number, 3);
                s = s + ("N");
                for (int i = 0; i < 24; i++) s = s + this.name[i];

                s = s + ("TI"); // idle temp
                s = s + pr232digit(this.idleTemp, 4);

                s = s + ("VS"); // predry time
                s = s + pr232digit(this.preDryTime, 4);

                s = s + ("TE"); // entry temp
                s = s + pr232digit(this.entryTemp, 4);

                s = s + ("VD"); // dry1 time
                s = s + pr232digit(this.dry1Time, 4);

                s = s + ("RA"); // fire1 rate
                s = s + pr232digit(this.fire1Rate, 3);

                s = s + ("TA"); // fire1 temp
                s = s + pr232digit(this.fire1Temp, 4);

                s = s + ("VA"); // fire1 time
                s = s + pr232digit(this.fire1Time, 4);

                s = s + ("RB"); // fire2 rate
                s = s + pr232digit(this.fire2Rate, 3);

                s = s + ("TB"); // fire2 temp
                s = s + pr232digit(this.fire2Temp, 4);

                s = s + ("VB"); // fire2 time
                s = s + pr232digit(this.fire2Time, 4);

                s = s + ("VP"); // press time
                s = s + pr232digit(this.pressTime, 4);

                s = s + ("TC"); // cool1 temp
                s = s + pr232digit(this.cool1Temp, 4);

                s = s + ("VC"); // cool1 time
                s = s + pr232digit(this.cool1Time, 4);

                s = s + ("VO"); // cool2 time
                s = s + pr232digit(this.cool2Time, 4);

                s = s + ("TQ"); // vac run temp
                s = s + pr232digit(this.vacRunTemp, 4);

                s = s + ("TW"); // vac stop temp
                s = s + pr232digit(this.vacStopTemp, 4);

                s = s + ("VW"); // vac stop time
                s = s + pr232digit(this.vacStopTime, 4);

                s = s + "S";
                s = s + string.Format("{0:0}",j);
                s = s + "#";

            }
            return s;
        }
        public  string timeToString(int time)
        {
            return String.Format("{0:D2}:{1:D2}", time / 60, time % 60);
        }
        public void checkForErrors()
        {
            this.errors.Clear();

            {








                if ((this.idleTemp < 150) || (this.idleTemp > this.entryTemp - 20))
                {
                    UserProgramError upr = new UserProgramError(131, "Idle temp error (<150 or >entryTemp-20) IdleTemp= "
                        + this.idleTemp + " EntryTemp= " + this.entryTemp);
                    this.errors.Add(upr);
                }
                if ((this.idleTemp > 700) )
                {
                    UserProgramError upr = new UserProgramError(131, "Idle temp error (>700) IdleTemp= "
                        + this.idleTemp + " Idle Temp= " + this.idleTemp);
                    this.errors.Add(upr);
                }
                if ((this.entryTemp > 750))
                {
                    UserProgramError upr = new UserProgramError(131, "Entry temp error (>750) IdleTemp= "
                        + this.idleTemp + " EntryTemp= " + this.entryTemp);
                    this.errors.Add(upr);
                }
                if (this.entryTemp < 325)
                {
                    UserProgramError upr = new UserProgramError(120, "Entry temp error (<325) IdleTemp= "
                        + this.idleTemp + " EntryTemp= " + this.entryTemp);
                    this.errors.Add(upr);
                }
                if (this.entryTemp < this.idleTemp + 20)
                {
                    UserProgramError upr = new UserProgramError(121, "Entry temp error (<IdleTemp+20) IdleTemp= "
                        + this.idleTemp + " EntryTemp= " + this.entryTemp);
                    this.errors.Add(upr);
                }
                if (this.entryTemp > this.fire1Temp - 20)
                {
                    UserProgramError upr = new UserProgramError(122, "Entry temp error (ETEMP>F1TEMP-20) Fire1Temp= "
                        + this.fire1Temp + " EntryTemp= " + this.entryTemp);
                    this.errors.Add(upr);
                }

                if ((this.fire1Rate < 30) || (this.fire1Rate > 200))
                {
                    UserProgramError upr = new UserProgramError(124, "Fire1 Rate error (<30 or >200) Fire1Rate= "
                        + this.fire1Rate);
                    this.errors.Add(upr);
                }
                if ((this.fire2Rate < 30) || (this.fire2Rate > 200))
                {
                    UserProgramError upr = new UserProgramError(125, "Fire2 Rate error (<30 or >200) Fire2Rate= "
                        + this.fire2Rate);
                    this.errors.Add(upr);
                }

                if (this.fire1Temp > this.fire2Temp - 20)
                {
                    UserProgramError upr = new UserProgramError(127, "Fire1 temp error (Fire1 Temp > Fire2Temp-20) Fire1Temp= "
                        + this.fire1Temp + " Fire2Temp= " + this.fire2Temp);
                    this.errors.Add(upr);
                }
                if (this.fire2Temp > 1150)
                {
                    UserProgramError upr = new UserProgramError(128, "Fire2 temp error (Fire2 Temp > 1150) Fire2Temp= "
                        + this.fire2Temp);
                    this.errors.Add(upr);
                }
                if (this.cool1Temp < 300)
                {
                    UserProgramError upr = new UserProgramError(129, "Cool1 temp error (Coo11 Temp < 300) Cool1Temp= "
                        + this.cool1Temp + " EntryTemp= " + this.entryTemp);
                    this.errors.Add(upr);
                }
                if (this.cool1Temp > 1150)
                {
                    UserProgramError upr = new UserProgramError(130, "Cool1 temp error (Coo11 Temp > 1150) Cool1Temp= "
                        + this.cool1Temp + " Fire2Temp= " + this.fire2Temp);
                    this.errors.Add(upr);
                }
                if (this.vacLevel > 971)
                {
                    UserProgramError upr = new UserProgramError(133, "Vacuum Level error (VacLev Temp > 971) VacLev= "
                        + this.vacLevel);
                    this.errors.Add(upr);
                }
                if (this.vacLevel < 100)
                {
                    UserProgramError upr = new UserProgramError(134, "Vacuum Level error (VacLev Temp < 400) VacLev= "
                        + this.vacLevel);
                    this.errors.Add(upr);
                }
                if ((this.pressRate < 20) || (this.pressRate > 22))
                {
                    UserProgramError upr = new UserProgramError(135, "Press Rate error (<20 or >29) PressRate= "
                        + this.pressRate);
                    this.errors.Add(upr);
                }
                if (this.stopSpeed > 999)
                {
                    UserProgramError upr = new UserProgramError(137, "Press Stop Speed error (StopSpeed > 999) StopSpeed= "
                        + this.stopSpeed);
                    this.errors.Add(upr);
                }
                if (this.vacRunTemp > 1250)
                {
                    UserProgramError upr = new UserProgramError(148, "Vac Run Temp error (Vac run Temp > 1250) Vac Run Temp= "
                        + this.vacRunTemp);
                    this.errors.Add(upr);
                }
                if (this.vacStopTemp > 1250)
                {
                    UserProgramError upr = new UserProgramError(147, "Vac Stop Temp error (Vac Stop Temp > 1250) Vac Stop Temp= "
                        + this.vacStopTemp);
                    this.errors.Add(upr);
                }

                if (this.cool2Time < 5)
                {
                    UserProgramError upr = new UserProgramError(147, "Open Time Error (Open Time <00:05) Open time= "
                        + timeToString(this.cool2Time));
                    this.errors.Add(upr);
                }
                if (this.dry1Time < 5)
                {
                    UserProgramError upr = new UserProgramError(147, "Close Time Error (Close Time <00:05) Close time= "
                        + timeToString(this.dry1Time));
                    this.errors.Add(upr);
                }

                if (this.pressTime < 120)
                {
                    UserProgramError upr = new UserProgramError(147, "Press Time Error (Press Time <02:00) Press time= "
                        + timeToString(this.pressTime));
                    this.errors.Add(upr);
                }

                checkTimeFormat(this.preDryTimeText, "PREDRY TIME");
                checkTimeFormat(this.dry1TimeText, "CLOSE TIME");
                checkTimeFormat(this.fire1TimeText, "FIRE1 TIME");
                checkTimeFormat(this.fire2TimeText, "FIRE2 TIME");
                checkTimeFormat(this.pressTimeText, "PRESS TIME");
                checkTimeFormat(this.cool1TimeText, "COOL1 TIME");
                checkTimeFormat(this.cool2TimeText, "OPEN TIME");
                checkTimeFormat(this.vacRunTimeText, "VACUUM RUN TIME");
                checkTimeFormat(this.vacStopTimeText, "VACUUM STOP TIME");





            }

        }
        public string nameToString()
        {
            string s = "";
            for (int i = 0; i < 24; i++)
            {
                s = s + this.name[i];
            }
            return s;
        }
        public override String ToString()
        {
            String num = String.Format("{0:D2}  ", this.number);
            if (!this.isEmpty)
            {
                if (this.errors.Count != 0)
                {
                    num = num + "ERRORS : ";
                    foreach (UserProgramError upr in this.errors)
                    {
                        num = num + String.Format("{0:D3}", upr.ID) + "  ";
                    }
                }
                else
                {
                    num = num + this.nameToString();
                }
                return num;
            }
            return "---- " + num + this.nameToString();
        }
        public void setName(string s)
        {
            int i;
            for (i = 0; i < 24; i++)
            {
                this.name[i] = ' ';
            }
            int j = 24;
            if (s.Length < 24)
            {
                j = s.Length;
            }
            for (i = 0; i < j; i++)
            {
                this.name[i] = s[i];
            }
        }
        public static UserProgramItem clone(UserProgramItem inGames)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                IFormatter bf = new BinaryFormatter();

                bf.Serialize(ms, inGames);
                ms.Position = 0;

                return (UserProgramItem)bf.Deserialize(ms);
            }



        }
        public UserProgramItem()
        {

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
        public UserProgramItem(string line)
            : this()
        {
            String pattern = null;

            if (line.Length == E3000pattern.Length)
            {
                this.furnace = SerialPortTest.FurnaceType.E1000;
                pattern = E3000pattern;
            }
            else
            {
                UserProgramError upr = new UserProgramError(200, "Program line bad length : " + line);
                this.errors.Clear();
                this.errors.Add(upr);
                return;
            }
            for (int i = 0; i < pattern.Length; i++)
            {
                if (pattern[i] == 'a')
                {
                    continue;
                }
                if (pattern[i] == 'x' && Char.IsDigit(line[i]))
                {
                    continue;
                }
                if (pattern[i] == line[i])
                {
                    continue;
                }
                if (pattern[i] == '~' && (line[i] == '=' || line[i] == '~'))
                {
                    continue;
                }
                UserProgramError upr = new UserProgramError(201, "Program line bad symbol [" + i + "] : " + line);
                //        this.errors.Clear();
                this.errors.Add(upr);
                return;
            }

            int index = 0, j = 0;
            this.number = dig3(line, 1);
            index = line.IndexOf("N") + 1;
            for (j = 0; j < 24; j++)
            {
                this.name[j] = line[index + j];
            }




            this.idleTemp = get4bytes(line, "TI");
            this.preDryTime = getTime(line, "VS", this.preDryTimeText);
            this.vacRunTime = 0;
            this.vacRunTimeText = "00:00";
            this.vacStopTime = getTime(line, "VW", this.vacStopTimeText);
            this.vacRunTemp = get4bytes(line, "TQ");
            this.vacStopTemp = get4bytes(line, "TW");
            this.cool1Time = getTime(line, "VC", this.cool1TimeText);
            this.cool2Time = getTime(line, "VO", this.cool2TimeText);

            this.cool1Temp = get4bytes(line, "TC");

            this.dry1Time = getTime(line, "VD", this.dry1TimeText);
            this.entryTemp = get4bytes(line, "TE");
            this.fire2Rate = get3bytes(line, "RB");
            this.fire2Temp = get4bytes(line, "TB");
            this.fire2Time = getTime(line, "VB", this.fire2TimeText);


            this.fire1Rate = get3bytes(line, "RA");
            this.fire1Temp = get4bytes(line, "TA");
            this.fire1Time = getTime(line, "VA", this.fire1TimeText);

          
           
            this.pressTime = getTime(line, "VP", this.pressTimeText);
            int skips=Int16.Parse(line.Substring(line.Length-2,1));

            if ((skips & 1) == 1)
            {
                this.fire1Skip = true;
            }
            else
            {
                this.fire1Skip = false;
            }

            if ((skips & 2) == 2)
            {
                this.pressSkip = true;
            }
            else
            {
                this.pressSkip = false;
            }

            if ((skips & 4) == 4)
            {
                this.cool1Skip = true;
            }
            else
            {
                this.cool1Skip = false;
            }

            this.checkForErrors();
            this.isEmpty = false;
            this.originalLine = line;
            if (this.errors.Count == 0)
            {
                this.textLine = this.getTextLine();
                if (!this.originalLine.Equals(this.textLine))
                {
                    /*
                    if (this.textLine.Length != this.originalLine.Length)
                    {
                        MainE15CommForm.error("Not equals length of text lines", 122);
                    }
                    for (int k = 0; k < this.textLine.Length; k++)
                    {
                        char ct = this.textLine[k];
                        char co = this.originalLine[k];
                        if (co != ct)
                        {
                            MainE15CommForm.error("Not equals length of text lines", 122);
                        }
                    }
                    */
                    MainE15CommForm.error("Bad equals of text lines", 122);


                }
            }

            //   PR=xx PTM~xx:xx PSTM=xxxx#";


        }
        public void checkTimeFormat(string time, string message)
        {
            int min = Int16.Parse(time.Substring(0, 2));
            if (min > 59)
            {
                UserProgramError upr = new UserProgramError(140, message + "  : time format error in minutes");
                this.errors.Add(upr);
            }
            min = Int16.Parse(time.Substring(3, 2));
            if (min > 59)
            {
                UserProgramError upr = new UserProgramError(141, message + "  : time format error in seconds");
                this.errors.Add(upr);
            }
        }
        public static int get2bytes(string line, string param)
        {
            int index = 0, outInt = 0;
            index = line.IndexOf(param);
            outInt = int.Parse(line.Substring(index + param.Length, 2));
            return outInt;
        }
        public static int get3bytes(string line, string param)
        {
            int index = 0, outInt = 0;
            index = line.IndexOf(param);
            outInt = int.Parse(line.Substring(index + param.Length, 3));
            return outInt;
        }
        public static int get4bytes(string line, string param)
        {
            int index = 0, outInt = 0;
            index = line.IndexOf(param);
            outInt = int.Parse(line.Substring(index + param.Length, 4));
            return outInt;
        }
        public static int getTime(string line, string param)
        {
            int index = 0, mon = 0, sec = 0;
            index = line.IndexOf(param);
            mon = int.Parse(line.Substring(index + param.Length, 4));
          //  sec = int.Parse(line.Substring(index + param.Length + 3, 2));
            return mon ;

        }
        public static int getTime(string line, string param, string s)
        {
            int index = 0, mon = 0, sec = 0,sum;
            index = line.IndexOf(param);
            sum = int.Parse(line.Substring(index + param.Length, 4));
            s = String.Format("{0:D2}:{1:D2}", sum / 60, sum % 60); ;
            return sum;

        }
    }

}
