using System;

public class PacketBuilder
{
    public static byte[] BuildPacket(byte[] spdBuffer)
    {
        if (spdBuffer == null || spdBuffer.Length != 512)
        {
            throw new ArgumentException("Invalid SPD buffer.");
        }

        byte[] txBuffer = new byte[517];

        // Header
        txBuffer[0] = 0xAA;
        txBuffer[1] = 0x55;

        // Write command
        txBuffer[2] = 0x01;

        // Copy 512 bytes
        Array.Copy(spdBuffer, 0, txBuffer, 3, 512);

        // Provisional CRC over header, command and payload
        ushort crc = Crc16.Calculate(txBuffer, 0, 515);

        // Provisional order: high byte first
        txBuffer[515] = (byte)(crc >> 8);
        txBuffer[516] = (byte)(crc & 0xFF);

        return txBuffer;
    }
}