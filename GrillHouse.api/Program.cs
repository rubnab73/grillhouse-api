using GrillHouse.Api.Data;
using GrillHouse.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<GrillHouseDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("GrillHouseDb")));

builder.Services.AddScoped<MenuService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<GrillHouseDbContext>();
    await MenuSeeder.SeedMenuAsync(db);
}

app.MapControllers();
app.Run();