public interface IInteractable
{
    
    bool CanInteract(IInteractor interactor);
    
    void Interact(IInteractor interactor);
    void StartInteracting(IInteractor interactor);
    void StopInteracting(IInteractor interactor);
}
