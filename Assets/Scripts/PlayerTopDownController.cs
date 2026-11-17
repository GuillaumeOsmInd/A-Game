using System;
using Unity.VisualScripting.InputSystem;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerTopDownController : MonoBehaviour, IInteractor
{
    
    [SerializeField] private float      speed;
    [SerializeField] private Rigidbody  rb;

    private Vector3 _inputVec = Vector3.zero;

    private void Awake()
    {   
        if (rb == null) 
            rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        _inputVec = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
    }

    private void FixedUpdate()
    {
        _inputVec.Normalize();
        rb.MovePosition(rb.position + (Time.fixedDeltaTime * speed * _inputVec));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out IInteractable interactable))
        {
            interactable.StartInteracting(this);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.TryGetComponent(out IInteractable interactable))
        {
            interactable.Interact(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent(out IInteractable interactable))
        {
            interactable.StopInteracting(this);
        }
    }
}
