
using System.Diagnostics;
using System.Net.Sockets;

public class NetworkService
{
    private Listner client_listner;
    private SocketAsyncEventArgsPool receive_event_args_pool;
    private SocketAsyncEventArgsPool send_event_args_pool;

    private BufferManager buffer_manager;

    public delegate void SessionHandler(UserToken token);
    public SessionHandler session_created_callback;

    private List<UserToken> connected_client;

    private int max_connections;
    private int buffer_size;
    private int pre_alloc_count;

    public NetworkService()
    {
        this.connected_client  = new List<UserToken>();

        this.max_connections = 10000; // 동시 접속 가능한 최대 클라이언트 수
        this.buffer_size = 1024;      // 각 소켓 버퍼의 크기
        this.pre_alloc_count = 2;     // 클라이언트 당 할당된 버퍼 수 ( 송신 : 1 개 , 수신 1개 )
    }

    public void Init()
    {
        this.buffer_manager = new BufferManager(this.max_connections * buffer_size * pre_alloc_count, this.buffer_size);

        buffer_manager.InitBuffer();

        receive_event_args_pool = new SocketAsyncEventArgsPool(max_connections);
        send_event_args_pool = new SocketAsyncEventArgsPool(max_connections);

        SocketAsyncEventArgs arg; // 비동기 I/O 작업을 효율적으로 하기 위한 클래스

        for (int i = 0; i < max_connections; i++)
        {
            UserToken token = new UserToken();

            arg = new SocketAsyncEventArgs();
            arg.Completed += new EventHandler<SocketAsyncEventArgs>(Receive_Completed);
            arg.UserToken = token;
            buffer_manager.SetBuffer(arg);
            receive_event_args_pool.Push(arg);

            arg = new SocketAsyncEventArgs();
            arg.Completed += new EventHandler<SocketAsyncEventArgs>(Send_Completed);
            arg.UserToken = token;
            buffer_manager.SetBuffer(arg);
            send_event_args_pool.Push(arg);


        }
    }

    public void Listen(string host, int port, int backlog)
    {
        this.client_listner = new Listner();
        client_listner.on_new_client += OnNewClient;
        client_listner.Start(host, port, backlog);
    }

    private void OnNewClient(Socket client_socket, object token) // 새로운 클라이언트 입장 시 기본 세팅
    {
        SocketAsyncEventArgs receive_args = receive_event_args_pool.Pop();
        SocketAsyncEventArgs sned_args = send_event_args_pool.Pop();

        UserToken user_token = receive_args.UserToken as UserToken;
        user_token.socket = client_socket;
        user_token.receive_event_args = receive_args;
        user_token.send_event_args = sned_args;

        connected_client.Add(user_token);

        if (session_created_callback != null)
        {
            session_created_callback(user_token);
        }

        Begin_Receive(client_socket, receive_args);
    }

    private void Begin_Receive(Socket socket, SocketAsyncEventArgs receive_args)
    {
        bool pending = socket.ReceiveAsync(receive_args);
        if (!pending)
        {
            Process_Receive(receive_args);
        }
    }

    private void Process_Receive(SocketAsyncEventArgs receive_args)
    {
        UserToken token = receive_args.UserToken as UserToken;
        if (receive_args.BytesTransferred > 0 && receive_args.SocketError == SocketError.Success)
        {
            token.OnReceive(receive_args.Buffer, receive_args.Offset, receive_args.BytesTransferred);
            bool pending = token.socket.ReceiveAsync(receive_args);
            if (!pending)
            {
                Process_Receive(receive_args);
            }
        }
        else
        {
            Close_ClientSocket(token);
        }
    }

    public void Receive_Completed(object sender, SocketAsyncEventArgs e)
    {
        if (e.LastOperation == SocketAsyncOperation.Receive)
        {
            Process_Receive(e);
            return;
        }

        throw new ArgumentException("Arguament Exception");
    }

    public void Send_Completed(object sender, SocketAsyncEventArgs e)
    {
        UserToken token = e.UserToken as UserToken;
        token.Process_Send(e);
    }

    public void Broadcast(string msg)
    {
        Packet packet = new Packet();
        packet.Clear();

        packet.Push(msg);
        packet.RecordSize();

        foreach (UserToken element in connected_client)
        {
            element.Send(packet);
        }
    }

    private void Close_ClientSocket(UserToken? token)
    {
        if (token.socket == null) // 소켓이 !null
        {
            return;
        }

        Console.WriteLine($"Client Disconnected : {token.socket.RemoteEndPoint}");
        token.Close();

        if (token.receive_event_args != null)
        {
            receive_event_args_pool.Push(token.receive_event_args);
        }

        if (token.send_event_args != null)
        {
            send_event_args_pool.Push(token.send_event_args);
        }
    }
}