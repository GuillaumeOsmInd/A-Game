using UnityEngine;
using UnityEngine.AI;

public class ShootState : GuardBaseState
{
    public override int Priority => 3;

    private readonly Guard _guard;
    
    private readonly StateMachine _stateMachine;
    private readonly NavMeshAgent _agent;
    private readonly VisionConeDetector _detector;

    private const float FirstShotDelay = 0.3f;
    private const float MaxAimAngle = 15f;
    private float _nextShotTime;

    public ShootState(Guard guard) : base(guard)
    {
        _guard = guard;
        _stateMachine = guard.StateMachine;
        _agent = guard.GetComponent<NavMeshAgent>();
        _detector = guard.GetComponent<VisionConeDetector>();
    }

    public override void EnterState()
    {
        _guard.ChangeColor(Color.red);
        _nextShotTime = Time.time + FirstShotDelay;
    }

    public override void UpdateState()
    {
        var detected = _detector.IsDetected();
        if (!detected && !_agent.pathPending && _agent.remainingDistance < 1.5f)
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

        TryShoot(detected, vecToTarget);
    }

    private void TryShoot(bool detected, Vector3 vecToTarget)
    {
        if (!detected || Time.time < _nextShotTime)
            return;

        var flatToTarget = new Vector3(vecToTarget.x, 0f, vecToTarget.z);
        if (Vector3.Angle(Guard.transform.forward, flatToTarget) > MaxAimAngle)
            return;

        _guard.Shoot(_detector.target.transform.position);
        _nextShotTime = Time.time + _guard.FireInterval;
    }

    public override void ExitState()
    {
    }
}