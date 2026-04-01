using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TE_GPIO;
using TE_GPIO.Communication;
using TE_GPIO.Memory;

namespace Test_GPIO_Card
{
    class Program
    {

        static void Main(string[] args)
        {
            try
            {
                var a = new RS232ConnectionParameters
                {
                    PortName = "COM6"
                };

                TE_GPIO_Driver TE_GPIO = new TE_GPIO_Driver(a);
                TE_GPIO.Init();
                TE_GPIO.SetSignalGeneratorOutput(SIGNAL_GEN_CONTROL.EN_5KHz, true);
                ushort n = 20;
                byte[] arr = new byte[n];
                byte[] arr1 = new byte[n];
                for (int i = 0; i < arr.Length; i++)
                {
                    arr[i] = (byte)(i + 1);
                    arr1[i] = 34;
                }
                TE_GPIO.SetDiscrete(DIO_28_OPEN.DIO_28_O_OC_Ctrl_4, true);
                //TE_GPIO.EnableToExternalMasterWriteToMemory(MEMORY_I2C_SLAVE.SLV_2);
                TE_GPIO.WriteToMemory(MEMORY_I2C_SLAVE.SLV_1, 100, arr);
                //TE_GPIO.WriteToMemory(MEMORY_I2C_SLAVE.SLV_4, 32, arr1);
                //TE_GPIO.WriteToMemory(MEMORY_I2C_SLAVE.SLV_1, 20, arr);
                //TE_GPIO.WriteToMemory(MEMORY_I2C_SLAVE.SLV_1, 30, arr);
                //var ab = TE_GPIO.ReadFromSC18IMInternalRegisters(SC18IM_INTERNAL_REGISTERS.BRG0, SC18IM_INTERNAL_REGISTERS.BRG1, SC18IM_INTERNAL_REGISTERS.I2CAdr,
                //    SC18IM_INTERNAL_REGISTERS.I2CClkH, SC18IM_INTERNAL_REGISTERS.I2CClkL, SC18IM_INTERNAL_REGISTERS.I2CStat, SC18IM_INTERNAL_REGISTERS.I2CTO,
                //    SC18IM_INTERNAL_REGISTERS.IOState, SC18IM_INTERNAL_REGISTERS.PortConf1, SC18IM_INTERNAL_REGISTERS.PortConf2, SC18IM_INTERNAL_REGISTERS.Reserved);

                //var abc = TE_GPIO.ReadFromSC18IMInternalRegisters(SC18IM_INTERNAL_REGISTERS.I2CTO, SC18IM_INTERNAL_REGISTERS.BRG1);

                //var res = TE_GPIO.ReadI2C(0x20, 1);
                byte data = 0x0C;

                //TE_GPIO.SetOpenGroundDiscretes(data);

                //var a = TE_GPIO.ReadFromMemory(MEMORY_I2C_SLAVE.SLV_1, 0, (ushort)arr.Length);
                //var a = TE_GPIO.ReadFromMemory(MEMORY_I2C_SLAVE.SLV_1, 100, n);
                //for (int i = 0; i < a.Length; i++)
                //{
                //    Console.WriteLine($"{i} = {a[i]}");
                //    if (arr[i] != a[i])
                //    {
                //        Console.WriteLine("--------------ERROR--------------");
                //    }
                //}

            }
            catch (TeGpioMemoryOutOfRangeException ex)
            {

                Console.WriteLine(ex.Message);
            }
            catch (TeGpioInitException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }
}


// var q = EnumExtensions.GetActualEnumerationAttribute<SignalGenControl, I2cSlaveAddressAttribute>();
//var wer = EnumExtensions.GetFieldEnumAttribute<DescriptionAttribute>(SignalGenControl.None);

//DescriptionAttribute qqq = (DescriptionAttribute)Attribute.GetCustomAttribute(SignalGenControl.None.GetType(), typeof(DescriptionAttribute));

////var q = GetI2cSlaveAddressAttribute(typeof(SignalGenControl));

//byte r = (byte)(OpenGroundControl.DIO_O_G_OC_Ctrl_1 | OpenGroundControl.DIO_O_G_OC_Ctrl_2);


//private I2cSlaveAddressAttribute GetI2cSlaveAddressAttribute(Type t)
//{

//    I2cSlaveAddressAttribute att = (I2cSlaveAddressAttribute)Attribute.GetCustomAttribute(t, typeof(I2cSlaveAddressAttribute));

//    return att;
//}
