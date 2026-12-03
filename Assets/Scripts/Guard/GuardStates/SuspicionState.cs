using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SuspicionState : GuardBaseState
{
    public override int Priority => 1;


    private readonly Queue<Vector3> _inspectionPoints = new Queue<Vector3>();
    
    private readonly Guard _guard;
    
    private readonly StateMachine _stateMachine;
    private readonly NavMeshAgent _agent;
    private readonly VisionConeDetector _detector;
    
    public SuspicionState(Guard guard) : base(guard)
    {
        _guard = guard;
        _stateMachine = guard.StateMachine;
        _agent = guard.GetComponent<NavMeshAgent>();
        _detector = guard.GetComponent<VisionConeDetector>();
    }

    public override void EnterState()
    {
        _guard.ChangeColor(Color.yellow);
        for (var i = 0; i < 4; i++)
        {
            var dest = _agent.destination;
            
            var x = ((i & 1) * 2) - 1;
            var z = ((((i >> 1) & 1) * 2) - 1);
            x = z == 1 ? -x : x;
            
            var localInspectionPoint = new Vector3(x, 0, z).normalized * 3;
            dest += localInspectionPoint;
            _inspectionPoints.Enqueue(dest);
        }
    }

    public override void UpdateState()
    {
        if (_detector.IsDetected())
        {
            if (_detector.TargetDistance < 2f)
            {
                _stateMachine.ChangeState(Guard.ShootState);
            }
            else
            {
                _stateMachine.ChangeState(Guard.AlertState);
            }
            return;
        }
        
        if (!_agent.pathPending && _agent.remainingDistance < 0.5f)
            GotoNextSuspicionPoint();
    }

    public override void ExitState()
    {
        _inspectionPoints.Clear();
    }

    private void GotoNextSuspicionPoint()
    {
        if (_inspectionPoints.TryDequeue(out var inspectionPoint))
        {
            _agent.destination = inspectionPoint;
        }
        else
        {
            _stateMachine.ChangeState(Guard.PatrolState);
        }
    }
}