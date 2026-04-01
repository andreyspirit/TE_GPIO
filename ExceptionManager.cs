using System;

namespace TE_GPIO
{
    [Serializable]
    public class TeGpioException : Exception
    {
        private static readonly string ErrMsg = Environment.NewLine + "Please check power supply and connection.";

        public TeGpioException()
        {
        }

        public TeGpioException(string message)
        : base(message + ErrMsg)
        {
        }

        public TeGpioException(string message, Exception inner)
        : base(message + ErrMsg, inner)
        {
        }

        public TeGpioException(Exception inner)
        : base(inner.Message + ErrMsg, inner)
        {
        }
    }

    [Serializable]
    public class TeGpioInitException : TeGpioException
    {
        private static readonly string InitErrMsg = "Failed to initialize TE GPIO device." + Environment.NewLine + "Exception: ";

        public TeGpioInitException()
        {
        }

        public TeGpioInitException(string message)
            : base(InitErrMsg + message)
        {
        }

        public TeGpioInitException(string message, Exception inner)
        : base(InitErrMsg + message, inner)
        {
        }

        public TeGpioInitException(Exception inner)
        : base(InitErrMsg + inner.Message, inner)
        {
        }
    }

    [Serializable]
    public class TeGpioCommunicationException : TeGpioException
    {

        private static readonly string CommErrMsg = "Failed to communicate with TE GPIO device." + Environment.NewLine + "Exception: ";

        public TeGpioCommunicationException()
        {
        }

        public TeGpioCommunicationException(string message)
            : base(CommErrMsg + message)
        {
        }

        public TeGpioCommunicationException(string message, Exception inner)
        : base(CommErrMsg + message, inner)
        {
        }

        public TeGpioCommunicationException(Exception inner)
        : base(CommErrMsg + inner.Message, inner)
        {
        }
    }

    [Serializable]
    public class TeGpioMemoryOutOfRangeException : Exception
    {
        private static readonly string MemErrMsg = "Number of data required exceeds the memory capacity." + Environment.NewLine;

        public TeGpioMemoryOutOfRangeException()
        {
        }

        public TeGpioMemoryOutOfRangeException(string message)
            : base(MemErrMsg + message)
        {
        }

        public TeGpioMemoryOutOfRangeException(string message, Exception inner)
        : base(MemErrMsg + message, inner)
        {
        }

        public TeGpioMemoryOutOfRangeException(Exception inner)
        : base(MemErrMsg + inner.Message, inner)
        {
        }
    }
}
