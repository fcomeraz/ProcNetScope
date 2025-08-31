// See https://aka.ms/new-console-template for more information

public class ProcessConnectionInfo
{
    public ProcessDescriptor Process { get; set; }
    public List<Endpoint> ForeignAddresses { get; set; }

    public ProcessConnectionInfo(ProcessDescriptor Process)
    {
        this.Process = Process;
        ForeignAddresses = new List<Endpoint>();
    }
}
