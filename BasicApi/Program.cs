using BasicApi.IRepository;
using BasicApi.Models;
using BasicApi.Repository;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<DemoDbContext>(opition =>
{
    opition.UseSqlServer(builder.Configuration.GetConnectionString("con"));
}, ServiceLifetime.Scoped);

builder.Services.AddTransient<IDepartmentServices, DepartmentServices>();

var app = builder.Build();

var cultureInfo = new CultureInfo("ar-EG"); // Or another Gregorian-based culture
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

using (var scope = app.Services.CreateScope())
{
    try
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<DemoDbContext>();
        var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();
        if (dbContext.Database.GetPendingMigrations().Any())
        {
            dbContext.Database.Migrate();
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine($"Some Error Db {ex.Message}");
        throw;
    }

}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
