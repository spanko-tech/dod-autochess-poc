namespace dod_autochess_poc.UI.Dtos;

public record EntityState(uint Id, int CurrentHP, int MaxHP);

public class GameStateDto
{
    public uint Frame                   { get; set; }
    public List<EntityState> Entities  { get; set; } = new();
}