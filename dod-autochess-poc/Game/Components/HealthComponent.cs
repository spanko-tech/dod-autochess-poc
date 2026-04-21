using dod_autochess_poc.Core.Components;

namespace dod_autochess_poc.Game;

public struct HealthComponent : IComponent
{
    public int CurrentHealth;
    public int MaxHealth;
    
    public bool IsAlive => CurrentHealth > 0;
    public float Percentage => (float)CurrentHealth / MaxHealth;
}