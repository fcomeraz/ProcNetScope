// See https://aka.ms/new-console-template for more information

public class ProcessDescriptor
{
    public string ProcessName { get; set; }
    public string PID { get; set; }
    public string FilePath { get; set; }

    public ProcessDescriptor(string pid)
    {
        this.PID = pid;
        try
        {
            var process = System.Diagnostics.Process.GetProcessById(int.Parse(pid));
            this.ProcessName = process.ProcessName;
            this.FilePath = process.MainModule?.FileName ?? "N/A";
        }
        catch (Exception ex)
        {
            this.ProcessName = "N/A";
            this.FilePath = "N/A";
        }
    }
}
