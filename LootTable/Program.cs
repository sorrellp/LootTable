using LootTable;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<Processor>();

var host = builder.Build();
host.Services.GetRequiredService<Processor>().Process();