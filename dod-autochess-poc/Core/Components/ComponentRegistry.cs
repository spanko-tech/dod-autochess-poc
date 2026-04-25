using dod_autochess_poc.Core.Entities;

namespace dod_autochess_poc.Core.Components;

public class ComponentRegistry
{
    private readonly Dictionary<Type, IComponentStore> _componentStores = new();

    public void Register(Type componentType, IComponentStore store)
    {
        _componentStores.Add(componentType, store);
    }

    public ComponentStore<T> Get<T>() where T : struct, IComponent
    {
        return (ComponentStore<T>)_componentStores[typeof(T)];
    }
    
    public void RemoveEntity(Entity e)
    {
        foreach (var store in _componentStores.Values)
            store.Remove(e);
    }
}