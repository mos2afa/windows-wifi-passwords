using Core;
using System;
using System.Collections.Generic;

internal class Program
{
    static void Main(string[] args)
    {
        List<NetworkProfile> AllProfiles = Network.GetAllNetworkProfiles();

        Console.ForegroundColor = ConsoleColor.Green;

        Console.WriteLine("\n" + new string('=', 100));
        Console.WriteLine("All Network Profiles".PadLeft(55));
        Console.WriteLine(new string('=', 100));

        Console.WriteLine($"    | {"SSID",-20} | {"Password",-20} | {"Encryption",-20} | {"Visibility",-10}");
        Console.WriteLine(new string('=', 100));

        for (int i = 0; i < AllProfiles.Count; i++)
        {
            Console.WriteLine($"{i + 1,3} | {AllProfiles[i].ToString()}");
            Console.WriteLine(new string('-', 100));
        }

        Console.WriteLine(new string('=', 100));

        Console.ReadKey();
    }
}

