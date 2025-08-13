using System;
using System.IO;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TodoListApi.Data;
using TodoListApi.Services;
using TodoListApi.Mappings;
using TodoListApi.Repositories;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// 1) EF Core + Postgres
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2) Регистрируем репозиторий
builder.Services.AddScoped<ITodoRepository, TodoRepository>();

// 3) Ваш сервис
builder.Services.AddScoped<TodoService>();

// 4) AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// 5) Контроллеры и Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlPath = Path.Combine(AppContext.BaseDirectory, "TodoListApi.xml");
    options.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// Миграции при старте
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    const int maxAttempts = 10;
    var delayBetweenTries = TimeSpan.FromSeconds(5);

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
                "Не удалось применить миграции (попытка {Attempt}/{Max}). Жду {Delay}s...",
                attempt, maxAttempts, delayBetweenTries.TotalSeconds);
            Thread.Sleep(delayBetweenTries);
        }
    }
}

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();