using UnityEngine;

public class arrow : MonoBehaviour
{
    public Transform target;
    public float arrowSpeed;

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.000001f)
            return;

        // ArrowSub's square tip is at the negative X end of its shaft.
        transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 90f, 0f);
    }
}
