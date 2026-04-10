using System.Net.Sockets;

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
