using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SerialPortTest;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

namespace E1000Communicator
{
    [Serializable()]
    public class UserProgramError
    {
        public int ID = -1;
        public string discription = "";
        public UserProgramError(int id, string text)
        {
            this.discription = text;
            this.ID = id;

        }

    }
    [Serializable()]
    public class UserProgramItem
    {
        public SerialPortTest.FurnaceType furnace = SerialPortTest.FurnaceType.none;
        public string text = "";
        public bool isEmpty = true;
        public char[] name = new char[8] { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ' };
        public int idleTemp = 300;
        public int preDryTime = 0;
        public string preDryTimeText = "00:00";
        public int entryTemp = 500;
        public int dry1Time = 0;
        public string dry1TimeText = "00:00";
        public int dry2Rate = 50;
        public int dry2Temp = 550;
        public int dry2Time = 0;
        public string dry2TimeText = "00:00";
        public bool dry2Skip = false;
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
        string pr232_ms(int val)
        {
            string s = "";
            int qq;
            qq=val/(60);
            s=s+pr232digit(qq,2);
            s=s+(":");
            qq=val%(60);
            s=s+pr232digit(qq,2);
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
            string s = "";
            if (this.furnace == SerialPortTest.FurnaceType.E10)
            {
                s = String.Format("P{0:D2} N={1} IDTP={2:D4} PRTM={3} DRTP={4:D4} DRTM={5} FRS={6:D3} FTP={7:D4} FTM={8} C1TM={9} C2TM={10} VL={11:D3} VRTP={12:D4} VRTM={13} VSTP={14:D4} VSTM={15}#",
                    this.number,this.nameToString(),this.idleTemp,timeToString(this.preDryTime),this.entryTemp,timeToString(this.dry1Time),this.fire2Rate,
                    this.fire2Temp,timeToString(this.fire2Time),timeToString(this.cool1Time),timeToString(this.cool2Time),this.vacLevel,this.vacRunTemp,timeToString(this.vacRunTime),this.vacStopTemp,timeToString(this.vacStopTime));
            }
            else if (this.furnace == SerialPortTest.FurnaceType.E1000)
            {
                 string d2rs_ch,f1rs_ch,c1tp_ch,vl_ch,pr_ch;
                 d2rs_ch = "=";
                 f1rs_ch = "=";
                 c1tp_ch = "=";
                 vl_ch = "=";
                 pr_ch = "=";

                 if (this.dry2Skip)
                 {

                     d2rs_ch = "~";
                 }
                 if (this.fire1Skip)
                 {
                     f1rs_ch = "~";
                 }
                 if (this.cool1Skip)
                 {

                     c1tp_ch = "~";
                 }
                 if (this.vacSkip)
                 {
                     vl_ch = "~";
                 }
                 if (this.pressSkip)
                 {
                     pr_ch = "~";
                 }
                 s = s + pr232digit(this.number, 3);
                 s=s+(" IDTP=");
                 s = s + pr232digit(this.idleTemp, 4);
                 s = s + (" PRTM=");
                 s = s + pr232_ms(this.preDryTime);
                 s = s + (" D1TP=");
                 s = s + pr232digit(this.entryTemp, 4);
                 s = s + (" D1TM=");
                 s = s + pr232_ms(this.dry1Time);
                 s = s + (" D2RS");
                 s=s+(d2rs_ch);
                 s = s + pr232digit(this.dry2Rate, 3);
                 s = s + (" D2TP=");
                 s = s + pr232digit(this.dry2Temp, 4);
                 s = s + (" D2TM=");
                 s = s + pr232_ms(this.dry2Time);
                 s = s + (" F1RS");
                 s = s + (f1rs_ch);
                 s = s + pr232digit(this.fire1Rate, 3);
                 s = s + (" F1TP=");
                 s = s + pr232digit(this.fire1Temp, 4);
                 s = s + (" F1TM=");
                 s = s + pr232_ms(this.fire1Time);
                 s = s + (" F2RS=");
                 s = s + pr232digit(this.fire2Rate, 3);
                 s = s + (" F2TP=");
                 s = s + pr232digit(this.fire2Temp, 4);
                 s = s + (" F2TM=");
                 s = s + pr232_ms(this.fire2Time);
                 s = s + (" C1TP");
                 s = s + (c1tp_ch);
                 s = s + pr232digit(this.cool1Temp, 4);
                 s = s + (" C1TM=");
                 s = s + pr232_ms(this.cool1Time);
                 s = s + (" C2TM=");
                 s = s + pr232_ms(this.cool2Time);
                 s = s + (" VL");
                 s = s + (vl_ch);
                 s = s + pr232digit(this.vacLevel, 3);
                 s = s + (" VRTP=");
                 s = s + pr232digit(this.vacRunTemp, 4);
                 s = s + (" VRTM=");
                 s = s + pr232_ms(this.vacRunTime);
                 s = s + (" VSTP=");
                 s = s + pr232digit(this.vacStopTemp, 4);
                 s = s + (" VSTM=");
                 s = s + pr232_ms(this.vacStopTime);
                 s = s + (" N=");
                 string qq = "";
                 for (int i = 0; i < 8; i++) s=s+this.name[i];
                 s = s + (" PR=");
                 s = s + pr232digit(this.pressRate, 2);
                 s = s + (" PTM");
                 s = s + (pr_ch);
                 s = s + pr232_ms(this.pressTime);
                 s = s + (" PSTM=");
                 s = s + pr232digit(this.stopSpeed, 4);
                 s = s + "#";
                /*
                      
   
    
    
     
    
     //   out232('P');
       
 
     
                 */
                //  s = String.Format("xxx IDTP=xxxx PRTM=xx:xx D1TP=xxxx D1TM=xx:xx D2RS~xxx D2TP=xxxx D2TM=xx:xx F1RS~xxx F1TP=xxxx F1TM=xx:xx F2RS=xxx F2TP=xxxx F2TM=xx:xx C1TP~xxxx C1TM=xx:xx C2TM=xx:xx VL~xxx VRTP=xxxx VRTM=xx:xx VSTP=xxxx VSTM=xx:xx N=aaaaaaaa PR=xx PTM~xx:xx PSTM=xxxx#");

            }
            return s;
        }
        public string timeToString(int time)
        {
            return String.Format("{0:D2}:{1:D2}", time / 60, time % 60);
        }
        public void checkForErrors()
        {
            this.errors.Clear();
            if (this.furnace == SerialPortTest.FurnaceType.E10)
            {
                if ((this.idleTemp < 150) || (this.idleTemp > this.entryTemp - 20) || (this.idleTemp > 600))
                {
                    UserProgramError upr = new UserProgramError(127, "Idle temp error (<150 or >600 or >entryTemp-20) IdleTemp= "
                        + this.idleTemp + " EntryTemp= " + this.entryTemp);
                    this.errors.Add(upr);
                }
                if ((this.entryTemp > 750) || (this.entryTemp < this.idleTemp + 25) || (this.entryTemp > this.fire2Temp - 20))
                {
                    UserProgramError upr = new UserProgramError(121, "Entry temp error (>750 or <idleTemp+25 or >fireTemp-20) FireTemp= "
                        + this.fire2Temp + " EntryTemp= " + this.entryTemp + " IdleTemp=" + this.idleTemp);
                    this.errors.Add(upr);
                }
                if ((this.fire2Rate < 30) || (this.fire2Rate > 200))
                {
                    UserProgramError upr = new UserProgramError(125, "Fire Rate error (<30 or >200) FireRate= "
                        + this.fire2Rate);
                    this.errors.Add(upr);
                }
                if (this.fire2Temp > 1100)
                {
                    UserProgramError upr = new UserProgramError(128, "Fire2 temp error (Fire2 Temp > 1100) Fire2Temp= "
                        + this.fire2Temp);
                    this.errors.Add(upr);
                }
                if (this.fire2Time > 1800)
                {
                    UserProgramError upr = new UserProgramError(135, "Fire2 time error (Fire2 Time > 30:00) Fire2Time= "
                        + this.fire2TimeText);
                    this.errors.Add(upr);
                }
                if (this.vacLevel > 971)
                {
                    UserProgramError upr = new UserProgramError(133, "Vacuum Level error (VacLev Temp > 901) VacLev= "
                        + this.vacLevel);
                    this.errors.Add(upr);
                }
                if (this.vacLevel < 100)
                {
                    UserProgramError upr = new UserProgramError(134, "Vacuum Level error (VacLev Temp < 400) VacLev= "
                        + this.vacLevel);
                    this.errors.Add(upr);
                }
                checkTimeFormat(this.preDryTimeText, "PREDRY TIME");
                checkTimeFormat(this.vacRunTimeText, "VACUUM RUN TIME");
                checkTimeFormat(this.vacStopTimeText, "VACUUM STOP TIME");
                checkTimeFormat(this.cool1TimeText, "COOL1 TIME");
                checkTimeFormat(this.cool2TimeText, "OPEN TIME");
                checkTimeFormat(this.fire2TimeText, "FIRE TIME");
                checkTimeFormat(this.dry1TimeText, "DRY TIME");

            }
            else if (this.furnace == SerialPortTest.FurnaceType.E1000)
            {
                if ((this.idleTemp < 150) || (this.idleTemp > this.entryTemp - 20))
                {
                    UserProgramError upr = new UserProgramError(131, "Idle temp error (<150 or >entryTemp-20) IdleTemp= "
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
                if (this.entryTemp > this.dry2Temp - 20)
                {
                    UserProgramError upr = new UserProgramError(122, "Entry temp error (ETEMP>DR2TEMP-20) Dry2Temp= "
                        + this.dry2Temp + " EntryTemp= " + this.entryTemp);
                    this.errors.Add(upr);
                }
                if ((this.dry2Rate < 30) || (this.dry2Rate > 200))
                {
                    UserProgramError upr = new UserProgramError(123, "Dry2 Rate error (<30 or >200) Dry2Rate= "
                        + this.dry2Rate);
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
                if (this.dry2Temp > this.fire1Temp - 20)
                {
                    UserProgramError upr = new UserProgramError(126, "Dry2 temp error (Dry2 Temp > Fire1Temp-20) Dry2Temp= "
                        + this.dry2Temp + " Fire1Temp= " + this.fire1Temp);
                    this.errors.Add(upr);
                }
                if (this.fire1Temp > this.fire2Temp - 20)
                {
                    UserProgramError upr = new UserProgramError(127, "Fire1 temp error (Fire1 Temp > Fire2Temp-20) Fire1Temp= "
                        + this.fire1Temp + " Fire2Temp= " + this.fire2Temp);
                    this.errors.Add(upr);
                }
                if (this.fire2Temp > 1200)
                {
                    UserProgramError upr = new UserProgramError(128, "Fire2 temp error (Fire2 Temp > 1200) Fire2Temp= "
                        + this.fire2Temp);
                    this.errors.Add(upr);
                }
                if (this.cool1Temp < this.entryTemp + 20)
                {
                    UserProgramError upr = new UserProgramError(129, "Cool1 temp error (Coo11 Temp < EntryTemp+20) Cool1Temp= "
                        + this.cool1Temp + " EntryTemp= " + this.entryTemp);
                    this.errors.Add(upr);
                }
                if (this.cool1Temp > this.fire2Temp - 20)
                {
                    UserProgramError upr = new UserProgramError(130, "Cool1 temp error (Coo11 Temp > Fire2Temp-20) Cool1Temp= "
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
                checkTimeFormat(this.preDryTimeText, "PREDRY TIME");
                checkTimeFormat(this.dry1TimeText, "CLOSE TIME");
                checkTimeFormat(this.dry2TimeText, "DRY2 TIME");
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
            for (int i = 0; i < 8; i++)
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
                    num = num + this.nameToString()  ;
                }
                return num;
            }
            return "---- " + num + this.nameToString();
        }
        public void setName(string s)
        {
            int i;
            for (i = 0; i < 8; i++)
            {
                this.name[i] = ' ';
            }
            int j = 8;
            if (s.Length < 8)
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
        public UserProgramItem(string line)
            : this()
        {
            String pattern = null;
            if (line.Length == E10pattern.Length)
            {
                this.furnace = SerialPortTest.FurnaceType.E10;
                pattern = E10pattern;
            }
            else if (line.Length == E1000pattern.Length)
            {
                this.furnace = SerialPortTest.FurnaceType.E1000;
                pattern = E1000pattern;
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
            this.number = Int16.Parse(line.Substring(0, 3));
            index = line.IndexOf("N=") + 2;
            for (j = 0; j < 8; j++)
            {
                this.name[j] = line[index + j];
            }
            this.idleTemp = get4bytes(line, "IDTP");
            this.preDryTime = getTime(line, "PRTM", this.preDryTimeText);
            this.vacRunTime = getTime(line, "VRTM", this.vacRunTimeText);
            this.vacStopTime = getTime(line, "VSTM", this.vacStopTimeText);
            this.vacRunTemp = get4bytes(line, "VRTP");
            this.vacStopTemp = get4bytes(line, "VSTP");
            this.vacLevel = get3bytes(line, "VL");
            this.cool1Time = getTime(line, "C1TM", this.cool1TimeText);
            this.cool2Time = getTime(line, "C2TM", this.cool2TimeText);
            if (this.furnace == SerialPortTest.FurnaceType.E10)
            {
                this.dry1Time = getTime(line, "DRTM");
                this.entryTemp = get4bytes(line, "DRTP");
                this.fire2Rate = get3bytes(line, "FRS");
                this.fire2Temp = get4bytes(line, "FTP");
                this.fire2Time = getTime(line, "FTM", this.fire2TimeText);
            }
            // E1000pattern = "    F1RS~xxx F1TP=xxxx F1TM=xx:xx       PR=xx PTM~xx:xx PSTM=xxxx#";
            else if (this.furnace == SerialPortTest.FurnaceType.E1000)
            {
                if (line.Contains("VL~"))
                {
                    this.vacSkip = true;
                }
                this.cool1Temp = get4bytes(line, "C1TP");
                if (line.Contains("C1TP~"))
                {
                    this.cool1Skip = true;
                }
                this.dry1Time = getTime(line, "D1TM", this.dry1TimeText);
                this.entryTemp = get4bytes(line, "D1TP");
                this.fire2Rate = get3bytes(line, "F2RS");
                this.fire2Temp = get4bytes(line, "F2TP");
                this.fire2Time = getTime(line, "F2TM", this.fire2TimeText);
                this.dry2Rate = get3bytes(line, "D2RS");
                this.dry2Temp = get4bytes(line, "D2TP");
                this.dry2Time = getTime(line, "D2TM", this.dry2TimeText);
                if (line.Contains("D2RS~"))
                {
                    this.dry2Skip = true;
                }
                this.fire1Rate = get3bytes(line, "F1RS");
                this.fire1Temp = get4bytes(line, "F1TP");
                this.fire1Time = getTime(line, "F1TM", this.fire1TimeText);
                if (line.Contains("F1RS~"))
                {
                    this.fire1Skip = true;
                }
                this.pressRate = get2bytes(line, "PR=");
                this.stopSpeed = get4bytes(line, "PSTM");
                this.pressTime = getTime(line, "PTM", this.pressTimeText);
                if (line.Contains("PTM~"))
                {
                    this.pressSkip = true;
                }

            }
            this.checkForErrors();
            this.isEmpty = false;
            this.originalLine = line;
            if(this.errors.Count==0)
            {
                this.textLine=this.getTextLine();
                if (!this.originalLine.Equals(this.textLine))
                {
                   
                    Form2.error("Bad equals of text lines", 122);
                    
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
            outInt = int.Parse(line.Substring(index + param.Length + 1, 3));
            return outInt;
        }
        public static int get4bytes(string line, string param)
        {
            int index = 0, outInt = 0;
            index = line.IndexOf(param);
            outInt = int.Parse(line.Substring(index + param.Length + 1, 4));
            return outInt;
        }
        public static int getTime(string line, string param)
        {
            int index = 0, mon = 0, sec = 0;
            index = line.IndexOf(param);
            mon = int.Parse(line.Substring(index + param.Length + 1, 2));
            sec = int.Parse(line.Substring(index + param.Length + 4, 2));
            return mon * 60 + sec;

        }
        public static int getTime(string line, string param, string s)
        {
            int index = 0, mon = 0, sec = 0;
            index = line.IndexOf(param);
            s = line.Substring(index + param.Length + 1, 5);
            mon = int.Parse(line.Substring(index + param.Length + 1, 2));
            sec = int.Parse(line.Substring(index + param.Length + 4, 2));
            return mon * 60 + sec;

        }
    }
    public class fullUserProgram
    {
        public string text = "";
        public UserProgramItem[] programs = new UserProgramItem[200];
        SerialPortTest.FurnaceType furnaceModel = SerialPortTest.SerialPortTest.furnaceType;
        public int errorsCount = 0;
        public int activePrograms = 0;
        public void MakeErrorsCount()
        {
            this.errorsCount = 0;
            this.activePrograms = 0;
            for (int i = 0; i < 200; i++)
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
            for (int i = 0; i < 200; i++)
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
    public class E1000CommunicatorData
    {
        public static string[] devIn = Win32DeviceMgmt.GetAllComPortsList();
        public static string port = null;
        public static bool isE1000 = true;

    }
    static class E1000Communicator
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// 

        [STAThread]
        static void Main()
        {
            SerialPortTest.SerialPortTest.furnaceType = SerialPortTest.FurnaceType.E1000;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
            if (E1000CommunicatorData.port != null)
            {
                Application.Run(new Form2());
            }
        }
    }
}
