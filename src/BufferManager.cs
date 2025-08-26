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
}