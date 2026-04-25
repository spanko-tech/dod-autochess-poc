namespace dod_autochess_poc.Core.Entities;

public struct Entity
{
    public readonly uint Id;
    public readonly uint Generation;
    
    public Entity(uint id, uint generation)
    {
        Id = id;
        Generation = generation;
    }
}