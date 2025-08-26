
using System.Net.Sockets;

public class NetworkService
{
    private Listner client_listner;
    private SocketAsyncEventArgsPool receive_event_args_pool;
    private SocketAsyncEventArgsPool send_event_args_pool;
    private BufferManager buffer_manager;

    private int max_connections;
    private int buffer_size;
    private int pre_alloc_count;

    public NetworkService()
    {
        this.max_connections = 10000; // 동시 접속 가능한 최대 클라이언트 수
        this.buffer_size = 1024;      // 각 소켓 버퍼의 크기
        this.pre_alloc_count = 2;     //
    }

    public void Init()
    {
        this.buffer_manager = new BufferManager(this.max_connections * buffer_size * pre_alloc_count, this.buffer_size);

    }

    public void Listen(string host, int port, int backlog)
    {
        this.client_listner = new Listner();
    }
}