using UnityEngine;

public class ColliderInteractor : MonoBehaviour, IColliderInteractor
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out IInteractable interactable) && interactable.CanInteract(this))
        {
            interactable.StartInteracting(this);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.TryGetComponent(out IInteractable interactable) && interactable.CanInteract(this))
        {
            interactable.Interact(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent(out IInteractable interactable) && interactable.CanInteract(this))
        {
            interactable.StopInteracting(this);
        }
    }
}