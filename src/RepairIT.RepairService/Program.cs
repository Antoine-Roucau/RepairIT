using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.DB;
using RepairIT.RepairService.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("RepairDb")
    ?? throw new InvalidOperationException("ConnectionStrings:RepairDb manquant dans appsettings.json");

builder.Services.AddDbContext<RepairDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<IReparationService, ReparationService>();

// echange des enums en string dans les json
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Cree et init BD si besoin
await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<RepairDbContext>();
    await RepairDbInitializer.InitialiserAsync(context, app.Logger);
}

app.UseAuthorization();

app.MapControllers();

// Verif
app.MapGet("/", () => "RepairIT.RepairService is running");

app.UseSwagger();
app.UseSwaggerUI();

await app.RunAsync();