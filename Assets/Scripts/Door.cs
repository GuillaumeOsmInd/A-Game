using UnityEngine;
using UnityEngine.AI;

public class Door : MonoBehaviour, IInteractable
{
    
    [SerializeField] private NavMeshObstacle navMeshObstacle;
    [SerializeField] private Renderer renderer;
    [SerializeField] private Collider collider;

    private void Start()
    {
        if (navMeshObstacle == null)
            navMeshObstacle = GetComponent<NavMeshObstacle>();
        if (collider == null) 
            collider = GetComponent<Collider>();
        if (renderer == null)
            renderer = GetComponent<Renderer>();
    }

    public bool CanInteract(IInteractor interactor)
    {
        return true;
    }

    public void Interact(IInteractor interactor)
    {
        renderer.enabled = false;
        collider.isTrigger = true;
        navMeshObstacle.enabled = false;
    }

    public void StartInteracting(IInteractor interactor)
    {
    }

    public void StopInteracting(IInteractor interactor)
    {
        renderer.enabled = true;
        collider.isTrigger = false;
        navMeshObstacle.enabled = true;
    }
}
