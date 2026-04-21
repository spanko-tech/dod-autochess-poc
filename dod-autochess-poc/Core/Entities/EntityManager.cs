using dod_autochess_poc.Configuration;
using dod_autochess_poc.Core.Components;
using Microsoft.Extensions.Configuration;

namespace dod_autochess_poc.Core.Entities;

public class EntityManager
{
    private readonly EngineConfiguration _configuration;
    private readonly ComponentRegistry _componentRegistry;

    private readonly uint[] _generations;
    private readonly Queue<uint> _recycledEntities;
    private readonly List<Entity> _toDelete;
    private uint _nextId;

    public EntityManager(IConfiguration configuration, ComponentRegistry componentRegistry)
    {
        _configuration = configuration.GetSection("EngineConfiguration").Get<EngineConfiguration>();
        _componentRegistry = componentRegistry;
        _generations = new uint[_configuration.MaxEntities];
        _toDelete = new List<Entity>();
        _recycledEntities = new Queue<uint>();
    }
    
    public IEnumerable<Entity> QueryEntities(params Func<Entity, bool>[] filters)
    {
        for (uint i = 0; i < _nextId; i++)
        {
            Entity e = new Entity(i, _generations[i]);
            if(Exists(e) && filters.All(filter => filter(e)))
                yield return e;
        }
    }

    public ref T Get<T>(Entity e) where T : struct, IComponent
    {
        return ref _componentRegistry.Get<T>().Get(e);
    }

    public bool Has<T>(Entity e) where T : struct, IComponent
    {
        return _componentRegistry.Get<T>().Has(e);
    }

    public void Add<T>(Entity e, T c) where T : struct, IComponent
    {
        _componentRegistry.Get<T>().Add(e, c);
    }

    public void Remove<T>(Entity e) where T : struct, IComponent
    {
        _componentRegistry.Get<T>().Remove(e);
    }
    
    public Entity CreateEntity()
    {
        uint entityId = GetNextId();
        return new Entity(entityId, _generations[entityId]);
    }

    public bool Exists(Entity e)
    {
        return _generations[e.Id] == e.Generation;
    }

    public void DeleteEntity(Entity e)
    {
        _toDelete.Add(e);
    }

    public void Flush()
    {
        foreach (var e in _toDelete)
        {
            _componentRegistry.RemoveEntity(e);
            _generations[e.Id]++;
            _recycledEntities.Enqueue(e.Id);
        }
        _toDelete.Clear();
    }
    
    private uint GetNextId()
    {
        if (_recycledEntities.Count > 0)
            return _recycledEntities.Dequeue();
        return _nextId++;
    }
}