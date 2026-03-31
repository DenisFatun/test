using Newtonsoft.Json;
using TestTask.Abstractions.Repositories;

namespace TestTask.Configuration.Middleware
{
    public class ExceptionMiddleware : IMiddleware
    {
        private readonly IJournalRepository _journalRepository;

        public ExceptionMiddleware( IJournalRepository journalRepository)
        {
            _journalRepository = journalRepository;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {            
            try
            {                
                await next(context);
            }
            catch (SecureException ex)
            {                
                await _journalRepository.CreateAsync(ex.Message);
                var responseObject = new { type = "Secure", _journalRepository.EventId, data = new { message = ex.Message } };
                await SetResponse(context, responseObject);
            }
            catch (Exception ex)
            {                
                await _journalRepository.CreateAsync(ex.StackTrace);
                var responseObject = new { type = "Exception", _journalRepository.EventId, data = new { message = $"Internal server error ID = {_journalRepository.EventId}" } };
                await SetResponse(context, responseObject);
            }
        }

        private async Task SetResponse(HttpContext context, object responseObject)
        {
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.StatusCode = 500;
            await context.Response.WriteAsync(JsonConvert.SerializeObject(responseObject));
        }       
    }
}
