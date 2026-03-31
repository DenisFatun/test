using TestTask.Models.Journal;

namespace TestTask.Abstractions.Repositories
{
    public interface IJournalRepository : IRepository
    {
        Guid EventId { get; }
        Task CreateAsync(string text);
        Task<List<JournalDetails>> GetByEventIdAsync(Guid eventId);
        Task<JournalRange> ListAsync(JournalGetRangeRequest request);
    }
}
