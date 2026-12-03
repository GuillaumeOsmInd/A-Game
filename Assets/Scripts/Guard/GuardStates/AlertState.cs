using UnityEngine;
using UnityEngine.AI;

public class AlertState : GuardBaseState
{
    public override int Priority => 2;

    private readonly Guard _guard;
    
    private readonly StateMachine _stateMachine;
    private readonly NavMeshAgent _agent;
    private readonly VisionConeDetector _detector;

    public AlertState(Guard guard) : base(guard)
    {
        _guard = guard;
        _stateMachine = guard.StateMachine;
        _agent = guard.GetComponent<NavMeshAgent>();
        _detector = guard.GetComponent<VisionConeDetector>();
    }

    public override void EnterState()
    {
        _guard.ChangeColor(Color.orange);
    }

    public override void UpdateState()
    {
        if (_detector.IsDetected())
        {
            if (_detector.DetectionTime > 2f)
            {
                _stateMachine.ChangeState(Guard.ShootState);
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
            Guard.transform.rotation = Quaternion.LookRotation(vecToTarget.normalized);
        }
        else
        {
            _stateMachine.ChangeState(Guard.SuspicionState);
        }
    }

    public override void ExitState()
    {
    }
}