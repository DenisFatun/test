using Microsoft.EntityFrameworkCore;
using TestTask.Abstractions.Repositories;
using TestTask.Configuration;
using TestTask.Data;
using TestTask.Data.EntityModels;
using TestTask.Models.Journal;

namespace TestTask.Implementions.Repositories
{
    public class JournalRepository : IJournalRepository
    {
        private readonly MainDbContext _dbContext;
        public Guid EventId { get; } = Guid.NewGuid();

        public JournalRepository(MainDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task CreateAsync(string text)
        {
            var journal = new eJournal { EventId = EventId, Text = text, CreatedAt = DateTime.UtcNow };
            _dbContext.Journals.Add(journal);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<JournalDetails>> GetByEventIdAsync(Guid eventId)
        {
            var journals = await _dbContext.Journals.Where(x => x.EventId == eventId).ToListAsync();
            if (journals.Count == 0)
                throw new SecureException($"Events with id {eventId} not found");
            return journals.Select(x => new JournalDetails { Id = x.Id, Text = x.Text, CreatedAt = x.CreatedAt, EventId = x.EventId }).ToList();
        }

        public async Task<JournalRange> ListAsync(JournalGetRangeRequest request)
        {
            var query = _dbContext.Journals.OrderBy(x => x.Id);

            var count = await query.CountAsync();
            var items = await query.Skip(request.Skip).Take(request.Take).ToListAsync();

            return new JournalRange
            {
                Count = count,
                Skip = request.Skip,
                Items = items.Select(x => new Journal { Id = x.Id, EventId = x.EventId, CreatedAt = x.CreatedAt }).ToList(),
            };
        }
    }
}
