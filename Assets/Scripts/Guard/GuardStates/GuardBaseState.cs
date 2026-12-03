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

    /// Degré d'"énervement" du garde dans cet état : plus c'est haut, plus il est énervé.
    /// Sert à trouver le garde le plus énervé (Patrol 0, Suspicion 1, Alert 2, Shoot 3).
    public abstract int Priority { get; }

    public abstract void EnterState();
    public abstract void UpdateState();
    public abstract void ExitState();
}