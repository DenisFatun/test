using Microsoft.AspNetCore.Mvc;
using TestTask.Abstractions.Repositories;
using TestTask.Models.Journal;

namespace TestTask.Configuration.Endpoints
{
    public static class JournalEndpoints
    {
        public static void AddJournalEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("api/journal").WithTags("journal");

            group.MapGet("getRange", async (IJournalRepository journalRepository,
                [AsParameters] JournalGetRangeRequest request) =>
            {
                return await journalRepository.ListAsync(request);
            }).Validate<JournalGetRangeRequest>();

            group.MapGet("getSingle", async (IJournalRepository journalRepository,
                [FromQuery] Guid id) =>
            {
                return await journalRepository.GetByEventIdAsync(id);
            });
        }
    }
}
