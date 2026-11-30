using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace E3000Communicator
{
    internal sealed class OvenSerialConnection
    {
        private readonly object inputLock = new object();
        private readonly Queue<string> lines = new Queue<string>();
        private readonly StringBuilder partialLine = new StringBuilder();
        private readonly SemaphoreSlim portAccess = new SemaphoreSlim(1);
        private Task closeTask;

        private OvenSerialConnection(string name, int baudRate)
        {
            Port = new SerialPort(name, baudRate) { WriteTimeout = 500 };
            Port.DataReceived += ReceiveData;
        }

        internal SerialPort Port { get; }

        internal static Task<OvenSerialConnection> OpenAsync(string name, int baudRate)
        {
            return Task.Run(() =>
            {
                var connection = new OvenSerialConnection(name, baudRate);
                try
                {
                    connection.Port.Open();
                    return connection;
                }
                catch
                {
                    connection.Port.Dispose();
                    throw;
                }
            });
        }

        internal Task CloseAsync()
        {
            lock (inputLock)
            {
                if (closeTask == null)
                {
                    closeTask = Task.Run(DisposePort);
                    Monitor.PulseAll(inputLock);
                }

                return closeTask;
            }
        }

        private void DisposePort()
        {
            portAccess.Wait();
            try
            {
                Port.DataReceived -= ReceiveData;
                Port.Dispose();
            }
            finally
            {
                portAccess.Release();
            }
        }

        internal Task<string> ExchangeAsync(string command, int timeout, CancellationToken cancellation,
            string selectProgram = null)
        {
            return Task.Run(() =>
            {
                portAccess.Wait(cancellation);
                try
                {
                    ClearInput();
                    if (selectProgram != null)
                    {
                        SendProgramSelection(selectProgram, cancellation);
                        ClearInput();
                    }

                    cancellation.ThrowIfCancellationRequested();
                    Port.WriteLine(command);
                    if (timeout == 0)
                    {
                        Thread.Sleep(100);
                        return null;
                    }

                    return ReadLine(timeout, cancellation);
                }
                finally
                {
                    portAccess.Release();
                }
            }, cancellation);
        }

        private void SendProgramSelection(string command, CancellationToken cancellation)
        {
            cancellation.ThrowIfCancellationRequested();
            Port.WriteLine(command);
            Thread.Sleep(100);
        }

        internal void RunTransfer(ThreadStart transfer, CancellationToken cancellation)
        {
            portAccess.Wait(cancellation);
            try
            {
                cancellation.ThrowIfCancellationRequested();
                transfer();
            }
            finally
            {
                portAccess.Release();
            }
        }

        internal void ClearInput()
        {
            lock (inputLock)
            {
                if (closeTask != null)
                {
                    throw new InvalidOperationException("The COM port is closing.");
                }

                lines.Clear();
                partialLine.Clear();
            }
        }

        internal string ReadLine(int timeout = 0, CancellationToken cancellation = default(CancellationToken))
        {
            var elapsed = Stopwatch.StartNew();
            lock (inputLock)
            {
                while (true)
                {
                    cancellation.ThrowIfCancellationRequested();
                    if (closeTask != null)
                    {
                        throw new InvalidOperationException("The COM port is closing.");
                    }

                    if (lines.Count != 0)
                    {
                        return lines.Dequeue();
                    }

                    long remaining = timeout - elapsed.ElapsedMilliseconds;
                    if (remaining <= 0)
                    {
                        return null;
                    }

                    Monitor.Wait(inputLock, (int)Math.Min(remaining, 25));
                }
            }
        }

        private void ReceiveData(object sender, SerialDataReceivedEventArgs e)
        {
            string received;
            try
            {
                received = Port.ReadExisting();
            }
            catch (Exception error) when (IsPortError(error))
            {
                return;
            }

            lock (inputLock)
            {
                if (closeTask != null)
                {
                    return;
                }

                foreach (char character in received)
                {
                    if (character == '\r')
                    {
                        lines.Enqueue(partialLine.ToString());
                        partialLine.Clear();
                    }
                    else if (character != '\n')
                    {
                        partialLine.Append(character);
                    }
                }

                Monitor.PulseAll(inputLock);
            }
        }

        internal static void ValidateReply(string reply, char command, int length)
        {
            if (reply == null)
            {
                throw new TimeoutException("No response from the oven.");
            }

            if (reply.Length != length || reply[0] != command)
            {
                throw new FormatException("Invalid response from the oven.");
            }

            for (int index = 1; index < reply.Length; index++)
            {
                bool isProgramName = command == 'J' && index >= 3 && index < 11;
                if (!isProgramName && !Uri.IsHexDigit(reply[index]))
                {
                    throw new FormatException("Invalid response from the oven.");
                }
            }
        }

        internal static bool IsPortError(Exception error)
        {
            return error is IOException || error is UnauthorizedAccessException ||
                error is InvalidOperationException || error is TimeoutException;
        }
    }
}
