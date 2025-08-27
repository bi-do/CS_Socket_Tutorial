using System.Net.Sockets;

internal class BufferManager
{
    private int num_bytes;
    private byte[] buffer;
    private Stack<int> free_idx_pool;
    private int cur_index;
    private int buffer_size;

    public BufferManager(int total_byte, int buffer_size)
    {
        this.num_bytes = total_byte;
        this.cur_index = 0;
        this.buffer_size = buffer_size;
        this.free_idx_pool = new Stack<int>();
    }

    public void InitBuffer()
    {
        buffer = new byte[num_bytes];
    }

    public bool SetBuffer(SocketAsyncEventArgs args)
    {
        if (free_idx_pool.Count > 0)
        {
            args.SetBuffer(buffer, free_idx_pool.Pop(), buffer_size);
        }
        else
        {
            if (num_bytes - buffer_size < cur_index)
            {
                return false;
            }

            args.SetBuffer(buffer, cur_index, buffer_size);
            cur_index += buffer_size;
        }
        return true;
    }

    public void FreeBuffer(SocketAsyncEventArgs args)
    {
        free_idx_pool.Push(args.Offset);
        args.SetBuffer(null, 0, 0);
    }
}