using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
using System.IO;

namespace SerialPortTest
{
    [Serializable()]
    public enum FurnaceType
    {
        E1000,E10,ZMS,none

    }
    public class SerialPortTest
    {
        public static FurnaceType furnaceType = FurnaceType.E1000;
        public static bool isE1000 = true;
        public static SerialPort myPort;
        public static string inBuffer = "";
        public static string allBuffer = "";
        public static bool isRecieveAll = false;
        public static List<string> sFile = new List<string>();
        public static bool isHitSpaceReceived = false;
        public static Queue<string> inQu = new Queue<string>();
        public static bool isQuFree = true;
        public static String keyData = "0123456789QWERTYUIOPASDFGHJKLZXCVBNM";
        public static void clearRxBuffer()
        {
            inBuffer="";
            allBuffer="";
            inQu.Clear();
            isQuFree=true;
        }
        public static string printCOMPorts(List<Win32DeviceMgmt.DeviceInfo> devIn)
        {
            int i;
            int k;
            String s = "";
            Console.WriteLine("");
            while (true)
            {
                Console.WriteLine("  SELECT FROM AVAILABLE COM PORTS WITH THE KEYS ");

                k = devIn.Count;
                for (i = 0; i < k; i++)
                {
                    s = "[" + keyData[i] + "]      [" + devIn[i].name + "][" + devIn[i].decsription + "]";
                    Console.WriteLine(s);
                }
                while (!Console.KeyAvailable) ;
                System.ConsoleKeyInfo key = Console.ReadKey();
                if (key.Key == ConsoleKey.Escape)
                {
                    return null;
                }
                else
                {
                    int index = keyData.IndexOf((char)key.Key);
                    if (index < 0)
                    {
                        Console.Beep();
                        continue;
                    }

                    if (index >= devIn.Count)
                    {
                        Console.Beep();
                        continue;
                    }
                    return devIn[index].name;
                }

            }

        }
        public static string printHexFileName()
        {
            int i;
            int k;
            String s = "";
            Console.WriteLine("");
            string[] names = Directory.GetFiles(System.IO.Directory.GetCurrentDirectory());
            List<String> hexFiles = new List<string>();
            foreach (string sab in names)
            {
                if (sab.EndsWith(".hex"))
                {
                    hexFiles.Add(sab);
                }
            }
           
            
            while (true)
            {
                Console.WriteLine("  SELECT FROM AVAILABLE .hex Files in Program Directory ");

                k = hexFiles.Count;
                for (i = 0; i < k; i++)
                {
                    s = "[" + keyData[i] + "]      [" + Path.GetFileName(hexFiles[i]) + "]" ;
                    Console.WriteLine(s);
                }
                while (!Console.KeyAvailable) ;
                System.ConsoleKeyInfo key = Console.ReadKey();
                if (key.Key == ConsoleKey.Escape)
                {
                    return null;
                }
                else
                {
                    int index = keyData.IndexOf((char)key.Key);
                    if (index < 0)
                    {
                        Console.Beep();
                        continue;
                    }

                    if (index >= hexFiles.Count)
                    {
                        Console.Beep();
                        continue;
                    }
                    return hexFiles[index];
                }

            }
             

        }
        public static string getLineFromRS232NoReturn()
        {
            while (inQu.Count == 0) ;

            {
                isQuFree = false;
                string s = inQu.Dequeue();
                isQuFree = true;
                return s;
            }
        }
        public static string getLineFromRS232()
        {
            if (inQu.Count == 0)
            {
                return null;
            }
            else
            {
                isQuFree = false;
                string s = inQu.Dequeue();
                isQuFree = true;
                return s;
            }
        }
        public static string getLineFromRS232WithTimeout(int miliseconds)
        {
            int timeEnd = Environment.TickCount + miliseconds;
            while (true)
            {
                if (inQu.Count == 0)
                {
                    if (Environment.TickCount > timeEnd)
                    {
                        return null;
                    }
                }
                else
                {
                    isQuFree = false;
                    string s = inQu.Dequeue();
                    isQuFree = true;
                    return s;
                }
            }
        }
        static int searchCR(string l)
        {
            int i = 0;
            bool q = false;
            foreach (char c in l)
            {
                if (c == '\r')
                {
                    q = true;
                    break;
                }
                i++;
            }
            if (q)
            {
                return i;
            }
            else
            {
                return -1;
            }
        }
        public static void myPortReceiver(object sender, SerialDataReceivedEventArgs e)
        {
         //   if (isQuFree)
            if(true)
            {
                try
                {
                    String s = myPort.ReadExisting();
                    //    Console.WriteLine(s);
                    foreach (char c in s)
                    {
                        if (c != '\n')
                        {
                            inBuffer += c;
                            allBuffer += c;
                        }
                    }
                    
                    /*   // Original transfer from inBuffer to inQu
                     int index = searchCR(inBuffer);
                     if (index >= 0)
                     {
                         String q = inBuffer.Substring(0, index);
                         //    Console.WriteLine(q + "        length:" + q.Length);
                         inQu.Enqueue(q);
                         //    Console.WriteLine(q);
                         inBuffer = inBuffer.Substring(index + 1, inBuffer.Length - index - 1);
                     }
                      */
                    // End of original transfer from inBuffer to inQu
                    int index;
                    while ((index = searchCR(inBuffer)) >= 0)
                    {
                        String q = inBuffer.Substring(0, index);
                        inQu.Enqueue(q);
                        inBuffer = inBuffer.Substring(index + 1, inBuffer.Length - index - 1);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }

        }

        public static void myPortReceiverOld(object sender, SerialDataReceivedEventArgs e)
        {
            if (isQuFree)
           
            {
                try
                {
                    String s = myPort.ReadExisting();
                    //    Console.WriteLine(s);
                    foreach (char c in s)
                    {
                        if (c != '\n')
                        {
                            inBuffer += c;
                        }
                    }

                       // Original transfer from inBuffer to inQu
                     int index = searchCR(inBuffer);
                     if (index >= 0)
                     {
                         String q = inBuffer.Substring(0, index);
                         //    Console.WriteLine(q + "        length:" + q.Length);
                         inQu.Enqueue(q);
                         //    Console.WriteLine(q);
                         inBuffer = inBuffer.Substring(index + 1, inBuffer.Length - index - 1);
                     }
                      
                    // End of original transfer from inBuffer to inQu
                  
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
            }

        }
         static void error(string data,int exitCode)
        {
            Console.WriteLine(data);
            Console.WriteLine("Press any key to exit");
            while (!Console.KeyAvailable) ;
            Environment.Exit(exitCode);
        }
        static int int2bytes(String line, int i)
        {
            int sum = 0;
            int j = (int)line[i];
            if (j >= 'A')
            {
                j = j - 'A'+10;
            }
            else
            {
                j = j - '0';
            }
            sum = j * 16;
            j = (int)line[i+1];
            if (j >= 'A')
            {
                j = j - 'A'+10;
            }
            else
            {
                j = j - '0';
            }
            return sum+j;
        }
       

        static int int1byte(String line, int i)
        {
            
            int j = (int)line[i];
            if (j >= 'A')
            {
                j = j - 'A'+10;
            }
            else
            {
                j = j - '0';
            }
            return j;
           
        }
        static bool checkSum(String line)
        {
            int chk=0;
            int byt1 = 0;
            int i = 0;
            int k = line.Length / 2;
            for (i = 0; i < k; i++)
            {
                byt1 = (int2bytes(line, 2 * i));
                chk = chk + byt1;
          //      Console.WriteLine(String.Format("{0}{1} -> {2}    sum = {3}", line[2 * i], line[2 * i + 1], byt1.ToString("X"), chk.ToString("X")));
            }
            if (chk%256 == 0) return true;
            else return false; 
        }
        //        static void Main(string[] args)
        //        {
        //      //             bool ze = checkSum("10040100F3F401E0012D58823200328A8232004138");

        //            List<Win32DeviceMgmt.DeviceInfo> devIn = Win32DeviceMgmt.GetAllCOMPorts();
        //            String port = printCOMPorts(devIn);
        //            Console.WriteLine("\r");
        //            Console.WriteLine("   ");
        //            Console.WriteLine();
        //            Console.WriteLine(port + "  is Selected");
        //            /*
        //            String[] portsNames = SerialPort.GetPortNames();
        //            foreach (string s in portsNames)
        //            {
        //                Console.WriteLine(s);
        //            }
        //             */
        //            String fileName = printHexFileName();
        //            String line;
        //            //   using (StreamReader sr = new StreamReader("d:\\MY_PROJ\\PressNew\\PNGlidewellTrial\\Hex\\PNGlidewellTrial.hex", System.Text.Encoding.UTF8))
        //            Console.WriteLine(" ");
        //            using (StreamReader sr = new StreamReader(fileName, System.Text.Encoding.UTF8))
        //            {
        //                int iLine = 1;
        //                int bCount = 0;
        //                int recType = 0;

        //                while ((line = sr.ReadLine()) != null)
        //                {
        //                    if (!line.StartsWith(":"))
        //                    {
        //                        error("Bad first char in line : " + iLine, 2);
        //                    }
        //                    line = line.Substring(1, line.Length - 1);
        //                    if (line.Length % 2 != 0)
        //                    {
        //                        error("Bad number of characters in line : "+iLine, 3);
        //                    }
        //                    if (line.Length <10)
        //                    {
        //                        error("Number of chars is little from 10  in Line : "+iLine, 4);
        //                    }
        //                    bCount = int2bytes(line, 0);
        //                    recType = int2bytes(line, 6);
        //                    if (recType == 1)
        //                    {
        //                        sFile.Add(":"+line + "\n");
        //                        break;
        //                    }
        //                    if (recType == 4)
        //                    {
        //                        continue;
        //                    }
        //                    if (recType == 0)
        //                    {
        //                        if (bCount*2 + 10 != line.Length)
        //                        {
        //                            error("Bad Number of Data Bytes  in Line : " + iLine, 4);
        //                        }
        //                        if (!checkSum(line))
        //                        {
        //                            error("Bad CheckSum  in Line : " + iLine, 4);
        //                        }

        //                        sFile.Add(":"+line + "\n");
        //                    }
        //                    else
        //                    {
        //                        error("Bad record type  in Line : " + iLine, 4);

        //                    }

        //                    iLine++;
        //                }
        //            }
        //            myPort = new SerialPort(port, 9600);
        //            myPort.DataReceived += new SerialDataReceivedEventHandler(myPortReceiver);
        //            try
        //            {
        //                myPort.Open();
        //            }
        //            catch (Exception )
        //            {
        //                error(port + " :  bad port openning", 1);
        //            }
        //            Console.WriteLine("\n\n\n");
        //            Console.WriteLine("COM Port and File Selection is OK");
        //            Console.WriteLine("To transfer firmware to Ceramicmaster(PressCeramicMaster) E1000 do this  steps:");
        //            Console.WriteLine("   1. Power off E1000");
        //            Console.WriteLine("   2. Press ENTER key on E1000 keyboard");
        //            Console.WriteLine("   3. With pressed key ENTER Power on E1000");
        //            Console.WriteLine("   4. Press Off ENTER key");


        //            //    while (!isRecieveAll) ;
        //            //    while (!isHitSpaceReceived) ;
        //            String sa = null;
        //            while (true)
        //            {
        //                sa = getLineFromRS232();
        //                if (sa == null)
        //                {
        //                    continue;
        //                }
        //                Console.WriteLine(sa);
        //                if (sa.Contains("Hit Space-"))
        //                {
        //                    break;
        //                }

        //            }
        //            /*
        //            Console.WriteLine(inBuffer);
        //            foreach (char c in inBuffer)
        //            {
        //                Console.WriteLine(c+"                                 Int:"+(int)c);
        //            }
        //             */
        //            myPort.Write(" ");
        //            /*
        //            while (true)
        //            {
        //                sa = getLineFromRS232();
        //                if (sa == null)
        //                {
        //                    continue;
        //                }
        //                Console.WriteLine(sa);
        //                if (sa.Contains(":"))
        //                {
        //                    break;
        //                }
        //            }
        //             */
        //            Console.Beep(3000, 5000);
        //            while ((sa = getLineFromRS232()) != null) ;
        //            int i = 1;
        //            foreach (string s in sFile)
        //            {
        //                myPort.Write(s);
        //                if ((sa = getLineFromRS232WithTimeout(300)) == null)
        //                {
        //                    Console.WriteLine("line:" + i + "  _____________  " + s);
        //                }
        //                else
        //                {
        //                    Console.WriteLine("line:" + i + "  " + sa + "  " + s);
        //                }
        //                i++;
        //            }
        //            Environment.Exit(0);

        //        }
    }
}
