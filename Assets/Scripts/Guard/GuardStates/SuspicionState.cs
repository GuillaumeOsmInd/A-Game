using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SuspicionState : GuardBaseState
{
    public override int Priority => 1;


    private readonly Queue<Vector3> _inspectionPoints = new Queue<Vector3>();

    // Regard standard à chaque point d'inspection : gauche, droite, puis retour au centre.
    private static readonly LookSettings SuspicionLook = new()
    {
        loops = 1,
        angles = new List<float> { -90f, 90f, 0f },
        pause = 0.5f,
    };

    private bool _atInspectionPoint;
    private bool _hasLookedAround;
    
    private readonly Guard _guard;
    
    private readonly StateMachine _stateMachine;
    private readonly NavMeshAgent _agent;
    private readonly VisionConeDetector _detector;
    private readonly GuardLookAround _lookAround;
    
    public SuspicionState(Guard guard) : base(guard)
    {
        _guard = guard;
        _stateMachine = guard.StateMachine;
        _agent = guard.GetComponent<NavMeshAgent>();
        _detector = guard.GetComponent<VisionConeDetector>();
        _lookAround = guard.GetComponent<GuardLookAround>();
    }

    public override void EnterState()
    {
        _guard.ChangeColor(Color.yellow);
        _atInspectionPoint = false;
        _hasLookedAround = false;

        Vector3 lastSeenPos;
        if (Physics.Raycast(_detector.target.transform.position, _detector.target.transform.forward,
                out RaycastHit hit) && hit.distance < 3f)
        {
            lastSeenPos = hit.point;
        }
        else
        {
            lastSeenPos = _detector.target.transform.position + _detector.target.transform.forward * 3f;
        }
        _inspectionPoints.Enqueue(lastSeenPos);
        
        var origin = lastSeenPos;
        for (var i = 0; i < 4; i++)
        {
            var dir = Quaternion.Euler(0f, 45f + 90f * i, 0f) * _detector.target.transform.forward; //AI Generated
            _inspectionPoints.Enqueue(origin + dir * 3f);
        }
        
        /*for (var i = 0; i < 4; i++)
        {
            var dest = _agent.destination;
            
            var x = ((i & 1) * 2) - 1;
            var z = ((((i >> 1) & 1) * 2) - 1);
            x = z == 1 ? -x : x;
            
            var localInspectionPoint = new Vector3(x, 0, z).normalized * 3;
            dest += localInspectionPoint;
            _inspectionPoints.Enqueue(dest);
        }*/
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
        
        if (_lookAround.IsRunning || _agent.pathPending || _agent.remainingDistance >= 0.5f)
            return;

        if (_atInspectionPoint && !_hasLookedAround)
        {
            _lookAround.StartLookAround(SuspicionLook.angles, SuspicionLook.loops, pause: SuspicionLook.pause);
            _hasLookedAround = true;
            return;
        }

        GotoNextSuspicionPoint();
    }

    public override void ExitState()
    {
        _inspectionPoints.Clear();
        _lookAround.Stop(returnToCenter: false);
    }

    private void GotoNextSuspicionPoint()
    {
        if (_inspectionPoints.TryDequeue(out var inspectionPoint))
        {
            _agent.destination = inspectionPoint;
            _atInspectionPoint = true;
            _hasLookedAround = false;
        }
        else
        {
            _stateMachine.ChangeState(Guard.PatrolState);
        }
    }
}