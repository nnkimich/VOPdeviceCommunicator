using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Threading;

namespace E15Communicator
{

    public partial class MainE15CommForm : Form
    {
        private Thread receiveThread;
        delegate void StringParamDelegate(string str);
        delegate void NoParamDelegate();
        public static List<string> sFile = new List<string>();
        public static List<string> receiveProgramFile = new List<string>();
        public static List<string> receiveLogFile = new List<string>();
        public static List<string> sendProgramFile = new List<string>();
        public static string COMDescription;
        public static void error(String text, int code)
        {
            MessageBox.Show(text);
            Environment.Exit(code);
        }
        public bool IsTransferInProgress
        {
            get { return receiveThread != null && receiveThread.IsAlive; }
        }

        public MainE15CommForm()
        {
            InitializeComponent();
            if (SerialPortTest.SerialPortTest.furnaceType == SerialPortTest.FurnaceType.ZMS)
            {
                button9.Visible = false;
            }
            this.Text = "E15 Communicator via COM port " + E1000CommunicatorData.port;
            COMDescription = (E1000CommunicatorData.port + " is openning succesfully\r\n");
            textBox1.AppendText(COMDescription);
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
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            if (E1000CommunicatorData.isE1000)
            {
                openFileDialog1.Title = "Read E15 firmware from .hex file :";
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
                textBox1.AppendText("To transfer firmware to E15, follow these steps:\r\n");
                textBox1.AppendText("   1. Power off E15\r\n");
                textBox1.AppendText("   2. Press the encoder on E15\r\n");
                textBox1.AppendText("   3. With the encoder pressed, power on E15\r\n");
                textBox1.AppendText("   4. Release the encoder after 5 seconds\r\n");
                textBox1.AppendText("   5. Press Upgrade in E15 Communicator\r\n");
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
                sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(1000);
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
            SerialPortTest.SerialPortTest.myPort.Write(" ");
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
            while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
            int i = 1;
            foreach (string s in sFile)
            {
                SerialPortTest.SerialPortTest.myPort.Write(s);
                if ((sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(300)) == null)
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
            while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
            int seconds = 0;
            receiveProgramFile.Clear();
            while (true)
            {
                sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(200);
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
                sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(200);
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

        private void button6_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Read user programs from file :";
            openFileDialog1.Filter = "All Files|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                String fileName = openFileDialog1.FileName;
                String line = null;
                sendProgramFile.Clear();
                using (StreamReader sr = new StreamReader(fileName, System.Text.Encoding.UTF8))
                {
                    //   int iLine = 1;
                    //   int bCount = 0;
                    //   int recType = 0;

                    while ((line = sr.ReadLine()) != null)
                    {
                        if (line.Contains(" IDTP=") && line.EndsWith("#"))
                        {
                            sendProgramFile.Add(line);
                        }
                        if (line.StartsWith("$"))
                        {
                            break;
                        }

                    }
                    sendProgramFile.Add("$");
                    printSendProgramFileHelp();
                    button5.Enabled = true;
                    //   foreach (String s in sFile)
                    //   {
                    //        textBox1.AppendText(s);
                    //   }
                }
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
                SerialPortTest.SerialPortTest.myPort.WriteLine(s);
                delayMs(500);

                if (!s.Equals("$"))
                {
                    textBox1.AppendText("send line : " + s.Substring(0, 40) + "\r\n");
                    /*
                      if (SerialPortTest.SerialPortTest.isE1000)
                      {
                          textBox1.AppendText(SerialPortTest.SerialPortTest.getLineFromRS232());
                      }
                     */
                }


            }

        }

        private void button8_Click_Without_threat(object sender, EventArgs e)
        {
            printReceiveLogFileHelp();
            String sa = null;
            while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
            int seconds = 0;
            receiveLogFile.Clear();
            //  int printCount = 0;
            while (true)
            {
                sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(200);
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
                sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(200);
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

        }
        private void AppendTextToTextBox(String ss)
        {
            textBox1.AppendText(ss);
        }
        private void SendUserProgramsDelegateMethod()
        {
            String sa = null;
            SerialPortTest.SerialPortTest.clearRxBuffer();
            while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
            SerialPortTest.SerialPortTest.myPort.WriteLine("$A*");
            sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(1000);
            if (sa == null)
            {
                error("Timeout in waiting for Oven to Respond to identification", 5);
            }
            this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { sa + "\r\n" });
            if (!sa.StartsWith("$AE15"))
            {
                error("Bad respond to $A* ->" + sa, 5);
            }

            string rep = " CeramicMaster E15 ver=" + sa.Substring(5, 2);
            if (sa.EndsWith("0"))
            {
                rep = rep + " StandByNoMove";
            }
            else if (sa.EndsWith("1"))
            {
                rep = rep + " StandByMoveDown";
            }
            else if (sa.EndsWith("2"))
            {
                rep = rep + " StandByMoveUp";
            }
            else if (sa.EndsWith("3"))
            {
                rep = rep + " ProgramRun";
            }
            this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { rep + "\r\n" });
            if (!sa.EndsWith("0"))
            {
                error("Bad program E15 mode for log download ->" + sa, 5);
            }
            delayMs(200);
            SerialPortTest.SerialPortTest.myPort.WriteLine("$D*");
            sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(500);
            if (sa == null)
            {
                error("Timeout in waiting for Oven to Respond to $D* command", 5);
            }
            this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { sa + "\r\n" });
            if (!sa.Equals("$D*"))
            {
                error("Bad respond to $D* ->" + sa, 5);
            }
            string aa;
            while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
            foreach (string s in sendProgramFile)
            {
                aa = s + "*";
                SerialPortTest.SerialPortTest.myPort.WriteLine(aa);
                if (aa.Equals("$*"))
                {
                    this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "send line : $* \r\n" });
                }
                else
                {
                    this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "send line : " + aa.Substring(0, 40) + "\r\n" });
                }
                sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(1000);
                if (sa == null)
                {
                   
                        error("Timeout in waiting for USB Serial port transfer\r", 5);
                     
                }
                this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] {"R: "+ sa + "\r\n" });
                if (aa[0] != sa[0])
                {
                    this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "Error line :\r\n" });
                    this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] {  aa + "\r\n" });
                    error("Error : "+sa, 5);
                }
                while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
                delayMs(100);

            }
            this.Invoke(new NoParamDelegate(RestoreButonEnableStatus));
        }
        private void UpdateDelegateMethod()
        {
            String sa = null;
            int seconds = 0;
            SerialPortTest.SerialPortTest.clearRxBuffer();
            while (true)
            {
                sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(1000);
                if (sa == null)
                {
                    if (seconds > 30)
                    {
                        error("Timeout in waiting for USB Serial port transfer\r", 5);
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
            /*
            Console.WriteLine(inBuffer);
            foreach (char c in inBuffer)
            {
                Console.WriteLine(c+"                                 Int:"+(int)c);
            }
             */
            SerialPortTest.SerialPortTest.myPort.Write(" ");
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
            this.Invoke(new NoParamDelegate(textBox1.Clear));
            Console.Beep(3000, 5000);
            while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
            int i = 1;
            foreach (string s in sFile)
            {
                SerialPortTest.SerialPortTest.myPort.Write(s);
                if ((sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(300)) == null)
                {
                    this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "line:" + i + "  _____________  " + s });

                }
                else
                {
                    this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "line:" + i + "  " + sa + "  " + s });

                }
                i++;
            }
            this.Invoke(new NoParamDelegate(RestoreButonEnableStatus));
        }
        private void ReceiveUserProgramsFileDelegateMethod()
        {
            //  printReceiveProgramFileHelp();
            String sa = null;
            SerialPortTest.SerialPortTest.clearRxBuffer();
            while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
            SerialPortTest.SerialPortTest.myPort.WriteLine("$A*");
            sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(1000);
            if (sa == null)
            {
                error("Timeout in waiting for Oven to Respond to identification", 5);
            }
            this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { sa + "\r\n" });
            if (!sa.StartsWith("$AE15"))
            {
                error("Bad respond to $A* ->" + sa, 5);
            }

            string rep = " CeramicMaster E15 ver=" + sa.Substring(5, 2);
            if (sa.EndsWith("0"))
            {
                rep = rep + " StandByNoMove";
            }
            else if (sa.EndsWith("1"))
            {
                rep = rep + " StandByMoveDown";
            }
            else if (sa.EndsWith("2"))
            {
                rep = rep + " StandByMoveUp";
            }
            else if (sa.EndsWith("3"))
            {
                rep = rep + " ProgramRun";
            }
            this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { rep + "\r\n" });
            if (!sa.EndsWith("0"))
            {
                error("Bad program E15 mode for log download ->" + sa, 5);
            }
            delayMs(200);
            SerialPortTest.SerialPortTest.myPort.WriteLine("$C*");
            sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(500);
            if (sa == null)
            {
                error("Timeout in waiting for Oven to Respond to $C* command", 5);
            }
            this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { sa + "\r\n" });
            if (!sa.Equals("$C*"))
            {
                error("Bad respond to $C* ->" + sa, 5);
            }
            int seconds = 0;
            receiveProgramFile.Clear();
            //  int printCount = 0;
            while (true)
            {
                sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(200);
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
                        this.Invoke(new NoParamDelegate(textBox1.Clear));
                        this.Invoke(new NoParamDelegate(printReceiveProgramFileHelp));
                        this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "Wait seconds : " + seconds / 1000 + "  \r\n" });

                    }

                    seconds = seconds + 200;
                    continue;
                }
                //         this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { "\r\n" + sa + "\r\n" });
                if (sa.Length < 10 || (!sa.Contains("IDTP")) || (!sa.EndsWith("#")) || (!sa.StartsWith("P")))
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
                sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(200);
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

                this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { sa + "\r\n" });
                seconds = 0;

            }
            if (!receiveProgramFile[receiveProgramFile.Count - 1].StartsWith("$"))
            {
                receiveProgramFile.Add("$");
            }
            if (receiveProgramFile.Count != 202)
            {
                error("Bad number of received programs from Oven. programs=" + receiveProgramFile.Count, 7);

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
            SerialPortTest.SerialPortTest.clearRxBuffer();
            while ((sa = SerialPortTest.SerialPortTest.getLineFromRS232()) != null) ;
            SerialPortTest.SerialPortTest.myPort.WriteLine("$A*");
            sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(1000);
            if (sa == null)
            {
                error("Timeout in waiting for Oven to Respond to identification", 5);
            }
            this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { sa + "\r\n" });
            if (!sa.StartsWith("$AE15"))
            {
                error("Bad respond to $A* ->" + sa, 5);
            }

            string rep = " CeramicMaster E15 ver=" + sa.Substring(5, 2);
            if (sa.EndsWith("0"))
            {
                rep = rep + " StandByNoMove";
            }
            else if (sa.EndsWith("1"))
            {
                rep = rep + " StandByMoveDown";
            }
            else if (sa.EndsWith("2"))
            {
                rep = rep + " StandByMoveUp";
            }
            else if (sa.EndsWith("3"))
            {
                rep = rep + " ProgramRun";
            }
            this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { rep + "\r\n" });
            if (!sa.EndsWith("0"))
            {
                error("Bad program E15 mode for log download ->" + sa, 5);
            }
            delayMs(200);
            SerialPortTest.SerialPortTest.myPort.WriteLine("$B*");
            sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(500);
            if (sa == null)
            {
                error("Timeout in waiting for Oven to Respond to $B* command", 5);
            }
            this.Invoke(new StringParamDelegate(AppendTextToTextBox), new object[] { sa + "\r\n" });
            if (!sa.Equals("$B*"))
            {
                error("Bad respond to $B* ->" + sa, 5);
            }
            int seconds = 0;
            receiveLogFile.Clear();
            //  int printCount = 0;
            while (true)
            {
                sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(200);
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
                sa = SerialPortTest.SerialPortTest.getLineFromRS232WithTimeout(200);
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
            receiveThread = new Thread(new ThreadStart(ReceiveIntelHexDelegateMethod));
            receiveThread.IsBackground = true;
            receiveThread.Start();


        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (receiveThread == null)
            {
                return;
            }
            if (receiveThread.IsAlive)
            {
                receiveThread.Abort();
                RestoreButonEnableStatus();

            }
        }

        private void button8_Click(object sender, EventArgs e)
        {

            // SerialPortTest.SerialPortTest.myPort.BaudRate = 38400;
            delayMs(500);
            if (!(receiveThread == null) && receiveThread.IsAlive)
            {
                return;
            }
            printReceiveLogFileHelp();
            saveButonsEnableStatus();
            DisableAllButons();
            receiveThread = new Thread(new ThreadStart(ReceiveIntelHexDelegateMethod));
            receiveThread.IsBackground = true;
            receiveThread.Start();



        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!(receiveThread == null) && receiveThread.IsAlive)
            {
                return;
            }
            printReceiveProgramFileHelp();
            saveButonsEnableStatus();
            DisableAllButons();
            receiveThread = new Thread(new ThreadStart(ReceiveUserProgramsFileDelegateMethod));
            receiveThread.IsBackground = true;
            receiveThread.Start();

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
            receiveThread = new Thread(new ThreadStart(UpdateDelegateMethod));
            receiveThread.IsBackground = true;
            receiveThread.Start();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (!(receiveThread == null) && receiveThread.IsAlive)
            {
                return;
            }
            saveButonsEnableStatus();
            DisableAllButons();
            receiveThread = new Thread(new ThreadStart(SendUserProgramsDelegateMethod));
            receiveThread.IsBackground = true;
            receiveThread.Start();


        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            FormEditorUserPrograms FormEditor = new FormEditorUserPrograms();
            string caption = null;
            if (SerialPortTest.SerialPortTest.furnaceType == SerialPortTest.FurnaceType.E10)
            {
                caption = "Edit User Programs for E10 furnace";
            }
            else if (SerialPortTest.SerialPortTest.furnaceType == SerialPortTest.FurnaceType.E1000)
            {
                caption = "Edit User Programs for E1000/pressceramic furnace";
            }
            // else if (SerialPortTest.SerialPortTest.furnaceType == SerialPortTest.FurnaceType.ZMS)
            // {
            //     caption = "Edit User Programs for ZirconMaster S furnace";
            //  }
            else
            {
                this.button9.Enabled = false;
                return;
            }
            FormEditor.Text = caption;
            FormEditor.ShowDialog();
        }

        private void buttonLive_Click(object sender, EventArgs e)
        {
            LiveControlForm lv = new LiveControlForm();
            lv.ShowDialog();
        }

        private void buttonLiveProgram_Click(object sender, EventArgs e)
        {
            LiveProgramForm lp = new LiveProgramForm();
            lp.Text = "CeramicMaster E15 live programming via COM port " + E1000CommunicatorData.port;
            lp.ShowDialog();
        }







    }
}
