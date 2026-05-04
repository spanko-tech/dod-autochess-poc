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

    private readonly List<Action> _toCreate = new();
    private readonly List<Action> _toAdd = new();
    private readonly List<Action> _toRemove = new();
    private readonly List<Entity> _toDelete = new();

    private uint _nextId;

    public EntityManager(IConfiguration configuration, ComponentRegistry componentRegistry)
    {
        _configuration = configuration.GetSection("EngineConfiguration").Get<EngineConfiguration>();
        _componentRegistry = componentRegistry;
        _generations = new uint[_configuration.MaxEntities];
        _recycledEntities = new Queue<uint>();
    }

    public IEnumerable<Entity> QueryEntities(params Func<Entity, bool>[] filters)
    {
        for (uint i = 0; i < _nextId; i++)
        {
            Entity e = new Entity(i, _generations[i]);
            if (Exists(e) && filters.All(f => f(e)))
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

    public bool Exists(Entity e)
    {
        return _generations[e.Id] == e.Generation;
    }


    public void CreateEntity(Action<Entity> onCreate)
    {
        _toCreate.Add(() =>
        {
            var e = CreateImmediate();
            onCreate(e);
        });
    }

    public void Add<T>(Entity e, T c) where T : struct, IComponent
    {
        _toAdd.Add(() => _componentRegistry.Get<T>().Add(e, c));
    }

    public void Remove<T>(Entity e) where T : struct, IComponent
    {
        _toRemove.Add(() => _componentRegistry.Get<T>().Remove(e));
    }

    public void DeleteEntity(Entity e)
    {
        _toDelete.Add(e);
    }


    public void Update()
    {
        foreach (var action in _toCreate) action();
        _toCreate.Clear();

        foreach (var action in _toAdd) action();
        _toAdd.Clear();

        foreach (var action in _toRemove) action();
        _toRemove.Clear();

        foreach (var e in _toDelete)
        {
            _componentRegistry.RemoveEntity(e);
            _generations[e.Id]++;
            _recycledEntities.Enqueue(e.Id);
        }
        _toDelete.Clear();
    }

    private Entity CreateImmediate()
    {
        uint id = GetNextId();
        return new Entity(id, _generations[id]);
    }

    private uint GetNextId()
    {
        if (_recycledEntities.Count > 0)
            return _recycledEntities.Dequeue();
        return _nextId++;
    }
}