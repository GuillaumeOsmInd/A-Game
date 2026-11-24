using System.Collections.Generic;
using UnityEngine;

public class Guard : MonoBehaviour, IInteractor
{
    
    [SerializeField] private Dictionary<Transform, LookSettings> points = new();

    public StateMachine StateMachine { get; private set; }

    public PatrolState PatrolState { get; private set; }
    public SuspicionState SuspicionState { get; private set; }
    public AlertState AlertState { get; private set; }
    public ShootState ShootState { get; private set; }

    private void Awake()
    {
        StateMachine = new StateMachine();
        var poses = new Dictionary<Vector3, LookSettings>(points.Count);
        foreach (var kv in points)
        {
            poses[kv.Key.position] = kv.Value;
        }

        PatrolState = new PatrolState(this, poses);
        SuspicionState = new SuspicionState(this);
        AlertState = new AlertState(this);
        ShootState = new ShootState(this);
    }

    private void Start() => StateMachine.ChangeState(PatrolState);
    private void Update() => StateMachine.Tick();
    private void OnDisable() => StateMachine.Stop();
}