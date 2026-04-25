using dod_autochess_poc.UI.Dtos;

namespace dod_autochess_poc.UI;

public class GameStateService
{
    public GameStateDto CurrentState { get; private set; } = new();

    public event Action? OnStateChanged;

    public void Push(GameStateDto state)
    {
        CurrentState = state;
        Console.WriteLine($"Push called, subscribers: {OnStateChanged?.GetInvocationList().Length ?? 0}");
        OnStateChanged?.Invoke();
    }
}