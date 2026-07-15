namespace InsuCore.Domain.Entities
{
    public class Log
    {

        public int Id { get; set; }
        public LogType LogType { get; set; } = LogType.Error;
        public string Source { get; set; }
        public string Details { get; set; }

        public DateTime CreatedAt { get; set; }=DateTime.Now;

    }

    public enum LogType
    {
        Warning,
        Error,
        Information
    }
}
