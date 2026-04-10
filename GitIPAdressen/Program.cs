using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Threading.Tasks;


class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Simple IP Scanner ===");

        Console.Write("Subnetz eingeben (z.B. 192.168.0): ");
        string subnet = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(subnet))
        {
            Console.WriteLine("Ungültiges Subnetz.");
            return;
        }

        Console.WriteLine("\nScanning läuft... bitte warten\n");

        var results = await ScanSubnetAsync(subnet);

        Console.WriteLine("\n=== Ergebnis ===");

        foreach (var result in results)
        {
            Console.WriteLine($"{result.IP} -> {(result.IsAlive ? "ONLINE" : "offline")}");
        }

        Console.WriteLine("\nFertig.");
        Console.ReadKey();
    }

    static async Task<List<IpResult>> ScanSubnetAsync(string subnet)
    {
        var tasks = new List<Task<IpResult>>();

        for (int i = 1; i <= 254; i++)
        {
            string ip = $"{subnet}.{i}";
            tasks.Add(PingIpAsync(ip));
        }

        var results = await Task.WhenAll(tasks);
        return new List<IpResult>(results);
    }

    static async Task<IpResult> PingIpAsync(string ip)
    {
        try
        {
            using var ping = new Ping();
            var reply = await ping.SendPingAsync(ip, 300);

            return new IpResult
            {
                IP = ip,
                IsAlive = reply.Status == IPStatus.Success
            };
        }
        catch
        {
            return new IpResult
            {
                IP = ip,
                IsAlive = false
            };
        }
    }

    class IpResult
    {
        public string IP { get; set; }
        public bool IsAlive { get; set; }
    }
}