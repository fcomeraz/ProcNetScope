// See https://aka.ms/new-console-template for more information

public class Netstat
{    
    public static List<ProcessConnectionInfo> GetNetstatStablishedOpenPorts()
    {
        List<ProcessConnectionInfo> netstatEntries = new List<ProcessConnectionInfo>();

        string command = "netstat -ano | findstr \"ESTABLISHED\"";

        List<NetstatParsedLine> netstatRAWEntries = new List<NetstatParsedLine>();

        var processInfo = new System.Diagnostics.ProcessStartInfo("cmd.exe", "/c " + command)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = System.Diagnostics.Process.Start(processInfo);

        if (process == null)
        {
            throw new Exception("Failed to start process.");
        }

        string output = process.StandardOutput.ReadToEnd();
        string error = process.StandardError.ReadToEnd();
        process.WaitForExit();
        if (!string.IsNullOrEmpty(error))
        {
            throw new Exception("Error: " + error);
        }
        else
        {
            var lines = output.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 5)
                {
                    NetstatParsedLine entry = new NetstatParsedLine
                    {
                        Protocol = parts[0],
                        localAddress = parts[1],
                        foreignAddress = parts[2],
                        state = parts[3],
                        pid = parts[4]
                    };
                    netstatRAWEntries.Add(entry);
                }
            }
        }

        foreach (var entry in netstatRAWEntries)
        {
            var processDescriptor = new ProcessDescriptor(entry.pid);
            var foreignAddress = new Endpoint(entry.foreignAddress);
            if (netstatEntries.Any(e => e.Process.PID == processDescriptor.PID))
            {
                var existingEntry = netstatEntries.First(e => e.Process.PID == processDescriptor.PID);
                if (!existingEntry.ForeignAddresses.Any(fa => fa.IP == foreignAddress.IP))
                {
                    existingEntry.ForeignAddresses.Add(foreignAddress);
                }

            }
            else
            {
                var netstatEntry = new ProcessConnectionInfo(processDescriptor);
                netstatEntry.ForeignAddresses.Add(foreignAddress);
                netstatEntries.Add(netstatEntry);
            }
        }

        return netstatEntries;
    }
}