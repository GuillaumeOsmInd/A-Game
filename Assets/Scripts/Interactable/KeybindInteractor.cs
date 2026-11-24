using System;
using System.Collections.Generic;
using UnityEngine;

public class KeybindInteractor : MonoBehaviour, IKeybindInteractor
{

    private List<IKeybindInteractable> reachableInteractables;
    
    public KeybindInteractor()
    {
        reachableInteractables = new List<IKeybindInteractable>();
    }
    
    private void Update()
    {
        foreach (IKeybindInteractable interactable in reachableInteractables)
        {
            if (interactable.CanInteract(this))
            {
                interactable.KeyCode();
            }
        }
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out IKeybindInteractable interactable) && interactable.CanInteract(this))
        {
            reachableInteractables.Add(interactable);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.TryGetComponent(out IKeybindInteractable interactable) && interactable.CanInteract(this))
        {
            interactable.Interact(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        
        if (other.gameObject.TryGetComponent(out IKeybindInteractable interactable) && interactable.CanInteract(this))
        {
            reachableInteractables.Remove(interactable);
        }
    }
}