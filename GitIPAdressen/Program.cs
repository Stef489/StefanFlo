using System;

class Program
{
    static void Main()
    {
        string ip = "8.8.8.8";

        Console.WriteLine($"Scanning {ip}...");

        if (PingScanner.IsHostAlive(ip))
        {
            Console.WriteLine("Host is ONLINE");

            int[] ports = { 80, 443, 22 };

            foreach (int port in ports)
            {
                if (PortScanner.IsPortOpen(ip, port))
                {
                    Console.WriteLine($"Port {port} is OPEN");
                }
                else
                {
                    Console.WriteLine($"Port {port} is CLOSED");
                }
            }
        }
        else
        {
            Console.WriteLine("Host is OFFLINE");
        }
    }
}
public class PortScanner
{
    public static bool IsPortOpen(string ip, int port)
    {
        try
        {
            using (TcpClient client = new TcpClient())
            {
                var result = client.BeginConnect(ip, port, null, null);
                bool success = result.AsyncWaitHandle.WaitOne(500);

                return success && client.Connected;
            }
        }
        catch
        {
            return false;
        }
    }
}

public class PingScanner
{
    public static bool IsHostAlive(string ip)
    {
        try
        {
            Ping ping = new Ping();
            PingReply reply = ping.Send(ip, 1000);

            return reply.Status == IPStatus.Success;
        }
        catch
        {
            return false;
        }
    }
}