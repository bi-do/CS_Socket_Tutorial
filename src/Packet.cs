using System.Text;

public class Packet
{
    public byte[] buffer { get; private set; }
    public int position { get; private set; }

    public Packet()
    {
        buffer = new byte[1024];
    }
    public void RecordSize()
    {
        short bodtSize = (short)(position - Defines.HEADERSIZE);
        byte[] header = BitConverter.GetBytes(bodtSize);
        header.CopyTo(buffer, 0);
    }

    public void Push(short value)
    {
        byte[] data = BitConverter.GetBytes(value);
        data.CopyTo(buffer, position);
        position += data.Length;
    }

    public void Push(string value)
    {
        byte[] data = Encoding.UTF8.GetBytes(value);
        data.CopyTo(buffer, position);
        position += data.Length;
    }
    public void Push(byte[] data)
    {
        data.CopyTo(buffer, position);
        position += data.Length;
    }

    public void Clear()
    {
        this.position = Defines.HEADERSIZE;

        Array.Clear(buffer, 0, buffer.Length);
    }
}