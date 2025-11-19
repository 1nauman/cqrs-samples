using ECommerce.Infrastructure;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<WriteDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddDbContext<ReadDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddControllers();

// Add services to the container.
var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapControllers();
app.Run();