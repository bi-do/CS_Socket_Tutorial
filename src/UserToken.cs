using System.Diagnostics;
using System.Net.Sockets;
using System.Text;

public class UserToken
{
    public Socket socket;

    public SocketAsyncEventArgs receive_event_args;
    public SocketAsyncEventArgs send_event_args;

    private MessageResolver message_resolver;
    private Queue<Packet> sending_queue;
    private object sending_queue_obj;

    public UserToken()
    {
        socket = null;
        message_resolver = new MessageResolver();
        sending_queue = new Queue<Packet>();
        sending_queue_obj = new object();
    }

    public void OnReceive(byte[] buffer, int offset, int bytes_transferred)
    {
        message_resolver.OnReceive(buffer, offset, bytes_transferred, OnMessage);
    }

    private void OnMessage(byte[] buffer)
    {
        string recevec_text = Encoding.UTF8.GetString(buffer);
        Console.WriteLine($"[From Client] {recevec_text}");

        Packet packet_to_send = new Packet();

        packet_to_send.Push(buffer);
        Send(packet_to_send);
    }

    public void Send(Packet msg)
    {
        lock (sending_queue_obj)
        {
            if (sending_queue.Count <= 0)
            {
                sending_queue.Enqueue(msg);
                Start_Send();
                return;
            }

            sending_queue.Enqueue(msg);
        }
    }

    private void Start_Send()
    {
        lock (sending_queue_obj)
        {
            Packet msg = sending_queue.Peek();
            msg.RecordSize();

            send_event_args.SetBuffer(send_event_args.Offset, msg.position);
            Array.Copy(msg.buffer, 0, send_event_args.Buffer, send_event_args.Offset, msg.position);

            bool pending = socket.SendAsync(send_event_args);
            if (!pending)
            {
                Process_Send(send_event_args);
            }
        }
    }

    public void Process_Send(SocketAsyncEventArgs send_event_args)
    {
        if (send_event_args.SocketError != SocketError.Success)
        {
            Console.WriteLine($"Send Failed with ERROR : {send_event_args.SocketError}");

            return;
        }

        lock (sending_queue_obj)
        {
            sending_queue.Dequeue();
            if (sending_queue.Count > 0)
            {
                Start_Send();
            }
        }
    }

    public void Close()
    {
        if (socket != null)
        {
            try
            {
                socket.Shutdown(SocketShutdown.Both);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        socket.Close();
        socket = null;
    }
}