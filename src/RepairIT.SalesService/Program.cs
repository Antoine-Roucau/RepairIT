using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.DB;
using RepairIT.SalesService.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("SalesDb")
    ?? throw new InvalidOperationException("ConnectionStrings:SalesDb manquant dans appsettings.json");

builder.Services.AddDbContext<SalesDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<IVenteService, VenteService>();
builder.Services.Configure<StatistiquesOptions>(builder.Configuration.GetSection(StatistiquesOptions.Section));

builder.Services.AddOptions<StatistiquesOptions>()
    .Bind(builder.Configuration.GetSection(StatistiquesOptions.Section))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IStatistiquesService, StatistiquesService>();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Cree et init BD si besoin
await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SalesDbContext>();
    await SalesDbInitializer.InitialiserAsync(context, app.Logger);
}

app.UseAuthorization();

app.MapControllers();

// Verif
app.MapGet("/", () => "RepairIT.SalesService is running");

app.UseSwagger();
app.UseSwaggerUI();

await app.RunAsync();