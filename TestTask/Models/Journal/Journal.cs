namespace TestTask.Models.Journal
{
    public class Journal
    {
        public long Id { get; set; }
        public Guid EventId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
