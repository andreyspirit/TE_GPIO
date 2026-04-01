using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TE_GPIO.Communication;
using TE_GPIO.Memory;

namespace TE_GPIO
{
    public class TE_GPIO_Driver : IDisposable
    {
        private readonly ICommunication communicationManager;

        private const ushort MEMORY_CAPACITY = 8192; // 2^13
        private const ushort MAX_BYTES_WRITE = 11;
        private const ushort MAX_BYTES_READ = 49;
        private const ushort PAGE_BUFFER_SIZE = 32;

        public TE_GPIO_Driver(ConnectionParameters connParam)
        {
            communicationManager = new ConcreteCommunicationFactory().Create(connParam);
        }


        #region Driver Public Methods
        public void Init()
        {
            try
            {
                communicationManager.OpenConnection();
                CardInitialization();
            }
            catch (TimeoutException ex)
            {
                throw new TeGpioInitException(ex.Message);
            }          
            catch (Exception ex)
            {
                throw new TeGpioInitException(ex.Message, ex);
            }
        }
        public void Dispose()
        {
            communicationManager.CloseConnection();
        }
        public void SetDiscrete<TDIO>(TDIO signalName, bool enableSignal)
               where TDIO : Enum
        {
            var att = AttributeExtractorExtensions.GetActualEnumerationAttribute<TDIO, I2cSlaveAddressAttribute>();
            byte[] actualValue = ReadI2C(att.Address, 1);

            if (enableSignal)
            {
                WriteI2C(att.Address, (byte)(actualValue[0] & signalName.ToByte()));
            }
            else
            {
                WriteI2C(att.Address, (byte)(actualValue[0] | ~signalName.ToByte()));
            }
        }
        public void EnableToExternalMasterWriteToMemory(MEMORY_I2C_SLAVE slaveID)
        {
            try
            {
                switch (slaveID)
                {
                    case MEMORY_I2C_SLAVE.SLV_1:
                        SetMemoryMuxIO(MEMORY_I2C_MUX_CONTROL.EN_Ext_Master_1);
                        break;
                    case MEMORY_I2C_SLAVE.SLV_2:
                        SetMemoryMuxIO(MEMORY_I2C_MUX_CONTROL.EN_Ext_Master_2);
                        break;
                    case MEMORY_I2C_SLAVE.SLV_3:
                        SetMemoryMuxIO(MEMORY_I2C_MUX_CONTROL.EN_Ext_Master_3);
                        break;
                    case MEMORY_I2C_SLAVE.SLV_4:
                        SetMemoryMuxIO(MEMORY_I2C_MUX_CONTROL.EN_Ext_Master_4);
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {

                //throw new ; //TODO
            }
        }
        public void WriteToMemory(MEMORY_I2C_SLAVE slaveID, ushort memoryWriteAddress, byte[] dataToWrite)
        {
            if (dataToWrite is null)
            {
                throw new ArgumentNullException(nameof(dataToWrite));
            }

            if (!(memoryWriteAddress + dataToWrite.Length < MEMORY_CAPACITY))
            {
                throw new TeGpioMemoryOutOfRangeException($"{nameof(MEMORY_CAPACITY)} = {MEMORY_CAPACITY} bytes.");
            }
      
            EnableToInternalMasterWriteToMemory(slaveID);

            byte slaveAddress = slaveID.GetFieldEnumAttribute<I2cSlaveAddressAttribute>().Address;

            int actualDataLength = dataToWrite.Length;
            ushort dataIndex = 0;
            ushort addressOffset = memoryWriteAddress;

            while (actualDataLength > 0)
            {
                ushort len = (ushort)Math.Min(actualDataLength, MAX_BYTES_WRITE);

                len = UpdateActualDataLength(addressOffset, len);

                byte[] sendData = new byte[len + 2];

                byte[] adr = BitConverter.GetBytes(addressOffset);
                if (BitConverter.IsLittleEndian)
                    Array.Reverse(adr);

                adr.CopyTo(sendData, 0);
                for (int i = 2; i < sendData.Length; i++, dataIndex++)
                {
                    sendData[i] = dataToWrite[dataIndex];
                }

                actualDataLength -= len;
                addressOffset += len;

                WriteI2C(slaveAddress, sendData);
            }
        }

        public byte[] ReadFromMemory(MEMORY_I2C_SLAVE slaveID, ushort memoryReadAddress, ushort bytesToRead)
        {
            if (!(memoryReadAddress + bytesToRead < MEMORY_CAPACITY))
            {
                throw new TeGpioMemoryOutOfRangeException($"{nameof(MEMORY_CAPACITY)} = {MEMORY_CAPACITY} bytes.");
            }

            EnableToInternalMasterWriteToMemory(slaveID);

            byte slaveAddress = slaveID.GetFieldEnumAttribute<I2cSlaveAddressAttribute>().Address;
            int actualBytesToRead = bytesToRead;
            byte[] result = new byte[bytesToRead];
            ushort dataIndex = 0;
            ushort addressOffset = memoryReadAddress;

            while (actualBytesToRead > 0)
            {
                byte[] adr = BitConverter.GetBytes(addressOffset);
                if (BitConverter.IsLittleEndian)
                    Array.Reverse(adr);

                var writeCommand = BuildWriteI2cCommand(slaveAddress, adr);
                byte len = (byte)Math.Min(actualBytesToRead, MAX_BYTES_READ);

                var readCommand = BuildReadI2cCommand(slaveAddress, len);

                byte[] messageToSend = CombineByteArrays(writeCommand, readCommand);
                byte[] tempResult = new byte[len];

                communicationManager.CleanBuffers();
                communicationManager.Send(messageToSend, 0, messageToSend.Length);
                Task.Delay(100).Wait();
                communicationManager.Receive(tempResult, 0, tempResult.Length);

                for (int i = 0; i < tempResult.Length; i++, dataIndex++)
                {
                    result[dataIndex] = tempResult[i];
                }

                actualBytesToRead -= len;
                addressOffset += len;
            }

            return result;
        }
        public void SetSignalGeneratorOutput(SIGNAL_GEN_CONTROL signalName, bool enableSignal)
        {
            var att = AttributeExtractorExtensions.GetActualEnumerationAttribute<SIGNAL_GEN_CONTROL, I2cSlaveAddressAttribute>();
            byte[] actualValue = ReadI2C(att.Address, 1);

            if (enableSignal)
            {
                switch (signalName)
                {
                    case SIGNAL_GEN_CONTROL.EN_5KHz:
                    case SIGNAL_GEN_CONTROL.EN_10KHz:
                    case SIGNAL_GEN_CONTROL.EN_15KHz:
                        WriteI2C(att.Address, (byte)(actualValue[0] | signalName.ToByte()));
                        break;
                    case SIGNAL_GEN_CONTROL.EN1_1Hz:
                    case SIGNAL_GEN_CONTROL.EN2_1Hz:
                    case SIGNAL_GEN_CONTROL.EN1_60Hz:
                    case SIGNAL_GEN_CONTROL.EN2_60Hz:
                        WriteI2C(att.Address, (byte)(actualValue[0] & signalName.ToByte()));
                        break;
                    default:
                        break;
                }
            }
            else
            {
                switch (signalName)
                {
                    case SIGNAL_GEN_CONTROL.EN_5KHz:
                    case SIGNAL_GEN_CONTROL.EN_10KHz:
                    case SIGNAL_GEN_CONTROL.EN_15KHz:
                        WriteI2C(att.Address, (byte)(actualValue[0] & ~signalName.ToByte()));
                        break;
                    case SIGNAL_GEN_CONTROL.EN1_1Hz:
                    case SIGNAL_GEN_CONTROL.EN2_1Hz:
                    case SIGNAL_GEN_CONTROL.EN1_60Hz:
                    case SIGNAL_GEN_CONTROL.EN2_60Hz:
                        WriteI2C(att.Address, (byte)(actualValue[0] | ~signalName.ToByte()));
                        break;
                    default:
                        break;
                }
            }
        }
        /// <summary>
        /// Read from SC18IM700 internal registers
        /// </summary>
        /// <param name="addressesOfRegisters">
        /// Array of requested registers.
        /// If the array is empty, the method returns all register values.
        /// </param>
        /// <param name="name">description</param>
        /// <returns>Returns the contents of requested registers</returns>
        public byte[] ReadFromSC18IMInternalRegisters(params SC18IM_INTERNAL_REGISTERS[] addressesOfRegisters)
        {
            if (addressesOfRegisters.Length == 0)
            {
                addressesOfRegisters = (SC18IM_INTERNAL_REGISTERS[])Enum.GetValues(typeof(SC18IM_INTERNAL_REGISTERS));
            }

            byte[] messageToSend = new byte[addressesOfRegisters.Length + 2];
            byte[] result = new byte[addressesOfRegisters.Length];
            messageToSend[0] = CommandOpcode.READ_18IM_REGISTER;
            for (int i = 0; i < addressesOfRegisters.Length; i++)
            {
                messageToSend[i + 1] = addressesOfRegisters[i].ToByte();
            }
            messageToSend[messageToSend.Length - 1] = CommandOpcode.I2C_STOP;

            communicationManager.CleanBuffers();
            communicationManager.Send(messageToSend, 0, messageToSend.Length);
            Task.Delay(50).Wait();
            communicationManager.Receive(result, 0, result.Length);

            return result;
        }
        
        private void SetMemoryMuxIO(MEMORY_I2C_MUX_CONTROL signalName)
        {
            var att = AttributeExtractorExtensions.GetActualEnumerationAttribute<MEMORY_I2C_MUX_CONTROL, I2cSlaveAddressAttribute>();
            WriteI2C(att.Address, signalName.ToByte());
        }
        #endregion

        #region Helper Methods
        private void CardInitialization()
        {
            CheckInternalRegisterI2CTO();
            DisableOutputSignals();
        }
        private byte[] ReadI2C(byte slaveAddress, byte bytesToRead)
        {
            byte[] result = new byte[bytesToRead];
            var messageToSend = BuildReadI2cCommand(slaveAddress, bytesToRead);
            communicationManager.CleanBuffers();
            communicationManager.Send(messageToSend, 0, messageToSend.Length);
            Task.Delay(50).Wait();
            communicationManager.Receive(result, 0, bytesToRead);

            return result;
        }

        private void WriteI2C(byte slaveAddress, params byte[] data)
        {
            // check if data is null
            var messageToSend = BuildWriteI2cCommand(slaveAddress, data);
            communicationManager.Send(messageToSend, 0, messageToSend.Length);
            Task.Delay(50).Wait();
        }

        private byte[] BuildWriteI2cCommand(byte slaveAddress, byte[] dataToSend)
        {
            byte slaveAddressWithWriteCommand = (byte)(slaveAddress << 1);
            byte[] writeMessage = new byte[4 + dataToSend.Length];

            writeMessage[0] = CommandOpcode.I2C_START;
            writeMessage[1] = slaveAddressWithWriteCommand;
            writeMessage[2] = (byte)dataToSend.Length;
            for (int i = 0; i < dataToSend.Length; i++)
            {
                writeMessage[i + 3] = dataToSend[i];
            }

            writeMessage[writeMessage.Length - 1] = CommandOpcode.I2C_STOP;

            return writeMessage;
        }
        private byte[] BuildReadI2cCommand(byte slaveAddress, byte bytesToRead)
        {
            byte slaveAddressWithReadCommand = (byte)((byte)(slaveAddress << 1) | 1);
            byte[] readMessage = new byte[4];

            readMessage[0] = CommandOpcode.I2C_START;
            readMessage[1] = slaveAddressWithReadCommand;
            readMessage[2] = bytesToRead;
            readMessage[3] = CommandOpcode.I2C_STOP;

            return readMessage;
        }
        private void DisableOutputSignals()
        {
            var att = AttributeExtractorExtensions.GetActualEnumerationAttribute<SIGNAL_GEN_CONTROL, I2cSlaveAddressAttribute>();
            WriteI2C(att.Address, 0x78);

            SetMemoryMuxIO(MEMORY_I2C_MUX_CONTROL.None);
        }

        private void CheckInternalRegisterI2CTO()
        {
            byte[] registerReadValue = ReadFromSC18IMInternalRegisters(SC18IM_INTERNAL_REGISTERS.I2CTO);
            var expectedResult = SC18IM_INTERNAL_REGISTERS.I2CTO.GetFieldEnumAttribute<DefaultValueAttribute>().Value;
            if (Convert.ToByte(expectedResult) != registerReadValue[0])
            {
                string errMsg = $"Invalid default value of SC18IM700 internal register '{SC18IM_INTERNAL_REGISTERS.I2CTO}'.";
                throw new TeGpioInitException(errMsg);
            }
        }

        private void EnableToInternalMasterWriteToMemory(MEMORY_I2C_SLAVE slaveID)
        {
            try
            {
                switch (slaveID)
                {
                    case MEMORY_I2C_SLAVE.SLV_1:
                        SetMemoryMuxIO(MEMORY_I2C_MUX_CONTROL.EN_Int_Master_1);
                        break;
                    case MEMORY_I2C_SLAVE.SLV_2:
                        SetMemoryMuxIO(MEMORY_I2C_MUX_CONTROL.EN_Int_Master_2);
                        break;
                    case MEMORY_I2C_SLAVE.SLV_3:
                        SetMemoryMuxIO(MEMORY_I2C_MUX_CONTROL.EN_Int_Master_3);
                        break;
                    case MEMORY_I2C_SLAVE.SLV_4:
                        SetMemoryMuxIO(MEMORY_I2C_MUX_CONTROL.EN_Int_Master_4);
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {

                //throw new ; //TODO
            }
        }
        private byte[] CombineByteArrays(byte[] srcArray1, byte[] srcArray2)
        {
            int firstArrayNewLength = srcArray1.Length - 1;
            //Create a new array based on the total number of two array elements to be merged
            byte[] newArray = new byte[firstArrayNewLength + srcArray2.Length];

            //Copy the first array to the newly created array
            Array.Copy(srcArray1, 0, newArray, 0, firstArrayNewLength);

            //Copy the second array to the newly created array
            Array.Copy(srcArray2, 0, newArray, firstArrayNewLength, srcArray2.Length);

            return newArray;
        }
        private ushort UpdateActualDataLength(ushort memoryWriteAddress, ushort dataLenght)
        {
            ushort res = (ushort)(PAGE_BUFFER_SIZE - (memoryWriteAddress % PAGE_BUFFER_SIZE));

            return (res <= dataLenght) ? res : dataLenght;
        }
        #endregion
    }
}


//private byte GetMaskMuxIO(MEMORY_I2C_MUX_CONTROL signal)
//{
//    byte mask;
//    switch (signal)
//    {
//        case MEMORY_I2C_MUX_CONTROL.EN_Int_Master_1:
//        case MEMORY_I2C_MUX_CONTROL.EN_Ext_Master_1:
//            mask = (byte)~(MEMORY_I2C_MUX_CONTROL.EN_Int_Master_1 | MEMORY_I2C_MUX_CONTROL.EN_Ext_Master_1);
//            break;
//        case MEMORY_I2C_MUX_CONTROL.EN_Int_Master_2:
//        case MEMORY_I2C_MUX_CONTROL.EN_Ext_Master_2:
//            mask = (byte)~(MEMORY_I2C_MUX_CONTROL.EN_Int_Master_2 | MEMORY_I2C_MUX_CONTROL.EN_Ext_Master_2);
//            break;
//        case MEMORY_I2C_MUX_CONTROL.EN_Int_Master_3:
//        case MEMORY_I2C_MUX_CONTROL.EN_Ext_Master_3:
//            mask = (byte)~(MEMORY_I2C_MUX_CONTROL.EN_Int_Master_3 | MEMORY_I2C_MUX_CONTROL.EN_Ext_Master_3);
//            break;
//        case MEMORY_I2C_MUX_CONTROL.EN_Int_Master_4:
//        case MEMORY_I2C_MUX_CONTROL.EN_Ext_Master_4:
//            mask = (byte)~(MEMORY_I2C_MUX_CONTROL.EN_Int_Master_4 | MEMORY_I2C_MUX_CONTROL.EN_Ext_Master_4);
//            break;
//        default:
//            mask = 0;
//            break;
//    }

//    return mask;
//}


/// <summary>
/// At power-up or hardware reset (SW1),
/// The SC18IM700IPW will send two bytes to the host to indicate a start-up condition.
/// These two bytes are 0x4F and 0x4B; 'OK' in ASCII code.
/// </summary>
/// <returns>true if 'OK' was received; otherwise, false.</returns>
//public bool IndicateStartupCondition()
//{
//    if (communicationManager.IsOpen && communicationManager.BytesToRead >= 2)
//    {
//        byte[] result = new byte[communicationManager.BytesToRead];
//        communicationManager.ReceiveMessage(result, 0, communicationManager.BytesToRead);
//        string a = Encoding.ASCII.GetString(result);
//        if (a.Contains("OK"))
//        {
//            return true;
//        }
//    }

//    return false;
//}

//public void SetDiscrete<TDIO>(TDIO signalName, bool enableSignal)
//        where TDIO : Enum
//{
//    var att = AttributeExtractorExtensions.GetActualEnumerationAttribute<TDIO, I2cSlaveAddressAttribute>();
//    byte[] actualValue = ReadI2C(att.Address, 1);

//    if (enableSignal)
//    {
//        WriteI2C(att.Address, (byte)(actualValue[0] & signalName.ToByte()));
//    }
//    else
//    {
//        WriteI2C(att.Address, (byte)(actualValue[0] | ~signalName.ToByte()));
//    }
//}

//if (NeedToChangeDiscreteState(actualValue[0], signalName.ToByte(), enableSignal))
//{
//    byte dataToWrite = (byte)(actualValue[0] ^ signalName.ToByte());
//    WriteI2C(att.Address, dataToWrite);
//}

//private bool NeedToChangeDiscreteState(byte actualDeviceState, byte desiredSignal, bool enableSignal)
//{
//    if (enableSignal && (actualDeviceState & desiredSignal) == 0)
//    {
//        return false;
//    }

//    if (!enableSignal && (actualDeviceState & desiredSignal) != 0)
//    {
//        return false;
//    }

//    return true;
//}