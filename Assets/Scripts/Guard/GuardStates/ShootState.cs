using UnityEngine;
using UnityEngine.AI;

public class ShootState : GuardBaseState
{
    private readonly StateMachine _stateMachine;
    private readonly NavMeshAgent _agent;
    private readonly VisionConeDetector _detector;

    public ShootState(Guard guard) : base(guard)
    {
        _stateMachine = guard.StateMachine;
        _agent = guard.GetComponent<NavMeshAgent>();
        _detector = guard.GetComponent<VisionConeDetector>();
    }

    public override void EnterState()
    {
    }

    public override void UpdateState()
    {
        if (!_detector.IsDetected() && !_agent.pathPending && _agent.remainingDistance < 1.5f)
        {
            _stateMachine.ChangeState(Guard.SuspicionState);
            return;
        }

        var vecToTarget = _detector.target.transform.position - Guard.transform.position;
        if (vecToTarget.sqrMagnitude > 5 * 5)
        {
            _agent.destination = Guard.transform.position + (vecToTarget.normalized * 2);
        }
        else if (vecToTarget.sqrMagnitude < 2 * 2)
        {
            _agent.destination = Guard.transform.position - (vecToTarget.normalized * 2);
        }
        else
        {
            Guard.transform.rotation = Quaternion.LookRotation(vecToTarget.normalized);
        }
    }

    public override void ExitState()
    {
    }
}