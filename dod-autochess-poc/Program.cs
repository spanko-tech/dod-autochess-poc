using dod_autochess_poc.Core;
using dod_autochess_poc.Core.Entities;
using dod_autochess_poc.Core.StartupHelpers;
using dod_autochess_poc.Core.Systems;
using dod_autochess_poc.Game;
using dod_autochess_poc.UI;
using dod_autochess_poc.UI.Components;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting.StaticWebAssets;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddRazorComponents().AddInteractiveServerComponents();

services.AddSingleton<GameStateService>();

builder.AddComponentRegistry();
builder.AddTimeManager();

services.AddSingleton<SystemManager>();
builder.Services.AddSingleton<EntityManager>();

services.AddSingleton<ISystem, DamageSystem>();
services.AddSingleton<ISystem, HealSystem>();
services.AddSingleton<ISystem, BroadcastSystem>();

services.AddHostedService<Engine>();

var app = builder.Build();

StaticWebAssetsLoader.UseStaticWebAssets(app.Environment, app.Configuration);
app.UseRouting();
app.MapStaticAssets();
app.UseAntiforgery();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();


await app.RunAsync();