using eCommerceApp.Infrastructure.DependencyInjection;
using eCommerceApp.Application.DependencyInjection;
using Swashbuckle.AspNetCore.SwaggerGen;
using eCommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;
var builder = WebApplication.CreateBuilder(args);

//konfigurasi serilog
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("log/log.txt", rollingInterval : RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();
Log.Logger.Information("Application is building");
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Registrer Infrastructure and Application with injection
builder.Services.AddInfrastructureService(builder.Configuration);
builder.Services.AddApplicationService();

//cros origin agar bisa diakses frontend
builder.Services.AddCors(builder =>
{
    builder.AddDefaultPolicy(
    options =>
    {
        options.AllowAnyHeader()
       .AllowAnyMethod()
       //frontend
       .WithOrigins("https://localhost:7170")
       .AllowAnyOrigin();
       //.AllowCredentials();
    });
    
});

try
{
    var app = builder.Build();
    //pakai cors
    app.UseCors();
    app.UseSerilogRequestLogging();

    // Apply and conection migrations automatically at startup and Database
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<eCommerceApp.Infrastructure.Data.AppDbContext>();
        dbContext.Database.Migrate(); // ini akan membuat DB & jalankan migrasi terbaru
    }

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    //use servisecontainer in infrastructure 
    app.UseInfrastructureService();

    app.UseHttpsRedirection();

    app.UseAuthorization();

    // Route default untuk root `/`
    app.MapGet("/", () => "Welcome to eCommerce API");

    app.MapControllers();

    Log.Logger.Information("Application is running.....");

    app.Run();
}
catch (Exception ex)
{
    Log.Logger.Error(ex, "Application ffailed to start");
}
finally
{ 
    Log.CloseAndFlush();
}
