internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Stating Game Server");

        NetworkService net_service = new NetworkService();

        net_service.Init();
        net_service.Listen("0.0.0.0", 7979, 100);

        Console.WriteLine("Server is Running");
        Console.ReadKey();
    }
}



