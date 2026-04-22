using dod_autochess_poc.Core.Entities;
using dod_autochess_poc.Core.Systems;
using dod_autochess_poc.Core.Time;
using dod_autochess_poc.UI;
using dod_autochess_poc.UI.Dtos;
using dod_autochess_poc.UI.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace dod_autochess_poc.Game;

[Reads(typeof(HealthComponent))]
public class BroadcastSystem : ISystem
{
    private readonly EntityManager _entityManager;
    private readonly GameStateService _gameStateService;
    private readonly TimeManager _time;
    private readonly ILogger<BroadcastSystem> _logger;

    public BroadcastSystem(
        EntityManager em, 
        GameStateService gameStateService,
        TimeManager time,
        ILogger<BroadcastSystem> logger)
    {
        _entityManager = em;
        _gameStateService = gameStateService;
        _time = time;
        _logger = logger;
    }

    public void Update()
    {
        var state = new GameStateDto
        {
            Frame = _time.FrameCount,
            Entities = _entityManager.QueryEntities(e => _entityManager.Has<HealthComponent>(e))
                .Select(e =>
                {
                    var hp = _entityManager.Get<HealthComponent>(e);
                    return new EntityState(e.Id, hp.CurrentHealth, hp.MaxHealth);
                })
                .ToList()
        };

        _gameStateService.Push(state);
        _logger.LogInformation("Broadcasted game state for frame {FrameCount} with {EntityCount} entities.", state.Frame, state.Entities.Count);
    }
}