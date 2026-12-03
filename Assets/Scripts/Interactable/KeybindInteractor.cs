using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class KeybindInteractor : MonoBehaviour, IKeybindInteractor
{

    [SerializeField] KeyCode key;
    [SerializeField] protected List<MonoBehaviour> targets = new();
    
    public KeyCode Key => key;
    
    private List<IInteractable> reachableInteractablesInTargetList = new();
    private readonly List<IInteractable> activeInteractables = new();
    
    private void OnValidate()
    {
        foreach (var target in targets)
        {
            if (target != null && target is not IInteractable)
                Debug.LogError($"{target.name} isn't an Interactable", this);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(Key))
        {
            foreach (IInteractable interactable in reachableInteractablesInTargetList)
            {
                if (interactable.CanInteract(this) && !activeInteractables.Contains(interactable))
                {
                    interactable.StartInteracting(this);
                    activeInteractables.Add(interactable);
                }
            }
        }

        if (Input.GetKey(Key))
        {
            foreach (IInteractable interactable in activeInteractables)
            {
                interactable.Interact(this);
            }
        }

        if (Input.GetKeyUp(Key))
        {
            foreach (IInteractable interactable in activeInteractables)
            {
                interactable.StopInteracting(this);
            }
            activeInteractables.Clear();
        }
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out IInteractable interactable) 
            && interactable.CanInteract(this)
            && interactable is MonoBehaviour component
            && targets.Contains(component))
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

    private void OnDisable()
    {
        foreach (IInteractable interactable in activeInteractables)
        {
            interactable.StopInteracting(this);
        }
        activeInteractables.Clear();
    }

}