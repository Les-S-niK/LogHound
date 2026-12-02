namespace LogHound.Core;
    public class LogEntry
    {
        public string Ip { get; set; }
        public DateTimeOffset Time { get; set; }
        public string Method { get; set; }
        public string Path { get; set; }
        public int Status { get; set; }
    }
    public LogEntry(string ip, DateTimeOffset time, string method, string path, int status)
    {
        Ip = ip;
        Time = time;
        Method = method;
        Path = path;
        Status = status;
    }
