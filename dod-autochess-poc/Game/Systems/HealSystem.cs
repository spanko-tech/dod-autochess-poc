using dod_autochess_poc.Core.Entities;
using dod_autochess_poc.Core.Systems;
using Microsoft.Extensions.Logging;

namespace dod_autochess_poc.Game;


[Reads(typeof(HealComponent))]
[Writes(typeof(HealthComponent))]
public class HealSystem : ISystem
{
    private readonly EntityManager _entityManager;
    private readonly ILogger<DamageSystem> _logger;
    
    public HealSystem(EntityManager entityManager, ILogger<DamageSystem> logger)
    {
        _entityManager = entityManager;
        _logger = logger;
    }

    public void Update()
    {
        foreach(Entity entity in _entityManager.QueryEntities(e => _entityManager.Has<HealthComponent>(e) && _entityManager.Has<HealComponent>(e)))
        {
            ref HealthComponent health = ref _entityManager.Get<HealthComponent>(entity);
            ref HealComponent heal = ref _entityManager.Get<HealComponent>(entity);
            
            health.CurrentHealth += heal.Amount;
            if (health.CurrentHealth > health.MaxHealth)
                health.CurrentHealth = health.MaxHealth;
            
            _logger.LogInformation("Entity {EntityId} healed for {HealAmount}, current health: {CurrentHealth}", entity.Id, heal.Amount, health.CurrentHealth);
            
            _entityManager.Remove<HealComponent>(entity);
        }
    }
}