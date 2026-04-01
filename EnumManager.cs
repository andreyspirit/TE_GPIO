using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TE_GPIO
{
    public static class AttributeExtractorExtensions
    {
        public static byte GetI2cSlaveAddress(this MethodBase method)
        {
            var attr = (I2cSlaveAddressAttribute[])method.GetCustomAttributes(typeof(I2cSlaveAddressAttribute), false);
            return attr.Length > 0 ? attr[0].Address : throw new ArgumentException($"The attribute {typeof(I2cSlaveAddressAttribute).FullName} aren't applied to the method {method.Name}.");
        }

        public static byte GetI2cSlaveAddress<TEnum>() where TEnum : Enum
        {
            return GetActualEnumerationAttribute<TEnum, I2cSlaveAddressAttribute>().Address;
        }

        public static TAttribute GetActualEnumerationAttribute<TEnum, TAttribute>()
            where TEnum : Enum
            where TAttribute : Attribute
        {
            Type t = typeof(TEnum);
            if (Attribute.IsDefined(t, typeof(TAttribute)))
            {
                TAttribute att = (TAttribute)Attribute.GetCustomAttribute(t, typeof(TAttribute));
                return att;
            }

            throw new ArgumentException($"{typeof(TAttribute).FullName} aren't applied to a member {typeof(TEnum).FullName}.");
        }

        public static TAttribute GetFieldEnumAttribute<TAttribute>(this Enum value) where TAttribute : Attribute
        {
            var type = value.GetType();
            var name = Enum.GetName(type, value);
            var field = type.GetField(name);
            var att = field.GetCustomAttributes(false).OfType<TAttribute>().SingleOrDefault();
            if (att == null)
            {
                throw new ArgumentException($"{typeof(TAttribute).FullName} aren't applied to a member {type}.");
            }

            return att;
        }

        public static byte ToByte(this Enum enumValue)
        {
            return Convert.ToByte(enumValue);
        }

        public static T Next<T>(this T src) where T : Enum
        {
            if (!typeof(T).IsEnum) throw new ArgumentException(String.Format("Argument {0} is not an Enum", typeof(T).FullName));

            T[] Arr = (T[])Enum.GetValues(src.GetType());
            int j = Array.IndexOf<T>(Arr, src) + 1;
            return (Arr.Length == j) ? Arr[0] : Arr[j];
        }
    }


    [AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field)]
    internal class I2cSlaveAddressAttribute : Attribute
    {
        public byte Address { get; }

        public I2cSlaveAddressAttribute(byte slaveAddress)
        {
            Address = slaveAddress;
        }
    }

    internal static class CommandOpcode
    {
        public const byte I2C_START = 0x53;
        public const byte I2C_STOP = 0x50;
        public const byte READ_18IM_REGISTER = 0x52;
        public const byte WRITE_18IM_REGISTER = 0x57;
        public const byte READ_GPIO_PORT = 0x49;
        public const byte WRITE_GPIO_PORT = 0x4F;
        public const byte POWER_DOWN = 0x5A;
    }

    [I2cSlaveAddress(0x20)]
    public enum DIO_OPEN_GROUND : byte
    {
        DIO_O_G_OC_Ctrl_1 = 0b_1111_1110,
        DIO_O_G_OC_Ctrl_2 = 0b_1111_1101,
        DIO_O_G_OC_Ctrl_3 = 0b_1111_1011,
        DIO_O_G_OC_Ctrl_4 = 0b_1111_0111,
        DIO_O_G_OC_Ctrl_ALL = 0b_0000_0000
    }

    [I2cSlaveAddress(0x21)]
    public enum DIO_BI_DIRECTIONAL : byte
    {
        BDIO_O_G_OC_Ctrl_1 = 0b_1111_1110,
        BDIO_O_G_OC_Ctrl_2 = 0b_1111_1101,
        BDIO_O_G_OC_Ctrl_3 = 0b_1111_1011,
        BDIO_O_G_OC_Ctrl_4 = 0b_1111_0111,
        BDIO_O_G_OC_Ctrl_ALL = 0b_0000_0000
    }

    [I2cSlaveAddress(0x22)]
    public enum DIO_28_OPEN : byte
    {
        DIO_28_O_OC_Ctrl_1 = 0b_1111_1110,
        DIO_28_O_OC_Ctrl_2 = 0b_1111_1101,
        DIO_28_O_OC_Ctrl_3 = 0b_1111_1011,
        DIO_28_O_OC_Ctrl_4 = 0b_1111_0111,
        DIO_28_O_OC_Ctrl_ALL = 0b_0000_0000
    }

    [I2cSlaveAddress(0x23)]
    public enum SIGNAL_GEN_CONTROL : byte
    {
        EN_5KHz = 0b_0000_0001,
        EN_10KHz = 0b_0000_0010,
        EN_15KHz = 0b_0000_0100,
        EN1_1Hz = 0b_0111_0111,
        EN2_1Hz = 0b_0110_1111,
        EN1_60Hz = 0b_0101_1111,
        EN2_60Hz = 0b_0011_1111,
    }

    [I2cSlaveAddress(0x26)]
    internal enum MEMORY_I2C_MUX_CONTROL : byte
    {
        None = 0,
        EN_Ext_Master_1 = 1,
        EN_Int_Master_1 = 2,
        EN_Ext_Master_2 = 4,
        EN_Int_Master_2 = 8,
        EN_Ext_Master_3 = 16,
        EN_Int_Master_3 = 32,
        EN_Ext_Master_4 = 64,
        EN_Int_Master_4 = 128,
        //EN_Int_ALL = 0xAA,
        //EN_Ext_ALL = 0x55
    }

    public enum MEMORY_I2C_SLAVE : byte
    {
        [I2cSlaveAddress(0x53)]
        SLV_1,
        [I2cSlaveAddress(0x54)]
        SLV_2,
        [I2cSlaveAddress(0x55)]
        SLV_3,
        [I2cSlaveAddress(0x56)]
        SLV_4
    }

    internal enum ASDD 
    { 
        A,
        B
    }

    public enum SC18IM_INTERNAL_REGISTERS : byte
    {
        [DefaultValue(0xF0)]
        BRG0,
        [DefaultValue(0x02)]
        BRG1,
        [DefaultValue(0x55)]
        PortConf1,
        [DefaultValue(0x55)]
        PortConf2,
        IOState,
        [DefaultValue(0x00)]
        Reserved,
        [DefaultValue(0x26)]
        I2CAdr,
        [DefaultValue(0x13)]
        I2CClkL,
        [DefaultValue(0x13)]
        I2CClkH,
        [DefaultValue(0x66)]
        I2CTO,
        [DefaultValue(0xF0)]
        I2CStat
    }
}
