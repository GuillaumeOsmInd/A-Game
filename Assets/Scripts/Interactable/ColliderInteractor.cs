using System.Collections.Generic;
using UnityEngine;

public class ColliderInteractor : MonoBehaviour, IColliderInteractor
{
    [SerializeField] protected List<MonoBehaviour> targets = new();
    
    private readonly List<IInteractable> reachableInteractablesInTargetList = new();
    private readonly List<IInteractable> activeInteractables = new();

    private void OnValidate()
    {
        foreach (var target in targets)
        {
            if (target != null && target is not IInteractable)
                Debug.LogError($"{target.name} n'implémente pas IInteractable", this);
        }
    }

    private void Update()
    {
        foreach (IInteractable interactable in reachableInteractablesInTargetList)
        {
            if (!activeInteractables.Contains(interactable) && interactable.CanInteract(this))
            {
                interactable.StartInteracting(this);
                activeInteractables.Add(interactable);
            }
        }

        foreach (IInteractable interactable in activeInteractables)
        {
            interactable.Interact(this);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out IInteractable interactable)
            && IsTarget(interactable)
            && !reachableInteractablesInTargetList.Contains(interactable))
        {
            reachableInteractablesInTargetList.Add(interactable);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent(out IInteractable interactable))
        {
            reachableInteractablesInTargetList.Remove(interactable);
            if (activeInteractables.Remove(interactable))
                interactable.StopInteracting(this);
        }
    }

    private bool IsTarget(IInteractable interactable) =>
        targets.Count == 0 || (interactable is MonoBehaviour component && targets.Contains(component));

    private void OnDisable() => StopAllInteractions();

    private void StopAllInteractions()
    {
        foreach (IInteractable interactable in activeInteractables)
        {
            interactable.StopInteracting(this);
        }
        activeInteractables.Clear();
    }
}
