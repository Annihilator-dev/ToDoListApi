using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TodoListApi.Data;
using TodoListApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<TodoService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db     = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    const int    maxAttempts       = 10;
    var          delayBetweenTries = TimeSpan.FromSeconds(5);

    for (int attempt = 1; attempt <= maxAttempts; attempt++)
    {
        try
        {
            db.Database.Migrate();
            logger.LogInformation("Миграции успешно применены.");
            break;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex,
                "Не удалось применить миграции (попытка {Attempt}/{Max}). Жду {Delay}s перед следующей попыткой...",
                attempt, maxAttempts, delayBetweenTries.TotalSeconds);
            Thread.Sleep(delayBetweenTries);
        }
    }
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();