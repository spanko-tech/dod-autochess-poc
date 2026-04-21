using dod_autochess_poc.Core;
using dod_autochess_poc.Core.Entities;
using dod_autochess_poc.Core.StartupHelpers;
using dod_autochess_poc.Core.Systems;
using dod_autochess_poc.Game;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.AddComponentRegistry();
builder.AddTimeManager();

builder.Services.AddSingleton<SystemManager>();
builder.Services.AddSingleton<EntityManager>();

builder.Services.AddSingleton<ISystem, DamageSystem>();
builder.Services.AddSingleton<ISystem, HealSystem>();

builder.Services.AddHostedService<Engine>();

var app = builder.Build();
app.Run();