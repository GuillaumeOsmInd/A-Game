using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class PatrolState : GuardBaseState
{
    private readonly Dictionary<Vector3, LookSettings> _patrolPoints;
    private int _nextDestPoint;
    private bool _hasLookedAround = false;

    private readonly StateMachine _stateMachine;
    private readonly NavMeshAgent _agent;
    private readonly VisionConeDetector _detector;
    private readonly GuardLookAround _lookAround;

    public PatrolState(Guard guard, Dictionary<Vector3, LookSettings> patrolPoints) : base(guard)
    {
        _stateMachine = guard.StateMachine;
        _agent = guard.GetComponent<NavMeshAgent>();
        _detector = guard.GetComponent<VisionConeDetector>();
        _lookAround = guard.GetComponent<GuardLookAround>();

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
            var distanceVectorFromGuardToPoint = Guard.transform.position - patrolPoint.Key;
            if (firstPatrolPoint == null)
            {
                firstPatrolPoint = patrolPoint.Key;
                firstPatrolPointSqrMagnitude = distanceVectorFromGuardToPoint.sqrMagnitude;
                continue;
            }

            cnt++;

            if (distanceVectorFromGuardToPoint.sqrMagnitude < firstPatrolPointSqrMagnitude)
            {
                firstPatrolPoint = patrolPoint.Key;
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

            return;
        }

        if (!_agent.pathPending && _agent.remainingDistance < 0.1f && !_hasLookedAround)
        {
            var pos = _agent.destination;
            pos.y = 0;
            _lookAround.StartLookAround(loops: _patrolPoints[pos].loops, angles: _patrolPoints[pos].angles, pause: _patrolPoints[pos].pause);
            _hasLookedAround = true;
            return;
        }

        if (!_lookAround.IsRunning && _hasLookedAround)
        {
            GotoNextPatrolPoint();
            _hasLookedAround = false;
        }
    }

    public override void ExitState()
    {
        _lookAround.Stop(returnToCenter: false);
    }

    private void GotoNextPatrolPoint()
    {
        if (_patrolPoints.Count == 0)
            return;

        _agent.SetDestination(_patrolPoints.Keys.ElementAt(_nextDestPoint));

        _nextDestPoint = (_nextDestPoint + 1) % _patrolPoints.Count;
    }
}