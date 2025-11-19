using ECommerce.Infrastructure;
using ECommerce.Projector;

using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<WriteDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddDbContext<ReadDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
await host.RunAsync();