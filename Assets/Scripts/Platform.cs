using UnityEngine;

public class Platform : MonoBehaviour
{

    [SerializeField] private Vector3 movementVector = new Vector3(1f, 0f, 0f);
    [SerializeField] private Vector3 startPos = new Vector3(0f, 0f, 0f);
    [SerializeField] private float distance = 5;
    [SerializeField] private float speed = 1;
    
    
    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        transform.position = startPos + movementVector * (Mathf.PingPong(Time.time * speed, distance)); 
    }
    
    
}
