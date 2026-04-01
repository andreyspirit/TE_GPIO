using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TE_GPIO.Communication
{
    public interface ICommunication
    {
        bool Connected { get; }
        void OpenConnection();
        void CloseConnection();
        void Send(byte[] data, int offset, int count);
        int Receive(byte[] data, int offset, int count);
        void CleanBuffers();
    }


    public abstract class ConnectionParameters
    {

    }

    public class UnknownCommunication : ICommunication
    {
        public bool Connected => false;

        public void CleanBuffers()
        {
            throw new NotImplementedException(nameof(UnknownCommunication));
        }

        public void CloseConnection()
        {
            throw new NotImplementedException(nameof(UnknownCommunication));
        }

        public void OpenConnection()
        {
            throw new NotImplementedException(nameof(UnknownCommunication));
        }

        public int Receive(byte[] data, int offset, int count)
        {
            throw new NotImplementedException(nameof(UnknownCommunication));
        }

        public void Send(byte[] data, int offset, int count)
        {
            throw new NotImplementedException(nameof(UnknownCommunication));
        }
    }
}
