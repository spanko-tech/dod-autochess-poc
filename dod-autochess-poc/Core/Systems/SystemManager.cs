using Microsoft.Extensions.Logging;

namespace dod_autochess_poc.Core.Systems;

public class SystemManager
{
    private readonly ILogger<SystemManager> _logger;
    private readonly List<ISystem> _systems;

    public SystemManager(IEnumerable<ISystem> systems, ILogger<SystemManager> logger)
    {
        _logger = logger;
        _systems = systems.ToList();
        _logger.LogInformation("SystemManager initialized with {Count} systems: {Names}",
            _systems.Count,
            string.Join(", ", _systems.Select(s => s.GetType().Name)));
    }

    public Task RunAsync(CancellationToken cancellationToken)
    {
        foreach (var system in _systems)
            system.Update();

        return Task.CompletedTask;
    }
}