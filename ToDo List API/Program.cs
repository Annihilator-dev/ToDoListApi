using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TodoListApi.Data;
using TodoListApi.Services;

var builder = WebApplication.CreateBuilder(args);

// EF Core + Postgres
builder.Services.AddDbContext<AppDbContext>(opts =>
    opts.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<TodoService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    var xml = Path.Combine(AppContext.BaseDirectory, "TodoListApi.xml");
    c.IncludeXmlComments(xml);
});

var app = builder.Build();

// Автоматический мигратор с retry
using var scope = app.Services.CreateScope();
var db     = scope.ServiceProvider.GetRequiredService<AppDbContext>();
var log    = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
const int maxTries = 10;
var delay = TimeSpan.FromSeconds(5);
for (var i = 1; i <= maxTries; i++)
{
    try
    {
        db.Database.Migrate();
        log.LogInformation("Миграции применены.");
        break;
    }
    catch (Exception ex) when (i < maxTries)
    {
        log.LogWarning(ex, "Не удалось мигрировать ({Attempt}/{Max}), пытаюсь ещё через {Delay}s", i, maxTries, delay.TotalSeconds);
        Thread.Sleep(delay);
    }
}

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();