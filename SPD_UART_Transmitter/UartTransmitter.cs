using System;
using System.IO.Ports;

public class UartTransmitter
{
    public static void SendData(string portName, byte[] txBuffer)
    {
        if (txBuffer == null || txBuffer.Length != 517)
        {
            throw new ArgumentException("Invalid TX packet.");
        }

        using SerialPort serialPort = new SerialPort(
            portName,
            115200,
            Parity.None,
            8,
            StopBits.One
        );

        serialPort.Handshake = Handshake.None;
        serialPort.WriteTimeout = 2000;

        serialPort.Open();

        Console.WriteLine("COM port opened.");

        serialPort.Write(txBuffer, 0, txBuffer.Length);

        Console.WriteLine("517 bytes submitted to serial port.");
    }
}