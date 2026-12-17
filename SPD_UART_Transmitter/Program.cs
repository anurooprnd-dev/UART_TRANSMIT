using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine("DDR4 SPD UART TRANSMITTER");

            // Dummy encoder output for software testing
            byte[] encoderData = new byte[512];

            for (int i = 0; i < 512; i++)
            {
                encoderData[i] = (byte)(i % 256);
            }

            Console.WriteLine(
                $"Encoder data: {encoderData.Length} bytes");

            // Store encoder data
            byte[] spdBuffer =
                SpdBuffer.StoreData(encoderData);

            Console.WriteLine(
                $"SPD buffer: {spdBuffer.Length} bytes");

            // Build UART packet
            byte[] txBuffer =
                PacketBuilder.BuildPacket(spdBuffer);

            Console.WriteLine(
                $"TX buffer: {txBuffer.Length} bytes");

            Console.WriteLine(
                $"Header: {txBuffer[0]:X2} {txBuffer[1]:X2}");

            Console.WriteLine(
                $"Command: {txBuffer[2]:X2}");

            Console.WriteLine(
                $"CRC: {txBuffer[515]:X2} {txBuffer[516]:X2}");

            // Check payload integrity
            bool valid = spdBuffer.AsSpan()
                .SequenceEqual(txBuffer.AsSpan(3, 512));

            Console.WriteLine(
                $"Payload verification: {(valid ? "PASS" : "FAIL")}");

            if (!valid)
            {
                return;
            }

            // Save packet for offline testing
            File.WriteAllBytes("tx_packet.bin", txBuffer);

            Console.WriteLine("517-byte packet saved.");

            // Enable only after integration approval
            // UartTransmitter.SendData("COM5", txBuffer);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
