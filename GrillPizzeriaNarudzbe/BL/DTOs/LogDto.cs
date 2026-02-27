namespace BL.DTOs
{
    public class LogDto
    {
        public DateTime Timestamp { get; set; }
        public string Level { get; set; } = null!;
        public string Message { get; set; } = null!;
   
    }
}
