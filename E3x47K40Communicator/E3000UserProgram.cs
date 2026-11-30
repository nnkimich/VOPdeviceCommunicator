using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SerialPortTest;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

namespace E3000Communicator
{
    [Serializable()]
    public class E3000UserProgram
    {
        public string text = "";
        public bool isEmpty = true;
        public char[] name = new char[8] { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ' };
        public int idleTemp = 300;
        public int preDryTime = 0;
        public string preDryTimeText = "00:00";
        public int entryTemp = 500;
        public int dryTime = 0;
        public string dryTimeText = "00:00";
        public int fireRate = 60;
        public int fireTemp = 955;
        public int fireTime = 60;
        public string fireTimeText = "01:00";
        public int cool1Time = 0;
        public string cool1TimeText = "00:00";
        public int cool2Time = 0;
        public string cool2TimeText = "00:00";
        public int vacRunTemp = 600;
        public int vacRunTime = 0;
        public string vacRunTimeText = "00:00";
        public int vacStopTemp = 1500;
        public int vacStopTime = 0;
        public string vacStopTimeText = "00:00";
        public int vacLevel = 800;
        public int pressTime = 0;
        public string pressTimeText = "00:00";
        public int number = 0;
        public string textLine = "";
        public int curProg = 0;
        public int dryTimeTrue = 0;
        public int openTime = 0;
        public List<UserProgramError> errors = new List<UserProgramError>();
        public static string E15pattern = "Pxxx N=aaaaaaaa IDTP=xxxx PRTM=xx:xx DRTP=xxxx DRTM=xx:xx FRS=xxx FTP=xxxx FTM=xx:xx C1TM=xx:xx C2TM=xx:xx VL=xxx VRTP=xxxx VRTM=xx:xx VSTP=xxxx VSTM=xx:xx#";

        public string getTextLine()
        {
            string s = "";
            s = String.Format("P{0:D3} N={1} IDTP={2:D4} PRTM={3} DRTP={4:D4} DRTM={5} FRS={6:D3} FTP={7:D4} FTM={8} C1TM={9} C2TM={10} VL={11:D3} VRTP={12:D4} VRTM={13} VSTP={14:D4} VSTM={15}#",
     this.number, this.nameToString(), this.idleTemp, timeToString(this.preDryTime), this.entryTemp, timeToString(this.dryTime), this.fireRate,
     this.fireTemp, timeToString(this.fireTime), timeToString(this.cool1Time), timeToString(this.cool2Time), this.vacLevel, this.vacRunTemp, timeToString(this.vacRunTime), this.vacStopTemp, timeToString(this.vacStopTime));


            return s;
        }
        public string timeToString(int time)
        {
            return String.Format("{0:D2}:{1:D2}", time / 60, time % 60);
        }
        public void checkForErrors()
        {
            this.errors.Clear();

            if ((this.idleTemp < 150) || (this.idleTemp > this.entryTemp - 20) || (this.idleTemp > 600))
            {
                UserProgramError upr = new UserProgramError(127, "Idle temp error (<150 or >600 or >entryTemp-20) IdleTemp= "
                    + this.idleTemp + " EntryTemp= " + this.entryTemp);
                this.errors.Add(upr);
            }
            if ((this.entryTemp > 750) || (this.entryTemp < this.idleTemp + 25) || (this.entryTemp > this.fireTemp - 20))
            {
                UserProgramError upr = new UserProgramError(121, "Entry temp error (>750 or <idleTemp+25 or >fireTemp-20) FireTemp= "
                    + this.fireTemp + " EntryTemp= " + this.entryTemp + " IdleTemp=" + this.idleTemp);
                this.errors.Add(upr);
            }
            if ((this.fireRate < 30) || (this.fireRate > 200))
            {
                UserProgramError upr = new UserProgramError(125, "Fire Rate error (<30 or >200) FireRate= "
                    + this.fireRate);
                this.errors.Add(upr);
            }
            if (this.fireTemp > 1200)
            {
                UserProgramError upr = new UserProgramError(128, "Fire2 temp error (Fire2 Temp > 1200) Fire2Temp= "
                    + this.fireTemp);
                this.errors.Add(upr);
            }
            if (this.fireTime > 1800)
            {
                UserProgramError upr = new UserProgramError(135, "Fire2 time error (Fire2 Time > 30:00) Fire2Time= "
                    + this.fireTimeText);
                this.errors.Add(upr);
            }
            if (this.vacLevel > 901)
            {
                UserProgramError upr = new UserProgramError(133, "Vacuum Level error (VacLev Temp > 901) VacLev= "
                    + this.vacLevel);
                this.errors.Add(upr);
            }
            if (this.vacLevel < 400)
            {
                UserProgramError upr = new UserProgramError(134, "Vacuum Level error (VacLev Temp < 400) VacLev= "
                    + this.vacLevel);
                this.errors.Add(upr);
            }
            checkTimeFormat(this.preDryTimeText, "PREDRY TIME");
            checkTimeFormat(this.vacRunTimeText, "VACUUM RUN TIME");
            checkTimeFormat(this.vacStopTimeText, "VACUUM STOP TIME");
            checkTimeFormat(this.cool1TimeText, "COOL1 TIME");
            checkTimeFormat(this.cool2TimeText, "COOL2 TIME");
            checkTimeFormat(this.fireTimeText, "FIRE TIME");
            checkTimeFormat(this.dryTimeText, "DRY TIME");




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
            String num = String.Format("{0:D3}  ", this.number);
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
                    num = num + this.nameToString() + " " + this.getTextLine(); ;
                }
                // num = num + " " + "   ccc";
            }
            return num;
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
        public static E3000UserProgram clone(E3000UserProgram inGames)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                IFormatter bf = new BinaryFormatter();

                bf.Serialize(ms, inGames);
                ms.Position = 0;

                return (E3000UserProgram)bf.Deserialize(ms);
            }



        }
        public E3000UserProgram()
        {

        }
        public E3000UserProgram(string line)
            : this()
        {
            String pattern = null;
            if (line.Length == E15pattern.Length)
            {

                pattern = E15pattern;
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
                    this.errors.Clear();
                    this.errors.Add(upr);
                    return;
                }

                int index = 0, j = 0;
                this.number = Int16.Parse(line.Substring(1, 3));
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
                this.dryTime = getTime(line, "DRTM");
                this.entryTemp = get4bytes(line, "DRTP");
                this.fireRate = get3bytes(line, "FRS");
                this.fireTemp = get4bytes(line, "FTP");
                this.fireTime = getTime(line, "FTM", this.fireTimeText);


                this.checkForErrors();
                this.isEmpty = false;
                if (this.errors.Count == 0)
                {
                    this.textLine = this.getTextLine();

                }
            }
            else if (line[0] == 'J' || line.Length == 56)
            {
                
                curProg = str2hex(line, 1);
                entryTemp = str3hex(line, 14);
                dryTime = str3hex(line, 20);
                idleTemp = str3hex(line, 11);
                preDryTime = str3hex(line, 17);
                fireRate = str2hex(line, 23);
                fireTemp = str3hex(line, 25);
                fireTime = str3hex(line, 28);
                cool1Time = str3hex(line, 31);
                cool2Time = str3hex(line, 34);
                vacRunTime = str3hex(line, 43);
                vacRunTemp = str3hex(line, 40);
                vacStopTime = str3hex(line, 49);
                vacStopTemp = str3hex(line, 46);
                vacLevel = str3hex(line, 37);
                string q = line.Substring(3, 8);
                dryTimeText = prTime(dryTime);
                preDryTimeText = prTime(preDryTime);
                fireTimeText = prTime(fireTime);
                cool1TimeText = prTime(cool1Time);
                cool2TimeText = prTime(cool2Time);
                vacRunTimeText = prTime(vacRunTime);
                vacStopTimeText = prTime(vacStopTime);
                for (int j = 0; j < 8; j++)
                {
                    this.name[j] = q[j];
                }
                this.checkForErrors();
               
            }
            else
            {
                UserProgramError upr = new UserProgramError(200, "Program line bad length : " + line);
                this.errors.Clear();
                this.errors.Add(upr);
                return;
            }
         

            //   PR=xx PTM~xx:xx PSTM=xxxx#";


        }
        public static int str2hex(string sa, int index)
        {

            return Convert.ToInt32(sa.Substring(index, 2), 16);

        }
        public int str3hex(string sa, int index)
        {

            return Convert.ToInt32(sa.Substring(index, 3), 16);

        }
        public int str4hex(string sa, int index)
        {

            return Convert.ToInt32(sa.Substring(index, 4), 16);

        }
        public string prTime(int t)
        {
            int hour, min, time;
            string z = "";
            time = t;
            if (time > 3600)
            {
                z = string.Format("{0:D1}:", time / 3600);
                time = time % 3600;
            }
            hour = time / 60;
            min = time % 60;
            return z + string.Format("{0:D2}:{1:D2}", hour, min);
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
}
