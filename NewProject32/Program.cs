using Microsoft.EntityFrameworkCore;
using NewProject32.Collectors;
using NewProject32.Collectors.Interfaces;
using NewProject32.Infrastraction;
using NewProject32.Repositories;
using NewProject32.Repositories.Interfaces;
using NewProject32.Services;
using NewProject32.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient();

builder.Services.AddScoped<IVersionCollector, VaultwardenCollector>();
builder.Services.AddScoped<IVersionCollector, FreepbxCollector>();
builder.Services.AddScoped<IVersionCollector, JenkinsCollector>();
builder.Services.AddScoped<IVersionCollector, JitsiMeetCollector>();
builder.Services.AddScoped<IVersionCollector, SuiteCrmCollector>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddScoped<IVersionCollectorService, VersionCollectorService>();

var connectionString = builder.Configuration.GetConnectionString("PostgresConnection");
builder.Services.AddDbContext<VersionCollectorDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();


using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<VersionCollectorDbContext>();
    dbContext.Database.Migrate(); 
}

app.Run();
