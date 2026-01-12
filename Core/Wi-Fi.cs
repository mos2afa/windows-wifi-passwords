using QRCoder;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Core
{
    public class NetworkProfile
    {
        public string SSID { get; set; }
        public string Password { get; set; }
        public string Encryption { get; set; }

        public bool Hidden { get; set; }
        public string HiddenText => Hidden ? "Hidden" : "Not Hidden";

        public NetworkProfile() { }

        public NetworkProfile(string ssid, string password, string encryption, bool hidden)
        {
            this.SSID = ssid;
            this.Password = password;
            this.Encryption = encryption;
            this.Hidden = hidden;
        }

        public override string ToString()
        {
            return $"{SSID.Trim(),-20} | {Password,-20} | "
                  + $"{Encryption,-20} | {HiddenText,-10}";
        }
    }

    public class Network
    {
        static string AllProfilesCommand = "wlan show profiles";

        static string GetProfileCommand(string ProfileName)
        {
            return $"wlan show profile name=\"{ProfileName.Trim()}\" key=clear";
        }

        static string RunCmd(string command)
        {
            var psi = new ProcessStartInfo
            {
                FileName = "netsh.exe",
                Arguments = command,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };

            using (var process = new Process { StartInfo = psi })
            {
                process.Start();

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                process.WaitForExit();

                if (!string.IsNullOrEmpty(error))
                    return error;

                return output;
            }
        }

        static List<string> GetProfilesNames()
        {
            List<string> names = new List<string>();

            string[] profileNames = RunCmd(AllProfilesCommand).Split('\n');
            foreach (string Name in profileNames)
            {
                if (Name.Contains("All User Profile"))
                {
                    int nameStartIndex = Name.IndexOf(':') + 2;

                    names.Add(Name.Substring(nameStartIndex));
                }
            }
            return names;
        }

        private static string GetValueAfterColon(string line)
        {
            int index = line.IndexOf(':');
            return index >= 0 ? line.Substring(index+1).Trim() : string.Empty;
        }

        public static NetworkProfile GetNetworkProfile(string ssid)
        {
            NetworkProfile profile = new NetworkProfile
            {
                SSID = ssid
            };

            string command = GetProfileCommand(ssid);
            string[] lines = RunCmd(command).Split('\n');

            foreach (string line in lines)
            {
                if (line.Contains("Key Content"))
                {
                    profile.Password = GetValueAfterColon(line);
                }
                else if (line.Contains("Authentication"))
                {
                    profile.Encryption = GetValueAfterColon(line);
                }
                else if (line.Contains("Network broadcast"))
                {
                    profile.Hidden = line.Contains("Connect even");
                }
            }

            return profile;
        }


        public static List<NetworkProfile> GetAllNetworkProfiles()
        {
            List<NetworkProfile> profiles = new List<NetworkProfile>();

            GetProfilesNames().AsParallel().ForAll(name => profiles.Add(GetNetworkProfile(name)));

            return profiles;
        }

    }
}
