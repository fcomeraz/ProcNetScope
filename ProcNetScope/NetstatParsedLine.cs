// See https://aka.ms/new-console-template for more information

public class NetstatParsedLine
{
    public required string Protocol { get; set; }
    public required string localAddress { get; set; }
    public required string foreignAddress { get; set; }
    public required string state { get; set; }
    public required string pid { get; set; }
}
