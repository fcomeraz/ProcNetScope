// See https://aka.ms/new-console-template for more information

public class Endpoint
{
    public string IP { get; set; }
    public string Port { get; set; }
    public Endpoint(string endpointAddress)
    {
        var parts = endpointAddress.Split(':');
        if (parts.Length == 2)
        {
            this.IP = parts[0];
            this.Port = parts[1];
        }
        else
        {
            this.IP = "N/A";
            this.Port = "N/A";
        }
    }

    public IpInfo WhoAmI()
    {
        var geo = new IpInfo(this.IP);
        return geo;
    }
}
