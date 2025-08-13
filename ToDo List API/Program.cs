using System;
using System.IO;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog;
using TodoListApi.Data;
using TodoListApi.Mappings;
using TodoListApi.Repositories;
using TodoListApi.Services;
using TodoListApi.Middlewares;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// 0) Настройка Serilog (до builder)
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()                             // уровни логов
    .Enrich.FromLogContext()                          // добавляет RequestId, UserId и др. из контекста
    .WriteTo.Console()                                // вывод в консоль
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day) // файлы в папке Logs
    .CreateLogger();

try
{
    Log.Information("Запуск приложения");

    var builder = WebApplication.CreateBuilder(args);

    // Включаем Serilog как логгер для Host
    builder.Host.UseSerilog();

    // 1) EF Core + Postgres
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

    // 2) Репозиторий + сервис
    builder.Services.AddScoped<ITodoRepository, TodoRepository>();
    builder.Services.AddScoped<TodoService>();

    // 3) AutoMapper
    builder.Services.AddAutoMapper(typeof(MappingProfile));

    // 4) Контроллеры и Swagger
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        var xmlPath = Path.Combine(AppContext.BaseDirectory, "TodoListApi.xml");
        if (File.Exists(xmlPath))
            options.IncludeXmlComments(xmlPath);
    });

    var app = builder.Build();

    // 5) Глобальные логи запросов (короткие access-логи)
    app.UseSerilogRequestLogging(opts =>
    {
        // Логируем минимальную полезную информацию по каждому запросу
        opts.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
    });

    // 6) Middleware глобальной обработки исключений — ставим РАНО, чтобы поймать всё
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    // 7) Автоматические миграции при старте (с ретраями)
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
}
catch (Exception ex)
{
    Log.Fatal(ex, "Фатальная ошибка при запуске");
}
finally
{
    Log.CloseAndFlush();
}
