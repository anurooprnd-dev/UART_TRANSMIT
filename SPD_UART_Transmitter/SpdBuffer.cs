using System;

public class SpdBuffer
{
    public static byte[] StoreData(byte[] encoderData)
    {
        if (encoderData == null)
        {
            throw new ArgumentNullException(nameof(encoderData));
        }

        if (encoderData.Length != 512)
        {
            throw new ArgumentException(
                "Encoder data must be exactly 512 bytes.");
        }

        byte[] spdBuffer = new byte[512];

        Array.Copy(encoderData, spdBuffer, 512);

        return spdBuffer;
    }
}