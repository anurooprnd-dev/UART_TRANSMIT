public class Crc16
{
    public static ushort Calculate(
        byte[] data, int offset, int length)
    {
        ushort crc = 0x0000;

        for (int i = offset; i < offset + length; i++)
        {
            crc ^= (ushort)(data[i] << 8);

            for (int bit = 0; bit < 8; bit++)
            {
                if ((crc & 0x8000) != 0)
                {
                    crc = (ushort)((crc << 1) ^ 0x1021);
                }
                else
                {
                    crc = (ushort)(crc << 1);
                }
            }
        }

        return crc;
    }
}