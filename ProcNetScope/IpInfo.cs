// See https://aka.ms/new-console-template for more information

using System.Configuration;

public class IpInfo
{
    public string? ip { get; set; }
    public string? city { get; set; }
    public string? region { get; set; }
    public string? country { get; set; }
    public string? loc { get; set; }
    public string? org { get; set; }
    public string? postal { get; set; }
    public string? timezone { get; set; }
    public string? readme { get; set; }

    public IpInfo(string ip)
    {
        this.ip = ip;
        if (!isBogon(ip))
        {
            try
            {
                string? token = null;
                try
                {
                    token = ConfigurationManager.AppSettings["IPINFO_TOKEN"];
                }
                catch
                {

                }

                var url = $"https://ipinfo.io/{ip}/json";
                if (!string.IsNullOrWhiteSpace(token))
                {
                    url += (url.Contains('?') ? "&" : "?") + "token=" + Uri.EscapeDataString(token);
                }
                using var client = new System.Net.Http.HttpClient();
                var response = client.GetAsync(url).GetAwaiter().GetResult();
                response.EnsureSuccessStatusCode();
                var json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                var data = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, System.Text.Json.JsonElement>>(json);
                if (data != null)
                {
                    city = GetString(data, "city");
                    region = GetString(data, "region");
                    country = GetString(data, "country");
                    loc = GetString(data, "loc");
                    org = GetString(data, "org");
                    postal = GetString(data, "postal");
                    timezone = GetString(data, "timezone");
                    readme = GetString(data, "readme");
                }
            }
            catch (Exception)
            {
                // Ignore errors
            } 
        }
    }

    private static bool isBogon(string ip)
    {
        if (string.IsNullOrWhiteSpace(ip))
            return true;

        if (!System.Net.IPAddress.TryParse(ip, out var address))
            return true;

        var bytes = address.GetAddressBytes();
        if (bytes.Length != 4)
            return false; // Only IPv4 considered for bogon detection.

        uint value = (uint)(bytes[0] << 24 | bytes[1] << 16 | bytes[2] << 8 | bytes[3]);

        static uint ToUint(int a, int b, int c, int d) => (uint)((a << 24) | (b << 16) | (c << 8) | d);
        bool In(uint start, uint end) => value >= start && value <= end;

        // Checks (ordered roughly by frequency)
        if (In(ToUint(10, 0, 0, 0), ToUint(10, 255, 255, 255))) return true;              // 10/8
        if (In(ToUint(172, 16, 0, 0), ToUint(172, 31, 255, 255))) return true;            // 172.16/12
        if (In(ToUint(192, 168, 0, 0), ToUint(192, 168, 255, 255))) return true;          // 192.168/16
        if (In(ToUint(127, 0, 0, 0), ToUint(127, 255, 255, 255))) return true;            // 127/8
        if (In(ToUint(169, 254, 0, 0), ToUint(169, 254, 255, 255))) return true;          // 169.254/16
        if (In(ToUint(100, 64, 0, 0), ToUint(100, 127, 255, 255))) return true;           // 100.64/10
        if (In(ToUint(198, 18, 0, 0), ToUint(198, 19, 255, 255))) return true;            // 198.18/15
        if (In(ToUint(0, 0, 0, 0), ToUint(0, 255, 255, 255))) return true;                // 0/8
        if (In(ToUint(192, 0, 0, 0), ToUint(192, 0, 0, 255))) return true;                // 192.0.0/24
        if (In(ToUint(192, 0, 2, 0), ToUint(192, 0, 2, 255))) return true;                // 192.0.2/24
        if (In(ToUint(192, 88, 99, 0), ToUint(192, 88, 99, 255))) return true;            // 192.88.99/24
        if (In(ToUint(198, 51, 100, 0), ToUint(198, 51, 100, 255))) return true;          // 198.51.100/24
        if (In(ToUint(203, 0, 113, 0), ToUint(203, 0, 113, 255))) return true;            // 203.0.113/24
        if (In(ToUint(224, 0, 0, 0), ToUint(239, 255, 255, 255))) return true;            // 224/4 multicast
        if (In(ToUint(240, 0, 0, 0), ToUint(255, 255, 255, 254))) return true;            // 240/4 future
        if (value == ToUint(255, 255, 255, 255)) return true;                             // limited broadcast

        return false;
    }

    private static string? GetString(Dictionary<string, System.Text.Json.JsonElement> dict, string key)
    => dict.TryGetValue(key, out var el) && el.ValueKind == System.Text.Json.JsonValueKind.String ? el.GetString() : null;
}
