public interface IState
{
    void EnterState();
    void UpdateState();
    void ExitState();
}

public abstract class GuardBaseState : IState
{
    protected readonly Guard Guard;
    protected GuardBaseState(Guard guard) => Guard = guard;
    
    public abstract void EnterState();
    public abstract void UpdateState();
    public abstract void ExitState();
}