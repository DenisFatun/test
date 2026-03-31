using Microsoft.EntityFrameworkCore;
using TestTask.Abstractions.Operations;
using TestTask.Abstractions.Repositories;
using TestTask.Configuration.Endpoints;
using TestTask.Configuration.Middleware;
using TestTask.Data;
using TestTask.Implementions.Operations;
using TestTask.Implementions.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddEntityFrameworkNpgsql().AddDbContext<MainDbContext>(
    options => options.UseNpgsql(builder.Configuration.GetConnectionString("DbConnection"))
    .UseLowerCaseNamingConvention());

builder.Services.AddTransient<ITreeRepository, TreeRepository>();
builder.Services.AddTransient<INodeRepository, NodeRepository>();
builder.Services.AddScoped<IJournalRepository, JournalRepository>();

builder.Services.AddTransient<ITreeGetOperation, TreeGetOperation>();
builder.Services.AddTransient<INodeCreateOperation, NodeCreateOperation>();

builder.Services.AddScoped<LogMiddleware>();
builder.Services.AddScoped<ExceptionMiddleware>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.AddJournalEndpoints();
app.AddTreeEndpoints();
app.AddNodeEndpoints();

using (var scope = app.Services.CreateScope())
{
    var sandBoxDbContext = scope.ServiceProvider.GetRequiredService<MainDbContext>();
    sandBoxDbContext.Database.Migrate();
}

app.UseMiddleware<LogMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();

app.Run();
