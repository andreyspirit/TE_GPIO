using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TE_GPIO.Memory
{
    public interface IMemory<T> where T : struct
    { 
        T Capacity { get; }
        T GetActualNumberOfBytesToWrite(T requiredWriteAddress, T requiredNumberOfBytes);
        //bool IsMemoryLimitExceeded(T requiredWriteAddress, T requiredDataLength);
    }

    public class EEPROM_24LC64 : IMemory<ushort>
    {
        private const ushort PAGE_BUFFER_SIZE = 32;
        public ushort Capacity => 8192;


        public ushort GetActualNumberOfBytesToWrite(ushort requiredWriteAddress, ushort requiredNumberOfWritingBytes)
        {
            if (IsMemoryLimitExceeded(requiredWriteAddress, requiredNumberOfWritingBytes))
            {
                throw new MemoryOutOfRangeException();
            }
           
            ushort res = (ushort)(PAGE_BUFFER_SIZE - (requiredWriteAddress % PAGE_BUFFER_SIZE));
            return (res <= requiredNumberOfWritingBytes) ? res : requiredNumberOfWritingBytes;
        }

        private bool IsMemoryLimitExceeded(ushort requiredWriteAddress, ushort requiredDataLength)
        {
            if (!(requiredWriteAddress + requiredDataLength < Capacity))
            {
                return true;            
            }

            return false;
        }
    }

    [Serializable]
    public class MemoryOutOfRangeException : Exception
    {
        private static readonly string MemErrMsg = "Number of data required to write exceeds the memory capacity." + Environment.NewLine;

        public MemoryOutOfRangeException()
            : base(MemErrMsg)
        {
        }

        public MemoryOutOfRangeException(string message)
            : base(MemErrMsg + message)
        {
        }

        public MemoryOutOfRangeException(string message, Exception inner)
        : base(MemErrMsg + message, inner)
        {
        }
    }
}
