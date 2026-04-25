using dod_autochess_poc.Core.Entities;
using dod_autochess_poc.Core.Systems;
using Microsoft.Extensions.Logging;

namespace dod_autochess_poc.Game;

[Reads(typeof(DamageComponent))]
[Writes(typeof(HealthComponent))]
public class DamageSystem : ISystem
{
    private readonly EntityManager _entityManager;
    private readonly ILogger<DamageSystem> _logger;
    
    public DamageSystem(EntityManager entityManager, ILogger<DamageSystem> logger)
    {
        _entityManager = entityManager;
        _logger = logger;
    }
    
    public void Update()
    {
        foreach(Entity entity in _entityManager.QueryEntities(e => _entityManager.Has<HealthComponent>(e) && _entityManager.Has<DamageComponent>(e)))
        {
            ref HealthComponent health = ref _entityManager.Get<HealthComponent>(entity);
            ref DamageComponent damage = ref _entityManager.Get<DamageComponent>(entity);
            
            health.CurrentHealth -= damage.Amount;
            _logger.LogInformation("Entity {EntityId} took {DamageAmount} damage, current health: {CurrentHealth}", entity.Id, damage.Amount, health.CurrentHealth);
            
            _entityManager.Remove<DamageComponent>(entity);
            
            if (!health.IsAlive)
            {
                _logger.LogInformation("Entity {EntityId} has died.", entity.Id);
                _entityManager.DeleteEntity(entity);
            }
        }
    }
}