using Newtonsoft.Json;
using TestTask.Abstractions.Repositories;

namespace TestTask.Configuration.Middleware
{
    public class LogMiddleware : IMiddleware
    {
        private IJournalRepository _journalRepository;

        public LogMiddleware(IJournalRepository journalRepository)
        {  
            _journalRepository = journalRepository;
        }

        public async Task InvokeAsync(HttpContext httpContext, RequestDelegate next)
        {
            _journalRepository = httpContext.RequestServices.GetRequiredService<IJournalRepository>();
            await RequestLog(httpContext);

            using MemoryStream responseBody = new MemoryStream();
            Stream originalBodyStream = httpContext.Response.Body;
            httpContext.Response.Body = responseBody;

            await next(httpContext);                        

            await ResponseLog(httpContext.Response);

            responseBody.Seek(0, SeekOrigin.Begin);
            await responseBody.CopyToAsync(originalBodyStream);
        }

        private async Task RequestLog(HttpContext context)
        {
            context.Request.EnableBuffering();

            using var sr = new StreamReader(context.Request.Body, leaveOpen: true);
            var requestBody = await sr.ReadToEndAsync();
            context.Request.Body.Position = 0;

            var text = new
            {
                context.Request.Path,
                context.Request.Method,
                QueryString = context.Request.QueryString.ToString(),
                Headers = context.Request.Headers.Where(h => h.Key != "Authorization").ToDictionary(h => h.Key, h => h.Value.ToString()),
                Body = requestBody?.Length > 2000 ? requestBody.Substring(0, 2000) : requestBody,
                IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                UserAgent = context.Request.Headers["User-Agent"].ToString()
            };
            await _journalRepository.CreateAsync(JsonConvert.SerializeObject(text));
        }

        private async Task ResponseLog(HttpResponse response)
        {
            response.Body.Seek(0, SeekOrigin.Begin);
            using var sr = new StreamReader(response.Body, leaveOpen: true);
            string responseBodyText = await sr.ReadToEndAsync();
            response.Body.Seek(0, SeekOrigin.Begin);
            var text = new
            {
                response.StatusCode,
                Body = responseBodyText?.Length > 2000 ? responseBodyText.Substring(0, 2000) : responseBodyText
            };

            await _journalRepository.CreateAsync(JsonConvert.SerializeObject(text));
        }       
    }
}