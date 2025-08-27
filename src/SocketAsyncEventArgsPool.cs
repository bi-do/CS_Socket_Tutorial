using System.Net.Sockets;

internal class SocketAsyncEventArgsPool
{
    private Stack<SocketAsyncEventArgs> pool;

    public SocketAsyncEventArgsPool(int param_capacity)
    {
        pool = new Stack<SocketAsyncEventArgs>(param_capacity);
    }

    public void Push(SocketAsyncEventArgs item)
    {
        if (item == null)
        {
            throw new ArgumentException("Item can't be null");
        }

        lock (pool)
        {
            pool.Push(item);
        }
    }

    public SocketAsyncEventArgs Pop()
    {
        lock (pool)
        {
            return pool.Pop();
        }
    }

    public int Count => pool.Count;
}