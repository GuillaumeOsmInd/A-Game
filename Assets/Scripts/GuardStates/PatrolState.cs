using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PatrolState : GuardBaseState
{
    private readonly List<Transform> _patrolPoints;
    private int _nextDestPoint;

    private readonly StateMachine _stateMachine;
    private readonly NavMeshAgent _agent;
    private readonly VisionConeDetector _detector;

    public PatrolState(Guard guard, List<Transform> patrolPoints) : base(guard)
    {
        _stateMachine = guard.StateMachine;
        _agent = guard.GetComponent<NavMeshAgent>();
        _detector = guard.GetComponent<VisionConeDetector>();
        
        _patrolPoints = patrolPoints;

        _agent.autoBraking = false;
    }

    public override void EnterState()
    {
         
        Vector3? firstPatrolPoint = null;
        var firstPatrolPointSqrMagnitude = float.MaxValue;
        int nextPatrolPoint = 0, cnt = 0;
        foreach (var patrolPoint in _patrolPoints)
        {
            var distanceVectorFromGuardToPoint = Guard.transform.position - patrolPoint.transform.position;
            if (firstPatrolPoint == null)
            {
                firstPatrolPoint = patrolPoint.position;
                firstPatrolPointSqrMagnitude = distanceVectorFromGuardToPoint.sqrMagnitude;
                continue;
            }

            cnt++;

            if (distanceVectorFromGuardToPoint.sqrMagnitude < firstPatrolPointSqrMagnitude)
            {
                firstPatrolPoint = patrolPoint.position;
                firstPatrolPointSqrMagnitude = distanceVectorFromGuardToPoint.sqrMagnitude;
                nextPatrolPoint = cnt;
            }
        }

        _nextDestPoint = nextPatrolPoint;
        GotoNextPatrolPoint();
    }

    public override void UpdateState()
    {
        if (_detector.IsDetected())
        {
            if (_detector.TargetDistance < 0.7f)
            {
                _stateMachine.ChangeState(Guard.ShootState);
            }
            else
            {
                _stateMachine.ChangeState(Guard.AlertState);
            }
        }
        
        if (!_agent.pathPending && _agent.remainingDistance < 1.5f)
            GotoNextPatrolPoint();
    } 

    public override void ExitState()
    {
    }

    private void GotoNextPatrolPoint()
    {
        if (_patrolPoints.Count == 0)
            return;

        _agent.SetDestination(_patrolPoints[_nextDestPoint].position);

        _nextDestPoint = (_nextDestPoint + 1) % _patrolPoints.Count;
    }
}