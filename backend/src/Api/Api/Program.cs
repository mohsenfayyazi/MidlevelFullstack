using Application;
using Infrastructure;
using Microsoft.OpenApi.Models;

namespace Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Resolve & log DB path (optional)
        var dbPath = Path.GetFullPath("../../db/app.db");
        Console.WriteLine($"[INFO] Using DB at: {dbPath}");
        var cs = $"Data Source={dbPath};Version=3;Cache=Shared";

        // DI
        builder.Services.AddSingleton(new DatabaseOptions { ConnectionString = cs });
        builder.Services.AddLogging();
        builder.Services.AddSingleton<ISessionFactoryProvider, SessionFactoryProvider>();
        builder.Services.AddScoped<IEventRepository, EventRepository>();
        builder.Services.AddScoped<ITicketRepository, TicketRepository>();
        builder.Services.AddScoped<IEventService, EventService>();
        builder.Services.AddScoped<ITicketService, TicketService>();
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(o => o.SwaggerDoc("v1", new OpenApiInfo { Title = "Events API", Version = "v1" }));

        var app = builder.Build();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.MapControllers();
        app.Run();
    }
}
