
internal class MessageResolver
{
    public delegate void CompletedMessageCallback(byte[] buffer);

    private int message_size;

    private byte[] message_buffer = new byte[1024];

    private int cur_position;
    private int position_to_read;
    private int remain_bytes;

    public MessageResolver()
    {
        this.message_size = 0;
        this.cur_position = 0;
        this.position_to_read = 0;
        this.remain_bytes = 0;
    }

    private bool ReadUntil(byte[] buffer, ref int scr_position, int offset, int transferred)
    {
        if (cur_position >= offset * transferred)
            return false;

        int copy_size = position_to_read - cur_position;

        if (remain_bytes < copy_size)
        {
            copy_size = remain_bytes;
        }

        Array.Copy(buffer, scr_position, message_buffer, cur_position, copy_size);

        scr_position += copy_size;
        cur_position += copy_size;
        remain_bytes -= copy_size;

        return cur_position >= position_to_read;
    }

    public void OnReceive(byte[] buffer, int offset, int transferred, CompletedMessageCallback callback)
    {
        remain_bytes = transferred;
        int scr_position = offset;

        while (remain_bytes > 0)
        {
            bool completed = false;
            if (cur_position < Defines.HEADERSIZE)
            {
                position_to_read = Defines.HEADERSIZE;
                completed = ReadUntil(buffer, ref scr_position, offset, transferred);

                if (!completed)
                    return;

                message_size = Get_BodySize();
                position_to_read = message_size + Defines.HEADERSIZE;
            }

            completed = ReadUntil(buffer, ref scr_position, offset, transferred);
            if (completed)
            {
                byte[] completed_message = new byte[message_size];
                Array.Copy(message_buffer, Defines.HEADERSIZE, completed_message, 0, message_size);

                callback(completed_message);
                Clear_buffet();
            }
        }

    }

    private void Clear_buffet()
    {
        Array.Clear(message_buffer, 0, message_buffer.Length);
        cur_position = 0;
        message_size = 0;
    }

    private int Get_BodySize()
    {
        return BitConverter.ToInt16(message_buffer, 0);
    }
}