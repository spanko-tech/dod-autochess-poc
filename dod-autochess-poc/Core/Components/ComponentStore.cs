using dod_autochess_poc.Configuration;
using dod_autochess_poc.Core.Entities;
using Microsoft.Extensions.Configuration;

namespace dod_autochess_poc.Core.Components;

public class ComponentStore<T> : IComponentStore where T : struct, IComponent
{
    private readonly EngineConfiguration _configuration;
    
    private readonly T[] _components;
    private readonly bool[] _hasComponent;

    public ComponentStore(IConfiguration configuration)
    {
        _configuration = configuration.GetSection("EngineConfiguration").Get<EngineConfiguration>();
        _components = new T[_configuration.MaxEntities];
        _hasComponent = new bool[_configuration.MaxEntities];
    }

    public ref T Get(Entity e)
    {
        return ref _components[e.Id];
    }

    public bool Has(Entity e)
    {
        return _hasComponent[e.Id];
    }
    
    public void Add(Entity e, T component)
    {
        _components[e.Id] = component;
        _hasComponent[e.Id] = true;
    }
    
    public void Remove(Entity e)
    {
        _hasComponent[e.Id] = false;
    }
}