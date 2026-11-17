using UnityEngine;

public sealed class StateMachine
{
    public IState CurrentState { get; private set; }

    public void ChangeState(IState next)
    {
        if (next == null)
        {
            return;
        }
        if (ReferenceEquals(CurrentState, next)) return;
        CurrentState?.ExitState();
        CurrentState = next;
        CurrentState.EnterState();
    }

    public void Tick() => CurrentState?.UpdateState();

    public void Stop()
    {
        CurrentState?.ExitState();
        CurrentState = null;
    }
}