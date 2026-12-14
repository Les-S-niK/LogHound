namespace LogHound.Core.Detector;

public class Finding
{
    public string Ip { get; set; }
    public int Count { get; set; }
    public DateTimeOffset First { get; set; }
    public DateTimeOffset Last { get; set; }

    public Finding(string ip, int count, DateTimeOffset first, DateTimeOffset last)
    {
        Ip = ip;
        Count = count;
        First = first;
        Last = last;
    }

    public override string ToString()
    {
        return $"IP: {Ip} | Запросов: {Count} | Период: {First:yyyy-MM-dd HH:mm:ss} - {Last:yyyy-MM-dd HH:mm:ss}";
    }
}
