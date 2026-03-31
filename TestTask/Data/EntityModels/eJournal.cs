using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace TestTask.Data.EntityModels
{
    [Index(nameof(EventId), IsUnique = false)]
    public class eJournal
    {
        public long Id { get; set; }
        public Guid EventId { get; set; }
        public DateTime CreatedAt { get; set; }
        [MaxLength(4000)]
        public string Text { get; set; }
    }
}
