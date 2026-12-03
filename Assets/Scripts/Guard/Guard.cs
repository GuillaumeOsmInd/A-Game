using System;
using System.Collections.Generic;
using UnityEngine;

public class Guard : MonoBehaviour, IInteractor
{
    private static readonly List<Guard> ActiveGuardsList = new();
    public static event Action<Guard> AnyGuardStateChanged;

    public static GuardBaseState MostAlertedState
    {
        get
        {
            GuardBaseState highest = null;
            foreach (var guard in ActiveGuardsList)
            {
                var state = guard.CurrentState;
                if (state != null && (highest == null || state.Priority > highest.Priority))
                    highest = state;
            }
            return highest;
        }
    }

    /**
     * AI Generated
     */
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        ActiveGuardsList.Clear();
        AnyGuardStateChanged = null;
    }

    public event Action<Guard, GuardBaseState> StateChanged;

    private GuardBaseState CurrentState => StateMachine?.CurrentState as GuardBaseState;

    [SerializeField] private Dictionary<Transform, LookSettings> points = new();
    [SerializeField] private Renderer renderer;

    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private float projectileSpeed = 4f;
    [SerializeField] private float fireInterval = 1.2f;

    public float FireInterval => fireInterval;

    public StateMachine StateMachine { get; private set; }

    public PatrolState PatrolState { get; private set; }
    public SuspicionState SuspicionState { get; private set; }
    public AlertState AlertState { get; private set; }
    public ShootState ShootState { get; private set; }
    
    private void Awake()
    {
        if (renderer == null)
            renderer = GetComponent<Renderer>();
        
        StateMachine = new StateMachine();
        StateMachine.StateChanged += OnStateMachineChanged;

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

    private void OnEnable() => ActiveGuardsList.Add(this);

    private void Update() => StateMachine.Tick();

    private void OnDisable()
    {
        ActiveGuardsList.Remove(this);
        StateMachine.Stop();
    }

    private void OnStateMachineChanged(IState previous, IState next)
    {
        StateChanged?.Invoke(this, CurrentState);
        AnyGuardStateChanged?.Invoke(this);
    }

    public void ChangeColor(Color color)
    {
        renderer.material.color = color;
    }

    public void Shoot(Vector3 targetPosition)
    {
        var origin = transform.position + transform.forward * 0.6f;
        var projectile = projectilePrefab != null ? Instantiate(projectilePrefab) : Projectile.CreateDefault();
        projectile.Launch(origin, targetPosition - origin, projectileSpeed, transform);
    }
}