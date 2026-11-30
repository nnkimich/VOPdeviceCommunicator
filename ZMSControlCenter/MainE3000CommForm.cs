using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace E3000Communicator
{

    public partial class MainE15CommForm : Form
    {
        public static string fileNamesave;
        private readonly OvenSerialConnection connection = E1000CommunicatorData.Connection;
        private Thread receiveThread;
        private CancellationTokenSource transferCancellation;
        delegate void StringParamDelegate(string str);
        delegate void NoParamDelegate();
        public static List<string> errorsProgramFile = new List<string>();
        public static List<string> sFile = new List<string>();
        public static List<string> receiveProgramFile = new List<string>();
        public static List<string> receiveLogFile = new List<string>();
        public static List<string> sendProgramFile = new List<string>();
        public static string COMDescription;
        public static int lineNumber;
        public static string transferFileName;
        public static byte[] bytePool = new byte[65536];
        public static string linePattern = "PxxxNaaaaaaaaaaaaaaaaaaaaaaaaAxxBxxxxCxxxDxxExxxxFxxxGxxHxxxxIxxxJxxKxxxxLxxxMxxNxxxxOxxxPxxQxxxxRxxxSxxTxxxxUxxxVxxWxxxxXxxxYxxx#";
        public static void error(String text, int code)
        {
            MessageBox.Show(text);
            Environment.Exit(code);
        }
        public MainE15CommForm()
        {
            InitializeComponent();
            if (SerialPortTest.SerialPortTest.furnaceType == SerialPortTest.FurnaceType.ZMS)
            {
                button9.Visible = false;
            }
            this.Text = "Zirconmaster Communicator via USB serial port " + E1000CommunicatorData.port;
            COMDescription = (E1000CommunicatorData.port + " is openning succesfully\r\n");
            textBox1.AppendText(COMDescription);
        }
        internal event EventHandler LiveControlRequested;
        internal event EventHandler LiveProgrammingRequested;

        internal bool IsTransferInProgress
        {
            get { return receiveThread != null && receiveThread.IsAlive; }
        }

        internal void OpenOvenProgramFile()
        {
            button6.PerformClick();
        }

        static int int2bytes(String line, int i)
        {
            int sum = 0;
            int j = (int)line[i];
            if (j >= 'A')
            {
                j = j - 'A' + 10;
            }
            else
            {
                j = j - '0';
            }
            sum = j * 16;
            j = (int)line[i + 1];
            if (j >= 'A')
            {
                j = j - 'A' + 10;
            }
            else
            {
                j = j - '0';
            }
            return sum + j;
        }


        static int int1byte(String line, int i)
        {

            int j = (int)line[i];
            if (j >= 'A')
            {
                j = j - 'A' + 10;
            }
            else
            {
                j = j - '0';
            }
            return j;

        }
        static bool checkSum(String line)
        {
            int chk = 0;
            int byt1 = 0;
            int i = 0;
            int k = line.Length / 2;
            for (i = 0; i < k; i++)
            {
                byt1 = (int2bytes(line, 2 * i));
                chk = chk + byt1;
                //  Console.WriteLine(String.Format("{0}{1} -> {2}    sum = {3}", line[2 * i], line[2 * i + 1], byt1.ToString("X"), chk.ToString("X")));
            }
            if (chk % 256 == 0) return true;
            else return false;
        }
        void checkIntelHexList(List<string> ll)
        {
            int iLine = 1;
            int bCount = 0;
            int recType = 0;
            String line = null;
            foreach (string s in ll)
            {
                if (!s.StartsWith(":"))
                {
                    error("Bad first char in line : " + iLine, 2);
                }
                line = s.Substring(1, s.Length - 1);
                if (line.Length % 2 != 0)
                {
                    error("Bad number of characters in line : " + iLine, 3);
                }
                if (line.Length < 10)
                {
                    error("Number of chars is little from 10  in Line : " + iLine, 4);
                }
                bCount = int2bytes(line, 0);
                recType = int2bytes(line, 6);
                if (recType == 1)
                {
                    sFile.Add(":" + line + "\r\n");
                    break;
                }
                if (recType == 4)
                {
                    sFile.Add(":" + line + "\r\n");
                }
                if (recType == 0)
                {
                    if (bCount * 2 + 10 != line.Length)
                    {
                        error("Bad Number of Data Bytes  in Line : " + iLine, 4);
                    }
                    // int checkSum = 0;
                    //     Console.WriteLine("\n\n\n\n ");
                    if (!checkSum(line))
                    {
                        error("Bad CheckSum  in Line : " + iLine, 4);
                    }
                    //     if (checkSum % 256 != 0)
                    //     {
                    // error("Bad Checksum  in Line : " + iLine, 5);
                    //        Console.WriteLine("Bad Checksum  in Line : " + iLine);
                    //    }
                    sFile.Add(":" + line + "\r\n");
                }
                else
                {
                    error("Bad record type  in Line : " + iLine, 4);

                }

                iLine++;
            }
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            if (E1000CommunicatorData.isE1000)
            {
                openFileDialog1.Title = "Read E20 firmware from .hex file :";
            }
            else
            {
                openFileDialog1.Title = "Read ZirconMaster S firmware from .hex file :";
            }
            openFileDialog1.Filter = "Intel Hex Files|*.hex";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                String fileName = openFileDialog1.FileName;
                String line = null;
                using (StreamReader sr = new StreamReader(fileName, System.Text.Encoding.UTF8))
                {
                    int iLine = 1;
                    int bCount = 0;
                    int recType = 0;
                    sFile.Clear();
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (!line.StartsWith(":"))
                        {
                            error("Bad first char in line : " + iLine, 2);
                        }
                        line = line.Substring(1, line.Length - 1);
                        if (line.Length % 2 != 0)
                        {
                            error("Bad number of characters in line : " + iLine, 3);
                        }
                        if (line.Length < 10)
                        {
                            error("Number of chars is little from 10  in Line : " + iLine, 4);
                        }
                        bCount = int2bytes(line, 0);
                        recType = int2bytes(line, 6);
                        if (recType == 1)
                        {
                            sFile.Add(":" + line + "\r\n");
                            break;
                        }
                        else if (recType == 4)
                        {
                            sFile.Add(":" + line + "\r\n");

                        }
                        else if (recType == 0)
                        {
                            if (bCount * 2 + 10 != line.Length)
                            {
                                error("Bad Number of Data Bytes  in Line : " + iLine, 4);
                            }
                            // int checkSum = 0;
                            //     Console.WriteLine("\n\n\n\n ");
                            if (!checkSum(line))
                            {
                                error("Bad CheckSum  in Line : " + iLine, 4);
                            }
                            //     if (checkSum % 256 != 0)
                            //     {
                            // error("Bad Checksum  in Line : " + iLine, 5);
                            //        Console.WriteLine("Bad Checksum  in Line : " + iLine);
                            //    }
                            sFile.Add(":" + line + "\r\n");
                        }
                        else
                        {
                            error("Bad record type  in Line : " + iLine, 4);

                        }

                        iLine++;
                    }
                    button2.Enabled = true;
                    printFlashHelp();
                    //   foreach (String s in sFile)
                    //   {
                    //        textBox1.AppendText(s);
                    //   }
                }
            }
        }
        private void printFlashHelp()
        {
            if (E1000CommunicatorData.isE1000)
            {
                textBox1.AppendText(COMDescription);
                textBox1.AppendText("To transfer firmware to  E20 do this  steps:\r\n");
                textBox1.AppendText("   1. Power off E20\r\n");
                textBox1.AppendText("   2. Press  Encoder on E20\r\n");
                textBox1.AppendText("   3. With pressed Encoder  Power on E20\r\n");
                textBox1.AppendText("   4. Release Encoder  on E20 after 5sec\r\n");
                textBox1.AppendText("   5. Press button Upgrade on E20Communicator\r\n");
            }
            else
            {
                textBox1.AppendText(COMDescription);
                textBox1.AppendText("To transfer firmware to  Zirconmaster S do this  steps:\r\n");
                textBox1.AppendText("   1. Power off Oven\r\n");
                textBox1.AppendText("   2. Press  Encoder \r\n");
                textBox1.AppendText("   3. With pressed Encoder  Power on Oven\r\n");
            }
        }
        private void printReceiveProgramFileHelp()
        {
            textBox1.AppendText(COMDescription);
            return;
            textBox1.AppendText("To transfer user programs from Oven to our PC do this  steps:\r\n");
            textBox1.AppendText("   1. Power off Oven\r\n");
            textBox1.AppendText("   2. Press RUN+STOP key on Oven keyboard\r\n");
            textBox1.AppendText("   3. With pressed key RUN+STOP Power on Oven\r\n");
            textBox1.AppendText("   4. By pressing STOP or ESC goto menu <Send programs to PC>\r\n");
            textBox1.AppendText("   5. Press PROG \r\n");
        }
        private void printReceiveLogFileHelp()
        {
            textBox1.AppendText(COMDescription);
            return;
            textBox1.AppendText("To transfer log file from Oven to our PC do this  steps:\r\n");
            textBox1.AppendText("   1. Power off Oven\r\n");
            textBox1.AppendText("   2. Press RUN+STOP key on Oven keyboard\r\n");
            textBox1.AppendText("   3. With pressed key RUN+STOP Power on Oven\r\n");
            textBox1.AppendText("   4. By pressing STOP or ESC goto menu <Send log file to PC>\r\n");
            textBox1.AppendText("   5. Press PROG \r\n");
        }
        private void printSendProgramFileHelp()
        {
            textBox1.AppendText(COMDescription);
            return;
            textBox1.AppendText("To send user programs from our PC to Oven do this  steps:\r\n");
            textBox1.AppendText("   1. Power off Oven\r\n");
            textBox1.AppendText("   2. Press RUN+STOP key on Oven keyboard\r\n");
            textBox1.AppendText("   3. With pressed key RUN+STOP Power on Oven\r\n");
            textBox1.AppendText("   4. By pressing STOP or ESC goto menu <Load data from PC>\r\n");
            textBox1.AppendText("   5. Press PROG \r\n");
            textBox1.AppendText("   6. Mouse click on button <Send user programs to Oven> \r\n");
        }
        private void button2_Click_Without_Threading(object sender, EventArgs e)
        {
            printFlashHelp();
            String sa = null;
            int seconds = 0;
            while (true)
            {
                sa = connection.ReadLine(1000);
                if (sa == null)
                {
                    if (seconds > 30)
                    {
                        error("Timeout in waiting for USB Serial port transfer\r", 5);
                        //   Environment.Exit(8);
                        //   Application.Exit();
                    }
                    textBox1.Clear();
                    printFlashHelp();
                    textBox1.AppendText("Wait seconds : " + seconds);
                    seconds++;
                    continue;
                }
                textBox1.AppendText(sa + "\r\n");
                if (sa.Contains("Hit Space-"))
                {
                    break;
                }

            }
            /*
            Console.WriteLine(inBuffer);
            foreach (char c in inBuffer)
            {
                Console.WriteLine(c+"                                 Int:"+(int)c);
            }
             */
            connection.Port.Write(" ");
            /*
            while (true)
            {
                sa = getLineFromRS232();
                if (sa == null)
                {
                    continue;
                }
                Console.WriteLine(sa);
                if (sa.Contains(":"))
                {
                    break;
                }
            }
             */
            textBox1.Clear();
            Console.Beep(3000, 5000);
            while ((sa = connection.ReadLine()) != null) ;
            int i = 1;
            foreach (string s in sFile)
            {
                connection.Port.Write(s);
                if ((sa = connection.ReadLine(300)) == null)
                {
                    textBox1.AppendText("line:" + i + "  _____________  " + s);
                }
                else
                {
                    textBox1.AppendText("line:" + i + "  " + sa + "  " + s);
                }
                i++;
            }
        }

        private void Form2_Click(object sender, EventArgs e)
        {



        }

        private void button3_Click_Without_Threading(object sender, EventArgs e)
        {
            printReceiveProgramFileHelp();
            String sa = null;
            while ((sa = connection.ReadLine()) != null) ;
            int seconds = 0;
            receiveProgramFile.Clear();
            while (true)
            {
                sa = connection.ReadLine(200);
                if (sa == null)
                {
                    if (seconds > 30000)
                    {
                        error("Timeout in waiting for Oven to begin program transfer", 5);
                        //   Environment.Exit(8);
                        //   Application.Exit();
                    }

                    if (seconds % 1000 == 0)
                    {
                        textBox1.Clear();
                        printReceiveProgramFileHelp();
                        textBox1.AppendText("Wait seconds : " + seconds / 1000);
                    }

                    seconds = seconds + 200;
                    continue;
                }
                if (sa.Length < 10 || (!sa.Contains("00 ID")))
                {
                    /*
                    textBox1.AppendText("********"+sa);
                    printCount++;
                    if (printCount > 2)
                    {
                        printCount++;
                        printCount--;
                    }
                     */
                    continue;
                }
                int index = sa.IndexOf("00 IDTP");
                sa = sa.Substring(index - 1, sa.Length - index + 1);
                receiveProgramFile.Add(sa);
                textBox1.AppendText("\r\n" + sa + "\r\n");
                break;

            }
            seconds = 0;
            while (true)
            {
                sa = connection.ReadLine(200);
                if (sa == null)
                {
                    if (seconds > 1000)
                    {
                        break;
                    }

                    seconds = seconds + 200;
                    continue;
                }
                if (sa.Contains(" IDTP=") && sa.EndsWith("#"))
                {
                    receiveProgramFile.Add(sa);
                }
                textBox1.AppendText(sa + "\r\n");
                seconds = 0;

            }
            if (!receiveProgramFile[receiveProgramFile.Count - 1].StartsWith("$"))
            {
                receiveProgramFile.Add("$");
            }
            if (receiveProgramFile.Count != 101 && receiveProgramFile.Count != 201)
            {
                error("Bad number of received programs from Oven. programs=" + receiveProgramFile.Count, 7);

            }
            else
            {
                button4.Enabled = true;
            }
            /*
            foreach (string l in receiveProgramFile)
            {
                textBox1.AppendText("Received :" + l);
            }
             */

        }

        private void button4_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Title = "User programs file from Oven save as:";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                String fileName = saveFileDialog1.FileName;
                StreamWriter writer = new StreamWriter(fileName, false, System.Text.Encoding.UTF8);
                using (writer)
                {
                    foreach (String vr in receiveProgramFile)
                    {
                        writer.WriteLine(vr);
                    }
                }
            }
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
        void recError(string line, int i)
        {
            string lineS = "{" + lineNumber + "}  ";
            errorsProgramFile.Add(lineS + "Syntax Error :[" + i + "]->" + line.Substring(i));
        }

        private void errorProgramCheck(string line)
        {
            int i;
            int p;

            for (i = 0; i < line.Length; i++)
            {
                p = line[i];
                if (p == '*') break;
                if (linePattern[i] == 'x')
                {
                    if ((p < 0x30) || (p > 0x39)) recError(line, i);
                    continue;
                }
                if (linePattern[i] == 'a')
                {
                    p = p & 0x7f;
                    if ((p < 0x20)) recError(line, i);
                    continue;
                }
                else if (p == linePattern[i]) continue;
                recError(line, i);
            }
            //  sendProgramFile.Add(line);
            //  return;
            //        if (errorsProgramFile.Count != 0) return;

            int len = line.Length;
            //  int ETEMP = dig4(line, 30); // entry point temperature A
            //  int DR1TIME = dig4(line, 35); // dry close table time B
            //  int DR2RATE = dig3(line, 40); // fire2 temp rate C
            //  int DR2TEMP = dig4(line, 44); // fire2 hold temperature D
            //  int DR2TIME = dig4(line, 49); // fire2 hold time  E
            int F1RATE = dig2(line, 30); // fire1 temp rate A
            int F1TEMP = dig4(line, 33); // fire1 hold temperature B
            int F1TIME = dig3(line, 38); // fire1 hold time  C

            int F2RATE = dig2(line, 42); // fire2 temp rate D
            int F2TEMP = dig4(line, 45); // fire2 hold temperature E
            int F2TIME = dig3(line, 50); // fire2 hold time  F

            int F3RATE = dig2(line, 54); // fire3 temp rate G
            int F3TEMP = dig4(line, 57); // fire3 hold temperature H
            int F3TIME = dig3(line, 62); // fire3 hold time  I

            int F4RATE = dig2(line, 66); // fire1 temp rate J
            int F4TEMP = dig4(line, 69); // fire1 hold temperature K
            int F4TIME = dig3(line, 74); // fire1 hold time  L

            int F5RATE = dig2(line, 78); // fire2 temp rate M
            int F5TEMP = dig4(line, 81); // fire2 hold temperature N
            int F5TIME = dig3(line, 86); // fire2 hold time  O

            int F6RATE = dig2(line, 90); // fire3 temp rate P
            int F6TEMP = dig4(line, 93); // fire3 hold temperature Q
            int F6TIME = dig3(line, 98); // fire3 hold time  R

            int COOL1RATE = dig2(line, 102); // fire3 temp rate S
            int COOL1TEMP = dig4(line, 105); // fire3 hold temperature T
            int COOL1IME = dig3(line, 110); // fire3 hold time  U

            int COOL2RATE = dig2(line, 114); // fire3 temp rate V
            int COOL2EMP = dig4(line, 117); // fire3 hold temperature W
            int COOL2IME = dig3(line, 122); // fire3 hold time  X

            //  int PTIME = dig4(line, 96); //  press time  O
            //  int C1TIME = dig4(line, 101); // cool1 time P
            //  int C1TEMP = dig4(line, 106); // cool1 temp Q
            // int C2TIME = dig4(line, 111); // open table time R
            //  int VRTEMP = dig4(line, 116); // vacuum run temperature S
            //  int VSTIME = dig4(line, 121); // vacuum stop delay time T
            //  int VSTEMP = dig4(line, 126); // vacuum stop temperature U
            //  int PREDRYTIME = dig4(line, 131); // predry time V
            //  int IDLETEMP = dig4(line, 136); // idle temp W
            int cur_prog = dig3(line, 1);
            string name = line.Substring(5, 24);
            int skip = dig3(line, 126);
            if (cur_prog > 253) valueError(line, "CURPROG > 253", "P");
            //if (DR2RATE < 30 || DR2RATE > 200) valueError(line, "30<DR2RATE<200", "C");
            if (F1RATE < 2 || F1RATE > 50) valueError(line, "2<F1RATE<50", "A");
            if (F2RATE < 2 || F2RATE > 50) valueError(line, "2<F2RATE<50", "D");
            if (F3RATE < 2 || F3RATE > 50) valueError(line, "2<F3RATE<50", "G");
            if (F4RATE < 2 || F4RATE > 25) valueError(line, "2<F4RATE<25", "J");
            if (F5RATE < 2 || F5RATE > 25) valueError(line, "2<F5RATE<25", "M");
            if (F6RATE < 2 || F6RATE > 25) valueError(line, "2<F6RATE<25", "P");
            if (COOL1RATE < 2 || COOL1RATE > 50) valueError(line, "2<COOL1RATE<50", "S");
            if (COOL2RATE < 2 || COOL2RATE > 15) valueError(line, "2<COOL2RATE<15", "V");
            //if (PREDRYTIME < 0 || PREDRYTIME > 3599) valueError(line, "PREDRYTIME < 0 || PREDRYTIME > 3599", "V");
            //if (DR1TIME < 5 || DR1TIME > 3599) valueError(line, "DR1TIME < 5 || DR1TIME > 3599", "B");
            //if (DR2TIME < 0 || DR2TIME > 3599) valueError(line, "DR2TIME < 0 || DR2TIME > 3599", "E");
            if (F1TIME < 0 || F1TIME > 480) valueError(line, "F1TIME < 0 || F1TIME > 480", "C");
            if (F2TIME < 0 || F2TIME > 480) valueError(line, "F2TIME < 0 || F2TIME > 480", "F");
            if (F3TIME < 0 || F3TIME > 480) valueError(line, "F3TIME < 0 || F3TIME > 480", "I");
            if (F4TIME < 0 || F4TIME > 480) valueError(line, "F4TIME < 0 || F4TIME > 480", "L");
            if (F5TIME < 0 || F5TIME > 480) valueError(line, "F5TIME < 0 || F5TIME > 480", "O");
            if (F6TIME < 0 || F6TIME > 480) valueError(line, "F6TIME < 0 || F6TIME > 480", "R");
            if (COOL1IME < 0 || COOL1IME > 480) valueError(line, "COOL1IME < 0 || COOL1IME > 480", "U");
            if (COOL2IME < 0 || COOL2IME > 480) valueError(line, "COOL2IME < 0 || COOL2IME > 480", "X");

            if (F6TEMP > 1600) valueError(line, "F6TEMP >1600", "Q");
            if (F1TEMP < 60) valueError(line, "F1TEMP < 60", "B");
            if (F5TEMP > F6TEMP - 20) valueError(line, "F5TEMP > F6TEMP-20", "N");
            if (F4TEMP > F5TEMP - 20) valueError(line, "F4TEMP > F5TEMP-20", "K");
            if (F3TEMP > F4TEMP - 20) valueError(line, "F3TEMP > F4TEMP-20", "H");
            if (F2TEMP > F3TEMP - 20) valueError(line, "F2TEMP > F3TEMP-20", "E");
            if (F1TEMP > F2TEMP - 20) valueError(line, "F1TEMP > F2TEMP-20", "B");


            //if (PTIME < 120 || PTIME > 3599) valueError(line, "PRESSTIME < 120 || PRESSTIME > 3599", "O");
            //if (C1TIME < 0 || C1TIME > 3599) valueError(line, "COOL1TIME < 0 || COOL1TIME > 3599", "P");
            //if (C2TIME < 5 || C2TIME > 3599) valueError(line, "COOL2TIME < 5 || COOL2TIME > 3599", "R");
            //if (VSTIME < 0 || VSTIME > 3599) valueError(line, "VACSTOPTIME < 0 || VACSTOPTIME > 3599", "U");
            //  if (skip > 7) valueError(line, "skip Value > 7", line.Substring(129));
            //if (IDLETEMP < 150 || IDLETEMP > 700) valueError(line, "IDLETEMP < 150 || IDLETEMP > 700", "W");
            //if (IDLETEMP > ETEMP - 20) valueError(line, "IDLETEMP > ETEMP-20", "W");
            //if (ETEMP > 750) valueError(line, "ETEMP > 750", "A");
            //if (ETEMP < IDLETEMP + 20 || ETEMP > DR2TEMP - 20) valueError(line, "ETEMP < IDLETEMP + 20||ETEMP > DR2TEMP - 20", "A");
            //if (DR2TEMP < ETEMP + 20 || DR2TEMP > F1TEMP - 20) valueError(line, "DR2TEMP < ETEMP + 20 || DR2TEMP > F1TEMP - 20", "D");
            // if ( F5TEMP > F2TEMP - 20) valueError(line, "F1TEMP < DR2TEMP + 20 || F1TEMP > F2TEMP - 20", "G");
            // if (F2TEMP < F1TEMP + 20 || F2TEMP > F3TEMP - 20) valueError(line, "F2TEMP < F1TEMP + 20 || F2TEMP > F3TEMP - 20", "K");
            // if (F3TEMP < F2TEMP + 20 || F3TEMP > 1150) valueError(line, "F3TEMP < F2TEMP + 20 || F3TEMP > 1150", "M");

            // if (VRTEMP > 1250) valueError(line, "VRTEMP > 1250", "S");
            // if (VSTEMP > 1250) valueError(line, "VSTEMP > 1250", "U");
            // if (ETEMP < 325) valueError(line, "ETEMP<325", "A");


            sendProgramFile.Add(line);
        }
        // ************************************************************************
        void valueError(string line, string mess, string index)
        {
            string lineS = "{" + lineNumber + "}  ";
            errorsProgramFile.Add(lineS + "ValueError :[" + mess + "]->" + line.Substring(line.IndexOf(index)));
        }
        private void button6_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Read user programs from file :";
            openFileDialog1.Filter = "All Files|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                String fileName = openFileDialog1.FileName;
                fileNamesave = fileName;
                transferFileName = fileName;
                String line = null;
                List<string> lineBuffer = new List<string>();
                sendProgramFile.Clear();
                using (StreamReader sr = new StreamReader(fileName, System.Text.Encoding.UTF8))
                {

                    while ((line = sr.ReadLine()) != null)
                    {
                        lineBuffer.Add(line);
                    }

                }

                errorsProgramFile.Clear();
                lineNumber = 1;
                foreach (string line1 in lineBuffer)
                {
                    if (line1.StartsWith("$"))
                    {
                        break;
                    }
                    errorProgramCheck(line1);
                    lineNumber++;


                }
                if (errorsProgramFile.Count != 0)
                {
                    ErrorsFormE3000 er3 = new ErrorsFormE3000();
                    er3.Text = "ERRORS IN FILE:" + transferFileName;
                    er3.ShowDialog();
                    return;
                }
                sendProgramFile.Add("$");
                printSendProgramFileHelp();
                button5.Enabled = true;
                fullUserProgram E1000P = new fullUserProgram(MainE15CommForm.sendProgramFile);
                if (E1000P.errorsCount == 0 && E1000P.activePrograms != 0)
                {
                    printSendProgramFileHelp();
                    button5.Enabled = true;
                    button9.Visible = false;
                }
                else if (E1000P.errorsCount != 0)
                {
                    textBox1.Clear();
                    foreach (UserProgramItem it in E1000P.programs)
                    {
                        if (it.errors.Count != 0)
                        {
                            foreach (UserProgramError lq in it.errors)
                            {
                                textBox1.AppendText("Prg" + it.number + "/Err" + lq.ID + "   " + lq.discription + "\r\n");
                            }
                        }
                    }
                }
                else
                {
                    textBox1.Clear();
                    textBox1.AppendText("File : " + fileName + " contains no active programs\r\n");
                }

                //   foreach (String s in sFile)
                //   {
                //        textBox1.AppendText(s);
                //   }

            }

        }
        public static void delayMs(int ms)
        {
            int timeEnd = Environment.TickCount + ms;
            while (Environment.TickCount < timeEnd) ;
        }
        private void button5_Click_Without_Threading(object sender, EventArgs e)
        {

            foreach (string s in sendProgramFile)
            {
                connection.Port.WriteLine(s);
                delayMs(500);

                if (!s.Equals("$"))
                {
                    textBox1.AppendText("send line : " + s.Substring(0, 40) + "\r\n");
                    /*
                      if (SerialPortTest.SerialPortTest.isE1000)
                      {
                          textBox1.AppendText(connection.ReadLine());
                      }
                     */
                }


            }

        }

        private void button8_Click_Without_threat(object sender, EventArgs e)
        {
            printReceiveLogFileHelp();
            String sa = null;
            while ((sa = connection.ReadLine()) != null) ;
            int seconds = 0;
            receiveLogFile.Clear();
            //  int printCount = 0;
            while (true)
            {
                sa = connection.ReadLine(200);
                if (sa == null)
                {
                    if (seconds > 30000)
                    {
                        error("Timeout in waiting for Oven to begin log file transfer", 5);
                        //   Environment.Exit(8);
                        //   Application.Exit();
                    }

                    if (seconds % 1000 == 0)
                    {
                        textBox1.Clear();
                        printReceiveLogFileHelp();
                        textBox1.AppendText("Wait seconds : " + seconds / 1000);
                    }

                    seconds = seconds + 200;
                    continue;
                }
                if (!sa.Contains(":"))
                {
                    /*
                    textBox1.AppendText("********"+sa);
                    printCount++;
                    if (printCount > 2)
                    {
                        printCount++;
                        printCount--;
                    }
                     */
                    continue;
                }
                int index = sa.IndexOf(":");
                sa = sa.Substring(index, sa.Length - index);
                receiveLogFile.Add(sa);
                textBox1.Clear();
                textBox1.AppendText(sa);
                break;

            }
            seconds = 0;
            while (true)
            {
                sa = connection.ReadLine(200);
                if (sa == null)
                {
                    if (seconds > 1000)
                    {
                        break;
                    }

                    seconds = seconds + 200;
                    continue;
                }
                if (sa.StartsWith(":"))
                {
                    receiveLogFile.Add(sa);
                }
                textBox1.AppendText(sa + "\r\n");
                seconds = 0;

            }
            checkIntelHexList(receiveLogFile);
            //   else
            {
                button7.Enabled = true;
            }
            /*
            foreach (string l in receiveProgramFile)
            {
                textBox1.AppendText("Received :" + l);
            }
             */


        }

        private void button7_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Title = "Log data file from Oven save as:";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                String fileName = saveFileDialog1.FileName;
                StreamWriter writer = new StreamWriter(fileName, false, System.Text.Encoding.UTF8);
                using (writer)
                {
                    foreach (String vr in receiveLogFile)
                    {
                        writer.WriteLine(vr);
                    }
                }
            }

        }



        private void Form2_Load(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = false;
            button1.Visible = false;
            button2.Visible = false;
        }
        private void AppendTextToTextBox(String ss)
        {
            textBox1.AppendText(ss);
        }
        private void SendUserProgramsDelegateMethod()
        {
            String sa = null;
            connection.ClearInput();
            while ((sa = ReadTransferLine()) != null) ;
            delayMs(200);
            WriteTransferLine("$D*");
            sa = ReadTransferLine(500);
            if (sa == null)
            {
                throw new IOException("Timeout in waiting for Oven to Respond to $D* command");
            }
            this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { sa + "\r\n" });
            if (!sa.Equals("$D*"))
            {
                throw new IOException("Bad respond to $D* ->" + sa);
            }
            string aa;
            while ((sa = ReadTransferLine()) != null) ;
            foreach (string s in sendProgramFile)
            {
                aa = s + "*";
                WriteTransferLine(aa);
                if (aa.Equals("$*"))
                {
                    this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "send line : $* \r\n" });
                }
                else
                {
                    this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "send line : " + aa.Substring(0, 40) + "\r\n" });
                }
                sa = ReadTransferLine(1000);
                if (sa == null)
                {

                    throw new IOException("Timeout in waiting for USB Serial port transfer\r");

                }
                this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "R: " + sa + "\r\n" });
                if (aa[0] != sa[0])
                {
                    this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "Error line :\r\n" });
                    this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { aa + "\r\n" });
                    throw new IOException("Error : " + sa);
                }
                while ((sa = ReadTransferLine()) != null) ;
                delayMs(100);

            }
            this.Invoke(new NoParamDelegate(RestoreButonEnableStatus));
        }
        private void UpdateDelegateMethod()
        {
            String sa = null;
            int seconds = 0;
            connection.ClearInput();
            /*
            while (true)
            {
                sa = ReadTransferLine(1000);
                if (sa == null)
                {
                    if (seconds > 30)
                    {
                        throw new IOException("Timeout in waiting for USB Serial port transfer\r");
                        //   Environment.Exit(8);
                        //   Application.Exit();
                    }
                    this.Invoke(new NoParamDelegate(textBox1.Clear));
                    this.Invoke(new NoParamDelegate(printFlashHelp));
                    this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "Wait seconds : " + seconds });
                    seconds++;
                    continue;
                }
                this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { sa + "\r\n" });
                if (sa.Contains("Hit Space-"))
                {
                    break;
                }

            }
          */
            //    WriteTransferText(" ");

            this.Invoke(new NoParamDelegate(textBox1.Clear));
            Console.Beep(3000, 5000);
            //     while ((sa = ReadTransferLine()) != null) ;
            int i = 1;
            foreach (string s in sFile)
            {
                WriteTransferText(s);
                if ((sa = ReadTransferLine(300)) == null)
                {
                    this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "line:" + i + "  _____________  " + s });

                }
                else
                {
                    this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "line:" + i + "  " + sa + "  " + s });

                }
                i++;
                delayMs(40);
            }
            this.Invoke(new NoParamDelegate(RestoreButonEnableStatus));
        }
        private void UpdateTextChipDelegateMethod()
        {
            String sa = null;
            int seconds = 0;
            connection.ClearInput();


            this.Invoke(new NoParamDelegate(textBox1.Clear));
            Console.Beep(3000, 1000);
            while ((sa = ReadTransferLine()) != null) ;
            int i = 1;
            foreach (string s in sFile)
            {
                WriteTransferText(s);
                //  this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "line:" + i + "  _____________  " + s });

                if ((sa = ReadTransferLine(300)) == null)
                {
                    this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "line:" + i + "  _____________  " + s });

                }
                else
                {
                    this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "line:" + i + "  " + sa + "  " + s });

                }

                i++;
                delayMs(200);
            }
            this.Invoke(new NoParamDelegate(RestoreButonEnableStatus));
        }

        private void ReceiveUserProgramsFileDelegateMethod()
        {
            //  printReceiveProgramFileHelp();
            String sa = null;

            delayMs(200);
            connection.ClearInput();
            while ((sa = ReadTransferLine()) != null) ;
            WriteTransferLine("$C*");
            sa = ReadTransferLine(500);
            if (sa == null)
            {
                throw new IOException("Timeout in waiting for Oven to Respond to $C* command");
            }
            this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { sa + "\r\n" });
            if (!sa.Equals("$C*"))
            {
                throw new IOException("Bad respond to $C* ->" + sa);
            }
            int seconds = 0;
            receiveProgramFile.Clear();
            //  int printCount = 0;
            while (true)
            {
                sa = ReadTransferLine(200);
                if (sa == null)
                {
                    if (seconds > 30000)
                    {
                        throw new IOException("Timeout in waiting for Oven to begin program transfer");
                        //   Environment.Exit(8);
                        //   Application.Exit();
                    }

                    if (seconds % 1000 == 0)
                    {
                        this.Invoke(new NoParamDelegate(textBox1.Clear));
                        this.Invoke(new NoParamDelegate(printReceiveProgramFileHelp));
                        this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "Wait seconds : " + seconds / 1000 + "  \r\n" });

                    }

                    seconds = seconds + 200;
                    continue;
                }
                //         this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "\r\n" + sa + "\r\n" });
                if (sa.Length < 10 || (sa[29] != 'A') || (!sa.EndsWith("#")) || (!sa.StartsWith("P")))
                {
                    /*
                    textBox1.AppendText("********"+sa);
                    printCount++;
                    if (printCount > 2)
                    {
                        printCount++;
                        printCount--;
                    }
                     */
                    continue;
                }
                //    int index = sa.IndexOf("00 IDTP");
                //    sa = sa.Substring(index-1, sa.Length - index+1);
                receiveProgramFile.Add(sa);
                this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "\r\n" + sa + "\r\n" });
                break;

            }
            seconds = 0;
            while (true)
            {
                sa = ReadTransferLine(200);
                if (sa == null)
                {
                    if (seconds > 1000)
                    {
                        break;
                    }

                    seconds = seconds + 200;
                    continue;
                }
                if ((sa.Length > 100) && (sa[29] == 'A') && sa.EndsWith("#"))
                {
                    receiveProgramFile.Add(sa);
                }

                this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { sa + "\r\n" });
                seconds = 0;

            }
            if (!receiveProgramFile[receiveProgramFile.Count - 1].StartsWith("$"))
            {
                receiveProgramFile.Add("$");
            }
            if (receiveProgramFile.Count != 255)
            {
                throw new IOException("Bad number of received programs from Oven. programs=" + receiveProgramFile.Count);

            }
            else
            {
                this.Invoke(new NoParamDelegate(RestoreButonEnableStatus));
                this.Invoke(new NoParamDelegate(saveReceivedUserProgramsEnable));

            }
            /*
            foreach (string l in receiveProgramFile)
            {
                textBox1.AppendText("Received :" + l);
            }
             */


        }
        private void ReceiveIntelHexDelegateMethod()
        {

            String sa = null;
            delayMs(200);
            connection.ClearInput();
            while ((sa = ReadTransferLine()) != null) ;
            WriteTransferLine("$B*");
            sa = ReadTransferLine(500);
            if (sa == null)
            {
                throw new IOException("Timeout in waiting for Oven to Respond to $B* command");
            }
            this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { sa + "\r\n" });
            if (!sa.Equals("$B*"))
            {
                throw new IOException("Bad respond to $B* ->" + sa);
            }
            int seconds = 0;
            receiveLogFile.Clear();
            //  int printCount = 0;
            while (true)
            {
                sa = ReadTransferLine(200);
                if (sa == null)
                {
                    if (seconds > 30000)
                    {
                        throw new IOException("Timeout in waiting for Oven to begin log file transfer");
                        //   Environment.Exit(8);
                        //   Application.Exit();
                    }

                    if (seconds % 1000 == 0)
                    {
                        this.Invoke(new NoParamDelegate(textBox1.Clear));
                        this.Invoke(new NoParamDelegate(printReceiveLogFileHelp));
                        this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "Wait seconds : " + seconds / 1000 + "  \r\n" });

                    }

                    seconds = seconds + 200;
                    continue;
                }
                if (!sa.Contains(":"))
                {
                    /*
                    textBox1.AppendText("********"+sa);
                    printCount++;
                    if (printCount > 2)
                    {
                        printCount++;
                        printCount--;
                    }
                     */
                    continue;
                }
                int index = sa.IndexOf(":");
                sa = sa.Substring(index, sa.Length - index);
                receiveLogFile.Add(sa);
                this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { sa + "\r\n" });
                break;

            }
            seconds = 0;
            while (true)
            {
                sa = ReadTransferLine(200);
                if (sa == null)
                {
                    if (seconds > 1000)
                    {
                        break;
                    }

                    seconds = seconds + 200;
                    continue;
                }
                if (sa.StartsWith(":"))
                {
                    receiveLogFile.Add(sa);
                }
                this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { sa + "\r\n" });
                seconds = 0;

            }
            checkIntelHexList(receiveLogFile);
            //   else
            {
                this.Invoke(new NoParamDelegate(RestoreButonEnableStatus));
                this.Invoke(new NoParamDelegate(saveReceivedLogEnable));

            }
        }

        static bool UpgradeStatus = false; // button2
        static bool SaveReceivedLogStatus = false; // button7
        static bool SendUsersProgramsStatus = false; //button5
        static bool SaveReceivedUsersPrograms = false; // button4
        void saveReceivedUserProgramsEnable()
        {
            button4.Enabled = true;
        }
        void saveReceivedLogEnable()
        {
            button7.Enabled = true;
        }
        void saveButonsEnableStatus()
        {
            UpgradeStatus = button2.Enabled; // button2
            SaveReceivedLogStatus = button7.Enabled; // button7
            SendUsersProgramsStatus = button5.Enabled; //button5
            SaveReceivedUsersPrograms = button4.Enabled; // button4
        }
        void DisableAllButons()
        {
            button2.Enabled = false; // button2
            button7.Enabled = false; // button7
            button5.Enabled = false; //button5
            button4.Enabled = false; // button4
            button1.Enabled = false; // button1
            button3.Enabled = false; // button3
            button8.Enabled = false; //button8
            button6.Enabled = false; // button6
            button10.Visible = true;
        }
        void RestoreButonEnableStatus()
        {
            button2.Enabled = UpgradeStatus; // button2
            button7.Enabled = SaveReceivedLogStatus; // button7
            button5.Enabled = SendUsersProgramsStatus; //button5
            button4.Enabled = SaveReceivedUsersPrograms; // button4
            button1.Enabled = true; // button1
            button3.Enabled = true; // button3
            button8.Enabled = true; //button8
            button6.Enabled = true; // button6
            button10.Visible = false;
        }
        private string ReadTransferLine(int timeout = 0)
        {
            return connection.ReadLine(timeout, transferCancellation.Token);
        }

        private void WriteTransferLine(string line)
        {
            transferCancellation.Token.ThrowIfCancellationRequested();
            connection.Port.WriteLine(line);
        }

        private void WriteTransferText(string text)
        {
            transferCancellation.Token.ThrowIfCancellationRequested();
            connection.Port.Write(text);
        }

        private void StartTransfer(ThreadStart transfer)
        {
            transferCancellation?.Dispose();
            transferCancellation = new CancellationTokenSource();
            CancellationToken cancellation = transferCancellation.Token;
            button10.Enabled = true;
            receiveThread = new Thread(() =>
            {
                try
                {
                    connection.RunTransfer(transfer, cancellation);
                }
                catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
                {
                    ReportTransferStopped("Serial transfer cancelled.");
                }
                catch (Exception error) when (OvenSerialConnection.IsPortError(error))
                {
                    ReportTransferStopped("Serial transfer stopped: " + error.Message);
                }
            });
            receiveThread.IsBackground = true;
            receiveThread.Start();
        }

        private void ReportTransferStopped(string message)
        {
            if (!IsDisposed && IsHandleCreated)
            {
                Invoke(new NoParamDelegate(() =>
                {
                    AppendTextToTextBox(message + Environment.NewLine);
                    RestoreButonEnableStatus();
                }));
            }
        }

        private void ReceiveThreatMethod()
        {
            String s = "Print in thtreat : ";
            int i = 0;
            while (true)
            {
                this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { s + i + "\r\n" });
                i++;
            }
        }
        private void button9_Click(object sender, EventArgs e)
        {
            if (!(receiveThread == null) && receiveThread.IsAlive)
            {
                return;
            }
            printReceiveLogFileHelp();
            saveButonsEnableStatus();
            DisableAllButons();
            StartTransfer(ReceiveIntelHexDelegateMethod);


        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (receiveThread == null)
            {
                return;
            }
            if (receiveThread.IsAlive)
            {
                button10.Enabled = false;
                transferCancellation.Cancel();
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {

            if (!(receiveThread == null) && receiveThread.IsAlive)
            {
                return;
            }
            //    printReceiveLogFileHelp();
            saveButonsEnableStatus();
            DisableAllButons();
            StartTransfer(ReceiveIntelHexDelegateMethod);



        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!(receiveThread == null) && receiveThread.IsAlive)
            {
                return;
            }
            //    printReceiveProgramFileHelp();
            saveButonsEnableStatus();
            DisableAllButons();
            StartTransfer(ReceiveUserProgramsFileDelegateMethod);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!(receiveThread == null) && receiveThread.IsAlive)
            {
                return;
            }
            printFlashHelp();
            saveButonsEnableStatus();
            DisableAllButons();
            StartTransfer(UpdateDelegateMethod);

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (!(receiveThread == null) && receiveThread.IsAlive)
            {
                return;
            }
            saveButonsEnableStatus();
            DisableAllButons();
            StartTransfer(SendUserProgramsDelegateMethod);


        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            FormEditorUserPrograms editor = new FormEditorUserPrograms();
            editor.Text = "Edit User Programs for E3000 furnace File :" + fileNamesave;
            editor.ShowDialog();
        }

        private void buttonLive_Click(object sender, EventArgs e)
        {
            LiveControlRequested?.Invoke(this, EventArgs.Empty);
        }

        private void buttonLiveProgram_Click(object sender, EventArgs e)
        {
            LiveProgrammingRequested?.Invoke(this, EventArgs.Empty);
        }

        string checkLanguageFile()
        {
            int j;
            int index;
            int adr;
            int len;
            int ch, chks;
            foreach (string ll in sFile)
            {
                if (ll[7] == '0' && ll[8] == '1') break;
                string qq = ll.Substring(1, 2);
                len = Convert.ToInt16(qq, 16);
                qq = ll.Substring(3, 4);
                adr = Convert.ToInt16(qq, 16);
                index = 9;
                for (j = 0; j < len; j++)
                {
                    qq = ll.Substring(index, 2);
                    bytePool[adr] = (byte)(Convert.ToInt16(qq, 16));
                    adr++;
                    index = index + 2;
                }
            }
            if (bytePool[0] != 0xaa ||
            bytePool[1] != 0xa5 ||
            bytePool[2] != 0x5a ||
            bytePool[3] != 0x55) return "BAD START OF LANGUAGE HEX FILE";
            adr = bytePool[4] + bytePool[5] * 256;
            chks = bytePool[6] + bytePool[7] * 256;
            ch = 1;
            for (j = 8; j < adr + 0; j++)
            {
                ch = ch + bytePool[j];
            }
            ch = ch % 0x10000;
            if (ch != chks) return "BAD CHECK SUM OF LANGUAGE HEX FILE";
            return null;
        }
        private void bChipHex_Click(object sender, EventArgs e)
        {
            if (IsTransferInProgress)
            {
                return;
            }

            openFileDialog1.Title = "Read E3000 Extra Text Chip from .hex file :";
            openFileDialog1.Filter = "Intel Hex Files|*.hex";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                String fileName = openFileDialog1.FileName;
                String line = null;
                using (StreamReader sr = new StreamReader(fileName, System.Text.Encoding.UTF8))
                {
                    int iLine = 1;
                    int bCount = 0;
                    int recType = 0;
                    sFile.Clear();
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (!line.StartsWith(":"))
                        {
                            error("Bad first char in line : " + iLine, 2);
                        }
                        line = line.Substring(1, line.Length - 1);
                        if (line.Length % 2 != 0)
                        {
                            error("Bad number of characters in line : " + iLine, 3);
                        }
                        if (line.Length < 10)
                        {
                            error("Number of chars is little from 10  in Line : " + iLine, 4);
                        }
                        bCount = int2bytes(line, 0);
                        recType = int2bytes(line, 6);
                        if (recType == 1)
                        {
                            sFile.Add(":" + line + "\r\n");
                            break;
                        }
                        if (recType == 4)
                        {
                            continue;
                        }
                        if (recType == 0)
                        {
                            if (bCount * 2 + 10 != line.Length)
                            {
                                error("Bad Number of Data Bytes  in Line : " + iLine, 4);
                            }
                            // int checkSum = 0;
                            //     Console.WriteLine("\n\n\n\n ");
                            if (!checkSum(line))
                            {
                                error("Bad CheckSum  in Line : " + iLine, 4);
                            }
                            //     if (checkSum % 256 != 0)
                            //     {
                            // error("Bad Checksum  in Line : " + iLine, 5);
                            //        Console.WriteLine("Bad Checksum  in Line : " + iLine);
                            //    }
                            sFile.Add(":" + line + "\r\n");
                        }
                        else
                        {
                            error("Bad record type  in Line : " + iLine, 4);

                        }

                        iLine++;
                    }
                    string qq = checkLanguageFile();
                    if (qq == null)
                    {
                        bChipUpgrade.Enabled = true;
                    }
                    else
                    {
                        error(qq, 8);
                    }

                }
            }
        }

        private void bChipUpgrade_Click(object sender, EventArgs e)
        {
            if (!(receiveThread == null) && receiveThread.IsAlive)
            {
                return;
            }
            saveButonsEnableStatus();
            DisableAllButons();
            StartTransfer(UpdateTextChipDelegateMethod);
        }







    }
}
