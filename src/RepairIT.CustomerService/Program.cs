using Microsoft.EntityFrameworkCore;
using RepairIT.CustomerService.DB;
using RepairIT.CustomerService.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("CustomerDb")
    ?? throw new InvalidOperationException("ConnectionStrings:CustomerDb manquant dans appsettings.json");

builder.Services.AddDbContext<CustomerDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<IClientService, ClientService>();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Cree et init BD si besoin
await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CustomerDbContext>();
    await CustomerDbInitializer.InitialiserAsync(context, app.Logger);
}

app.UseAuthorization();

app.MapControllers();

// Verif
app.MapGet("/", () => "RepairIT.CustomerService is running");

app.UseSwagger();
app.UseSwaggerUI();

await app.RunAsync();