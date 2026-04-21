using dod_autochess_poc.Configuration;
using dod_autochess_poc.Core.Entities;
using dod_autochess_poc.Core.Systems;
using dod_autochess_poc.Core.Time;
using dod_autochess_poc.Game;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace dod_autochess_poc.Core;

public class Engine : BackgroundService
{
    private readonly ILogger<Engine> _logger;
    private readonly EntityManager _entityManager;
    private readonly SystemManager _systemManager;
    private readonly TimeManager _timeManager;
    private readonly EngineConfiguration _configuration;

    public Engine(
        ILogger<Engine> logger, 
        EntityManager entityManager, 
        SystemManager systemManager,
        IConfiguration configuration,
        TimeManager timeManager)
    {
        _logger = logger;
        _entityManager = entityManager;
        _systemManager = systemManager;
        _configuration = configuration.GetSection("EngineConfiguration").Get<EngineConfiguration>();
        _timeManager = timeManager;
    }
    
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting engine loop");
        
        Entity entity1 = _entityManager.CreateEntity();
        _entityManager.Add(entity1, new HealthComponent() { CurrentHealth = 100, MaxHealth = 100 });
        
        Entity entity2 = _entityManager.CreateEntity();
        _entityManager.Add(entity2, new HealthComponent() { CurrentHealth = 150, MaxHealth = 150 });
        
        TimeSpan targetFrameTime = TimeSpan.FromMilliseconds(1000.0 / _configuration.TargetFPS);

        while (!cancellationToken.IsCancellationRequested)
        {
            DateTime frameStart = DateTime.UtcNow;
            _entityManager.Add(entity1, new DamageComponent() { Amount = 10 });
            _entityManager.Add(entity1, new HealComponent() { Amount = 5 });
            
            _entityManager.Add(entity2, new DamageComponent() { Amount = 10 });
            _entityManager.Add(entity2, new HealComponent() { Amount = 20 });
            
            _timeManager.Tick();
            await _systemManager.RunAsync(cancellationToken);
            _entityManager.Flush();
            
            var elapsed = DateTime.UtcNow - frameStart;
            var remaining = targetFrameTime - elapsed;
            if (remaining > TimeSpan.Zero)
                await Task.Delay(remaining, cancellationToken);
        }
        
        _logger.LogInformation("Engine loop stopped");
    }
}