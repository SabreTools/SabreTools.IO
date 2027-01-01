using System;

namespace SabreTools.Numerics.Extensions
{
    public static class ByteArrayExtensions
    {
        #region Miscellaneous

        /// <summary>
        /// Indicates if an array contains all ASCII numeric digits
        /// </summary>
        public static bool IsNumericArray(this byte[] arr)
        {
            // Empty arrays cannot be numeric
            if (arr.Length == 0)
                return false;

            // '0' to '9'
            return Array.TrueForAll(arr, b => b >= 0x30 && b <= 0x39);
        }

        #endregion

        #region Mathematics

        /// <summary>
        /// Add an integer value to a number represented by a byte array
        /// </summary>
        /// <param name="self">Byte array to add to</param>
        /// <param name="add">Amount to add</param>
        /// <returns>Byte array representing the new value</returns>
        /// <remarks>Assumes array values are in big-endian format</remarks>
        public static byte[] Add(this byte[] self, uint add)
        {
            // If nothing is being added, just return
            if (add == 0)
                return self;

            // Get the big-endian representation of the value
            byte[] addBytes = BitConverter.GetBytes(add);
            Array.Reverse(addBytes);

            // Pad the array out to 16 bytes
            byte[] paddedBytes = new byte[16];
            Array.Copy(addBytes, 0, paddedBytes, 12, 4);

            // If the input is empty, just return the added value
            if (self.Length == 0)
                return paddedBytes;

            return self.Add(paddedBytes);
        }

        /// <summary>
        /// Add two numbers represented by byte arrays
        /// </summary>
        /// <param name="self">Byte array to add to</param>
        /// <param name="add">Amount to add</param>
        /// <returns>Byte array representing the new value</returns>
        /// <remarks>Assumes array values are in big-endian format</remarks>
        public static byte[] Add(this byte[] self, byte[] add)
        {
            // If either input is empty
            if (self.Length == 0 && add.Length == 0)
                return [];
            else if (self.Length > 0 && add.Length == 0)
                return self;
            else if (self.Length == 0 && add.Length > 0)
                return add;

            // Setup the output array
            int outLength = Math.Max(self.Length, add.Length);
            byte[] output = new byte[outLength];

            // Loop adding with carry
            uint carry = 0;
            for (int i = 0; i < outLength; i++)
            {
                int selfIndex = self.Length - i - 1;
                uint selfValue = selfIndex >= 0 ? self[selfIndex] : 0u;

                int addIndex = add.Length - i - 1;
                uint addValue = addIndex >= 0 ? add[addIndex] : 0u;

                uint next = selfValue + addValue + carry;
                carry = next >> 8;

                int outputIndex = output.Length - i - 1;
                output[outputIndex] = (byte)(next & 0xFF);
            }

            return output;
        }

        /// <summary>
        /// Perform a rotate left on a byte array
        /// </summary>
        /// <param name="self">Byte array value to rotate</param>
        /// <param name="numBits">Number of bits to rotate</param>
        /// <returns>Rotated byte array value</returns>
        /// <remarks>Assumes array values are in big-endian format</remarks>
        public static byte[] RotateLeft(this byte[] self, int numBits)
        {
            // If either input is empty
            if (self.Length == 0)
                return [];
            else if (numBits == 0)
                return self;

            byte[] output = new byte[self.Length];
            Array.Copy(self, output, output.Length);

            // Shift by bytes
            while (numBits >= 8)
            {
                byte temp = output[0];
                for (int i = 0; i < output.Length - 1; i++)
                {
                    output[i] = output[i + 1];
                }

                output[output.Length - 1] = temp;
                numBits -= 8;
            }

            // Shift by bits
            if (numBits > 0)
            {
                byte bitMask = (byte)(8 - numBits), carry, wrap = 0;
                for (int i = 0; i < output.Length; i++)
                {
                    carry = (byte)(((255 << bitMask) & output[i]) >> bitMask);

                    // Make sure the first byte carries to the end
                    if (i == 0)
                        wrap = carry;

                    // Otherwise, move to the last byte
                    else
                        output[i - 1] |= carry;

                    // Shift the current bits
                    output[i] <<= numBits;
                }

                // Make sure the wrap happens
                output[output.Length - 1] |= wrap;
            }

            return output;
        }

        /// <summary>
        /// XOR two numbers represented by byte arrays
        /// </summary>
        /// <param name="self">Byte array to XOR to</param>
        /// <param name="xor">Amount to XOR</param>
        /// <returns>Byte array representing the new value</returns>
        /// <remarks>Assumes array values are in big-endian format</remarks>
        public static byte[] Xor(this byte[] self, byte[] xor)
        {
            // If either input is empty
            if (self.Length == 0 && xor.Length == 0)
                return [];
            else if (self.Length > 0 && xor.Length == 0)
                return self;
            else if (self.Length == 0 && xor.Length > 0)
                return xor;

            // Setup the output array
            int outLength = Math.Max(self.Length, xor.Length);
            byte[] output = new byte[outLength];

            // Loop XOR
            for (int i = 0; i < outLength; i++)
            {
                int selfIndex = self.Length - i - 1;
                uint selfValue = selfIndex >= 0 ? self[selfIndex] : 0u;

                int xorIndex = xor.Length - i - 1;
                uint xorValue = xorIndex >= 0 ? xor[xorIndex] : 0u;

                uint next = selfValue ^ xorValue;

                int outputIndex = output.Length - i - 1;
                output[outputIndex] = (byte)(next & 0xFF);
            }

            return output;
        }

        #endregion

        #region Numeric From Byte Array

        /// <summary>
        /// Convert a byte array to an Int24
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int24 ToInt24BigEndian(this byte[] value)
            => value.ToInt24BigEndian(0);

        /// <summary>
        /// Convert a byte array at an offset to an Int24
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int24 ToInt24BigEndian(this byte[] value, int offset)
        {
            return (Int24)value[offset + 2]
                | ((Int24)value[offset + 1] << 8)
                | ((Int24)value[offset + 0] << 16);
        }

        /// <summary>
        /// Convert a byte array to an Int24
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int24 ToInt24LittleEndian(this byte[] value)
            => value.ToInt24LittleEndian(0);

        /// <summary>
        /// Convert a byte array at an offset to an Int24
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int24 ToInt24LittleEndian(this byte[] value, int offset)
        {
            return (Int24)value[offset + 0]
                | ((Int24)value[offset + 1] << 8)
                | ((Int24)value[offset + 2] << 16);
        }

        /// <summary>
        /// Convert a byte array to a UInt24
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt24 ToUInt24BigEndian(this byte[] value)
            => value.ToUInt24BigEndian(0);

        /// <summary>
        /// Convert a byte array at an offset to a UInt24
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt24 ToUInt24BigEndian(this byte[] value, int offset)
        {
            return (UInt24)value[offset + 2]
                | ((UInt24)value[offset + 1] << 8)
                | ((UInt24)value[offset + 0] << 16);
        }

        /// <summary>
        /// Convert a byte array to a UInt24
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt24 ToUInt24LittleEndian(this byte[] value)
            => value.ToUInt24LittleEndian(0);

        /// <summary>
        /// Convert a byte array at an offset to a UInt24
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt24 ToUInt24LittleEndian(this byte[] value, int offset)
        {
            return (UInt24)value[offset + 0]
                | ((UInt24)value[offset + 1] << 8)
                | ((UInt24)value[offset + 2] << 16);
        }

        /// <summary>
        /// Convert a byte array to an Int48
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int48 ToInt48BigEndian(this byte[] value)
            => value.ToInt48BigEndian(0);

        /// <summary>
        /// Convert a byte array at an offset to an Int48
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static Int48 ToInt48BigEndian(this byte[] value, int offset)
        {
            return (Int48)value[offset + 5]
                | ((Int48)value[offset + 4] << 8)
                | ((Int48)value[offset + 3] << 16)
                | ((Int48)value[offset + 2] << 24)
                | ((Int48)value[offset + 1] << 32)
                | ((Int48)value[offset + 0] << 40);
        }

        /// <summary>
        /// Convert a byte array to an Int48
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int48 ToInt48LittleEndian(this byte[] value)
            => value.ToInt48LittleEndian(0);

        /// <summary>
        /// Convert a byte array at an offset to an Int48
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static Int48 ToInt48LittleEndian(this byte[] value, int offset)
        {
            return (Int48)value[offset + 0]
                | ((Int48)value[offset + 1] << 8)
                | ((Int48)value[offset + 2] << 16)
                | ((Int48)value[offset + 3] << 24)
                | ((Int48)value[offset + 4] << 32)
                | ((Int48)value[offset + 5] << 40);
        }

        /// <summary>
        /// Convert a byte array to a UInt48
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt48 ToUInt48BigEndian(this byte[] value)
            => value.ToUInt48BigEndian(0);

        /// <summary>
        /// Convert a byte array at an offset to a UInt48
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static UInt48 ToUInt48BigEndian(this byte[] value, int offset)
        {
            return (UInt48)value[offset + 5]
                | ((UInt48)value[offset + 4] << 8)
                | ((UInt48)value[offset + 3] << 16)
                | ((UInt48)value[offset + 2] << 24)
                | ((UInt48)value[offset + 1] << 32)
                | ((UInt48)value[offset + 0] << 40);
        }

        /// <summary>
        /// Convert a byte array to a UInt48
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt48 ToUInt48LittleEndian(this byte[] value)
            => value.ToUInt48LittleEndian(0);

        /// <summary>
        /// Convert a byte array at an offset to a UInt48
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static UInt48 ToUInt48LittleEndian(this byte[] value, int offset)
        {
            return (UInt48)value[offset + 0]
                | ((UInt48)value[offset + 1] << 8)
                | ((UInt48)value[offset + 2] << 16)
                | ((UInt48)value[offset + 3] << 24)
                | ((UInt48)value[offset + 4] << 32)
                | ((UInt48)value[offset + 5] << 40);
        }

        #endregion

        #region Numeric To Byte Array

        /// <summary>
        /// Convert an Int24 to a byte array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static byte[] GetBytesBigEndian(this Int24 value)
        {
            byte[] output =
            [
                (byte)((value >> 16) & 0xFF),
                (byte)((value >> 8) & 0xFF),
                (byte)(value & 0xFF),
            ];

            return output;
        }

        /// <summary>
        /// Convert an Int24 to a byte array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static byte[] GetBytesLittleEndian(this Int24 value)
        {
            byte[] output =
            [
                (byte)(value & 0xFF),
                (byte)((value >> 8) & 0xFF),
                (byte)((value >> 16) & 0xFF),
            ];

            return output;
        }

        /// <summary>
        /// Convert a UInt24 to a byte array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static byte[] GetBytesBigEndian(this UInt24 value)
        {
            byte[] output =
            [
                (byte)((value >> 16) & 0xFF),
                (byte)((value >> 8) & 0xFF),
                (byte)(value & 0xFF),
            ];

            return output;
        }

        /// <summary>
        /// Convert a UInt24 to a byte array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static byte[] GetBytesLittleEndian(this UInt24 value)
        {
            byte[] output =
            [
                (byte)(value & 0xFF),
                (byte)((value >> 8) & 0xFF),
                (byte)((value >> 16) & 0xFF),
            ];

            return output;
        }

        /// <summary>
        /// Convert an Int48 to a byte array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static byte[] GetBytesBigEndian(this Int48 value)
        {
            byte[] output =
            [
                (byte)((value >> 40) & 0xFF),
                (byte)((value >> 32) & 0xFF),
                (byte)((value >> 24) & 0xFF),
                (byte)((value >> 16) & 0xFF),
                (byte)((value >> 8) & 0xFF),
                (byte)(value & 0xFF),
            ];

            return output;
        }

        /// <summary>
        /// Convert an Int48 to a byte array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static byte[] GetBytesLittleEndian(this Int48 value)
        {
            byte[] output =
            [
                (byte)(value & 0xFF),
                (byte)((value >> 8) & 0xFF),
                (byte)((value >> 16) & 0xFF),
                (byte)((value >> 24) & 0xFF),
                (byte)((value >> 32) & 0xFF),
                (byte)((value >> 40) & 0xFF),
            ];

            return output;
        }

        /// <summary>
        /// Converta UInt48 to a byte array
        /// </summary>
        /// <remarks>Reads in big-endian format</remarks>
        public static byte[] GetBytesBigEndian(this UInt48 value)
        {
            byte[] output =
            [
                (byte)((value >> 40) & 0xFF),
                (byte)((value >> 32) & 0xFF),
                (byte)((value >> 24) & 0xFF),
                (byte)((value >> 16) & 0xFF),
                (byte)((value >> 8) & 0xFF),
                (byte)(value & 0xFF),
            ];

            return output;
        }

        /// <summary>
        /// Convert a UInt48 to a byte array
        /// </summary>
        /// <remarks>Reads in little-endian format</remarks>
        public static byte[] GetBytesLittleEndian(this UInt48 value)
        {
            byte[] output =
            [
                (byte)(value & 0xFF),
                (byte)((value >> 8) & 0xFF),
                (byte)((value >> 16) & 0xFF),
                (byte)((value >> 24) & 0xFF),
                (byte)((value >> 32) & 0xFF),
                (byte)((value >> 40) & 0xFF),
            ];

            return output;
        }

        #endregion
    }
}
