using dod_autochess_poc.Core.Entities;

namespace dod_autochess_poc.Core.Components;

public interface IComponentStore
{
    void Remove(Entity e);
}