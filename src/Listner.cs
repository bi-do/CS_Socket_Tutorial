using System.Net;
using System.Net.Sockets;

internal class Listner
{
    private SocketAsyncEventArgs accept_args;
    private Socket Listen_socket;
    private AutoResetEvent flowcontrol_event;


    public delegate void NewClientHandler(Socket client_socket, object token);
    public NewClientHandler on_new_client;

    public Listner()
    {
        on_new_client = null;
    }

    public void Start(string host, int port, int backlog)
    {
        Listen_socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        IPAddress address = (host == "0.0.0.0") ? IPAddress.Any : IPAddress.Parse(host);
        IPEndPoint end_point = new IPEndPoint(address, port);

        try
        {
            Listen_socket.Bind(end_point);
            Listen_socket.Listen(backlog);

            accept_args = new SocketAsyncEventArgs();
            accept_args.Completed += new EventHandler<SocketAsyncEventArgs>(On_Accept_Completed);

            Thread listen_thread = new Thread(DoListen);
            listen_thread.Start();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    private void DoListen()
    {
        flowcontrol_event = new AutoResetEvent(false);

        while (true)
        {
            accept_args.AcceptSocket = null;

            bool pending = true;
            try
            {
                pending = Listen_socket.AcceptAsync(accept_args);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                continue;
            }
            if (!pending)
            {
                On_Accept_Completed(null, accept_args);
            }
            flowcontrol_event.WaitOne();
        }
    }

    private void On_Accept_Completed(object sender, SocketAsyncEventArgs e)
    {
        if (e.SocketError == SocketError.Success)
        {
            Socket client_socket = e.AcceptSocket;
            flowcontrol_event.Set();

            if (on_new_client != null)
            {
                on_new_client(client_socket, e.UserToken);
            }

            return;
        }
        else
        {
            Console.WriteLine("Failed to accept to Client");
        }

        flowcontrol_event.Set();
    }
}