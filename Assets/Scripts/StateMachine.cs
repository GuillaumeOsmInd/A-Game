using System;

public sealed class StateMachine
{
    public IState CurrentState { get; private set; }

    /// Levé après chaque changement d'état. Paramètres : état précédent, nouvel état (null après Stop).
    public event Action<IState, IState> StateChanged;

    public void ChangeState(IState next)
    {
        if (next == null)
        {
            return;
        }
        if (ReferenceEquals(CurrentState, next)) return;
        var previous = CurrentState;
        previous?.ExitState();
        CurrentState = next;
        CurrentState.EnterState();
        StateChanged?.Invoke(previous, next);
    }

    public void Tick() => CurrentState?.UpdateState();

    public void Stop()
    {
        var previous = CurrentState;
        if (previous == null) return;

        previous.ExitState();
        CurrentState = null;
        StateChanged?.Invoke(previous, null);
    }
}