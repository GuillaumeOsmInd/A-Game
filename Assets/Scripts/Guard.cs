using System.Collections.Generic;
using UnityEngine;

public class Guard : MonoBehaviour
{
    
    [SerializeField] private List<Transform> patrolPoints;
    public StateMachine StateMachine { get; private set; }

    public PatrolState PatrolState { get; private set; }
    public SuspicionState SuspicionState { get; private set; }
    public AlertState AlertState { get; private set; }
    public ShootState ShootState { get; private set; }

    private void Awake()
    {
        StateMachine = new StateMachine();
        PatrolState = new PatrolState(this, patrolPoints);
        SuspicionState = new SuspicionState(this);
        AlertState = new AlertState(this);
        ShootState = new ShootState(this);
    }

    private void Start() => StateMachine.ChangeState(PatrolState);
    private void Update() => StateMachine.Tick();
    private void OnDisable() => StateMachine.Stop();
}