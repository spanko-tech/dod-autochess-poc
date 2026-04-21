using System.Reflection;
using Microsoft.Extensions.Logging;

namespace dod_autochess_poc.Core.Systems;

public class SystemManager
{
    private readonly ILogger<SystemManager> _logger;
        
    private readonly List<List<ISystem>> _executionGroups;
    
    public SystemManager(IEnumerable<ISystem> systems, ILogger<SystemManager> logger)
    {
        _logger = logger;
        _executionGroups = BuildExecutionGroups(systems.ToList());
        
        _logger.LogInformation("System execution groups built with {GroupCount} groups.", _executionGroups.Count);
        foreach (var group in _executionGroups)
            _logger.LogInformation("Group with {SystemCount} systems: {SystemNames}", group.Count, string.Join(", ", group.Select(s => s.GetType().Name)));
    }
    
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        foreach (var group in _executionGroups)
        {
            if (group.Count == 1)
            {
                group[0].Update();
            }
            else
            {
                await Task.WhenAll(group.Select(s => Task.Run(s.Update, cancellationToken)));
            }
        }
    }
    
    private static List<List<ISystem>> BuildExecutionGroups(List<ISystem> systems)
    {
        var groups = new List<List<ISystem>>();
        var scheduled = new HashSet<ISystem>();

        while (scheduled.Count < systems.Count)
        {
            var group = new List<ISystem>();

            foreach (var system in systems)
            {
                if (scheduled.Contains(system) || group.Any(s => CheckConflict(s, system))) 
                    continue;

                group.Add(system);
            }

            foreach (var system in group) 
                scheduled.Add(system);
            groups.Add(group);
        }

        return groups;
    }
    
    private static bool CheckConflict(ISystem a, ISystem b)
    {
        var aWrites = GetWrites(a);
        var bWrites = GetWrites(b);
        var aReads  = GetReads(a);
        var bReads  = GetReads(b);

        return aWrites.Overlaps(bReads) || aWrites.Overlaps(bWrites) || bWrites.Overlaps(aReads);
    }
    
    private static HashSet<Type> GetReads(ISystem s) =>
        s.GetType().GetCustomAttributes<ReadsAttribute>()
            .Select(a => a.ComponentType)
            .ToHashSet();

    private static HashSet<Type> GetWrites(ISystem s) =>
        s.GetType().GetCustomAttributes<WritesAttribute>()
            .Select(a => a.ComponentType)
            .ToHashSet();
}