// See https://aka.ms/new-console-template for more information

using System.Security.Principal;

bool isAdmin = new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);

if (!isAdmin)
{
    Console.WriteLine("Warning: This application is not running with administrative privileges.");
    Console.WriteLine("Some information may be incomplete or unavailable.");
    Console.WriteLine("Please run the application as an administrator for full functionality.");
    pause();
    Console.Clear();
}

var netstatOpenPorts = Netstat.GetNetstatStablishedOpenPorts();
foreach (var op in netstatOpenPorts)
{
    Console.WriteLine($"{op.Process.ProcessName} (PID: {op.Process.PID})");
    Console.WriteLine($"  {op.Process.FilePath}");
    foreach(var (fa, index) in op.ForeignAddresses.Select((value, i) => (value, i)))
    {
        var geo = fa.WhoAmI();
        Console.WriteLine($"    {fa.IP}:{fa.Port}");
        Console.WriteLine($"    {geo.org}");
        if (index < op.ForeignAddresses.Count - 1)
            Console.WriteLine("    --------------------");
    }
    Console.WriteLine();
}

pause();

void pause()
{
    if (Console.IsInputRedirected)
    {
        Console.WriteLine("Press Enter to continue...");
        try { Console.ReadLine(); } catch { /* ignore */ }
    }
    else
    {
        Console.Write("Press any key to continue . . . ");
        try
        {
            Console.TreatControlCAsInput = true;
            while (Console.KeyAvailable) Console.ReadKey(true); // flush buffer
            _ = Console.ReadKey(true);
            Console.WriteLine();
        }
        finally
        {
            Console.TreatControlCAsInput = false;
        }
    }
}
