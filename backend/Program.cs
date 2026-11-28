using backend.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi(); // Для .NET 9

// Регистрируем сервис с защитой от гонки данных
builder.Services.AddSingleton<ITicketService, TicketService>();

// Настраиваем CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // Включаем Scalar вместо Swagger
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok("Healthy"));
app.MapGet("/info", () => Results.Ok(new { AppName = "Equipment Repair API", Environment = app.Environment.EnvironmentName, Version = "ЛР7" }));

app.MapControllers();
app.Run();