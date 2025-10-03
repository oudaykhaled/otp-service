using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using OTPApi.Data;
using OTPApi.Services;
using System;
using System.Linq;
using System.Threading.Tasks;
using OTPApi;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Get connection string from configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
Console.WriteLine($"Using connection string: {connectionString}");

// Add database context
builder.Services.AddDbContext<ApplicationDbContext>(options => 
{
    options.UseNpgsql(connectionString);
});

// Configure services
builder.Services.Configure<Twilio_Config>(builder.Configuration.GetSection("Twilio_Config"));
builder.Services.Configure<DefaultApplicationConfig>(builder.Configuration.GetSection("DefaultApplication"));

if (builder.Configuration.GetSection("Mock").Get<MockConfig>()?.IsMock == true)
{
    builder.Services.AddScoped<IOTPService, OTPMockService>();
}
else
{
    builder.Services.AddScoped<IOTPService, OTPService>();
}

builder.Services.AddScoped<IPhoneService, PhoneService>();

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "OTPApi", Version = "v1" });
    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "OTPApi v1"));
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapControllers();

// Initialize database and default application
await MigrationHelper.InitializeDatabase(app.Services);

app.Run();
