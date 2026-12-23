using System.Text.Json.Serialization;
using IndustrialMaintenanceApi.Controllers;
using IndustrialMaintenanceApi.Data;
using IndustrialMaintenanceApi.Services;
using IndustrialMaintenanceApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Не указана строка подключения к базе данных.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

// Scoped: отдельные экземпляры на каждый HTTP-запрос.
builder.Services.AddScoped<IMaintenanceRepository, MaintenanceRepository>();
builder.Services.AddScoped<IEquipmentService, EquipmentService>();
builder.Services.AddScoped<ITechnicianService, TechnicianService>();
builder.Services.AddScoped<IMaintenanceTaskService, MaintenanceTaskService>();
builder.Services.AddScoped<IReportService, ReportService>();

// Singleton: один сервис расчета приоритета на все приложение (состояние не хранит).
builder.Services.AddSingleton<IPriorityService, PriorityService>();

builder.Services.AddControllers(options => options.Filters.Add<ApiExceptionFilter>())
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
        // Клиент не может передавать поля, не предусмотренные входным DTO.
        options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
    });

builder.Services.AddProblemDetails();

// Swagger документирует существующие контроллеры и DTO, не заменяя бизнес-логику.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Планирование и обслуживание промышленного оборудования",
        Version = "v1",
        Description = "ЛР № 2. Серверное Web API: оборудование, специалисты, задачи обслуживания, "
            + "динамический приоритет и сводные LINQ-запросы."
    });
});

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Industrial Maintenance API v1");
        options.DocumentTitle = "Industrial Maintenance API — Swagger";
        options.DocExpansion(DocExpansion.List);
        options.DisplayRequestDuration();
    });

    // Корневой URL открывает документацию. Маршруты Web API остаются прежними.
    app.MapGet("/", () => Results.Redirect("/swagger/index.html"))
        .ExcludeFromDescription();
}

app.MapControllers();

// DbContext имеет Scoped lifetime; при запуске создаем для него отдельную область.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await SeedData.InitializeAsync(db);
}

await app.RunAsync();
