using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TE_GPIO.Communication
{
    [Serializable]
    public class RS232ConnectionParameters : ConnectionParameters
    {
        public string PortName { get; set; } = "COM1";
        public int BaudRate { get; set; } = 9600;
        public Parity Parity { get; set; } = Parity.None;
        public int DataBits { get; set; } = 8;
        public StopBits StopBits { get; set; } = StopBits.One;
        public int ReadTimeout { get; set; } = 2000;
        public int WriteTimeout { get; set; } = 2000;
    }

    public class RS232Communication : ICommunication, IDisposable
    {
        private readonly SerialPort rs232Port;
        public bool Connected => rs232Port.IsOpen;
        public string GetPortName => rs232Port.PortName;

        public RS232Communication(RS232ConnectionParameters connParam)
        {

            rs232Port = new SerialPort
            {
                PortName = connParam.PortName,
                BaudRate = connParam.BaudRate,
                ReadTimeout = connParam.ReadTimeout,
                WriteTimeout = connParam.WriteTimeout,
                Parity = connParam.Parity,
                DataBits = connParam.DataBits,
                StopBits = connParam.StopBits
            };
        }

        public void CloseConnection()
        {
            if (rs232Port.IsOpen)
            {
                rs232Port.Close();
            }
        }

        public void Dispose()
        {
            CloseConnection();
        }

        public void OpenConnection()
        {
            if (rs232Port.IsOpen)
            {
                return;
            }
            else
            {
                rs232Port.Open();
                CleanBuffers();
            }
        }

        public int Receive(byte[] data, int offset, int count)
        {
            return rs232Port.Read(data, offset, count);
        }

        public void Send(byte[] data, int offset, int count)
        {
            rs232Port.Write(data, offset, count);
        }

        public void CleanBuffers()
        {
            rs232Port.DiscardInBuffer();
            rs232Port.DiscardOutBuffer();
        }
    }
}