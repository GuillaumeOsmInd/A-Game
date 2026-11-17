using System;
using UnityEngine;

public class VisionConeDetector : MonoBehaviour
{
    
    [SerializeField] private float fov;
    [SerializeField] private float distance;
    [SerializeField] public GameObject target;
    
    private Vector2 _viewDir;

    public float DetectionTime { get; private set; }
    private bool _wasDetected;
    public float TargetDistance { get; private set; }
    
    private void Update()
    {
        var rotation = transform.rotation.eulerAngles.y *  Mathf.Deg2Rad;
        _viewDir = new Vector2((float) Math.Sin(rotation), (float) Math.Cos(rotation));
    }

    public bool IsDetected()
    {
        
        if (_wasDetected)
        {
            DetectionTime += Time.deltaTime;
        }
        else
        {
            DetectionTime = 0f;
        }

        var longRangeDetected = IsDetected(gameObject, target, distance, fov);
        var shortRangeDetected = IsDetected(gameObject, target, distance / 2, fov * 2);
        
        return _wasDetected = longRangeDetected || shortRangeDetected;
    }

    private bool IsDetected(GameObject guard, GameObject target, float distance, float fov)
    {
        if (guard is null)
            return false;

        if (target is null)
            return false;
        
        var vecToTarget = new Vector2(target.transform.position.x - transform.position.x, target.transform.position.z - transform.position.z);
        var rotation = transform.rotation.eulerAngles.y *  Mathf.Deg2Rad;
        var fovRad = fov / 2 *  Mathf.Deg2Rad;
        _viewDir = new Vector2((float) Math.Sin(rotation), (float) Math.Cos(rotation));
        var viewDirAsVec3 =  new Vector3(_viewDir.x, 0, _viewDir .y);
        
        Debug.DrawLine(transform.position, transform.position + viewDirAsVec3 * distance, Color.purple);
        Debug.DrawLine(transform.position, transform.position + (new Vector3((float) Math.Sin(rotation + fovRad), 0, (float) Math.Cos(rotation + fovRad)) * distance), Color.red);
        Debug.DrawLine(transform.position, transform.position + (new Vector3((float) Math.Sin(rotation - fovRad), 0, (float) Math.Cos(rotation - fovRad)) * distance), Color.red);
        
        TargetDistance = vecToTarget.magnitude;
        if (TargetDistance > distance)
            return false;
        
        var cosTheta = Vector2.Dot(vecToTarget, _viewDir) / vecToTarget.magnitude;

        if (cosTheta < Math.Cos(fovRad))
            return false;
        
        vecToTarget.Normalize();
        if (!Physics.Raycast(transform.position, new Vector3(vecToTarget.x, 0, vecToTarget.y), out RaycastHit hit))
            return false;
        
        return hit.collider.gameObject == target;
    }

}
