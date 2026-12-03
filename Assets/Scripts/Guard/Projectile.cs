using UnityEngine;

/**
 * AI Generated
 */
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float lifetime = 10f;

    private Rigidbody _rb;
    private Vector3 _velocity;
    private Transform _owner;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.isKinematic = true;
        _rb.useGravity = false;
        _rb.interpolation = RigidbodyInterpolation.Interpolate;
        GetComponent<Collider>().isTrigger = true;

        gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
    }

    public void Launch(Vector3 origin, Vector3 direction, float speed, Transform owner)
    {
        direction.Normalize();
        _velocity = direction * speed;
        _owner = owner;

        transform.SetPositionAndRotation(origin, Quaternion.LookRotation(direction) * Quaternion.Euler(90f, 0f, 0f));
        _rb.position = origin;
        _rb.rotation = transform.rotation;

        Destroy(gameObject, lifetime);
    }

    private void FixedUpdate()
    {
        _rb.MovePosition(_rb.position + _velocity * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;                                  // zones d'interaction, détecteurs…
        if (_owner != null && other.transform.IsChildOf(_owner)) return; // le tireur lui-même
        if (other.GetComponentInParent<Projectile>() != null) return; // les autres projectiles

        if (other.GetComponentInParent<PlayerController>() != null && GameManager.Instance != null)
            GameManager.Instance.EndGame(win: false);

        Destroy(gameObject);
    }

    public static Projectile CreateDefault()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = "Projectile";
        go.transform.localScale = new Vector3(0.15f, 0.2f, 0.15f);
        go.GetComponent<Renderer>().material.color = Color.red;
        return go.AddComponent<Projectile>();
    }
}
