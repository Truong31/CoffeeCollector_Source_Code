using UnityEngine;

public class BoxChild : MonoBehaviour
{
    private float raycastDistance = 0.5f;
    [SerializeField] private LayerMask obstacleLayers;
    [SerializeField] private Transform parent;

    public bool CanMoveInXZ(Vector3 targetPos, Vector3 originPos, out bool canMoveX, out bool canMoveZ)
    {
        canMoveX = true;
        canMoveZ = true;

        Vector3 direction = targetPos - originPos;
        if (Mathf.Abs(direction.x) > 0.01f)
        {
            Vector3 delta = new Vector3(Mathf.Sign(direction.x), 0, 0);
            canMoveX = CanMoveInAllDirection(delta);
        }
        if (Mathf.Abs(direction.z) > 0.01f)
        {
            Vector3 delta = new Vector3(0, 0, Mathf.Sign(direction.z));
            canMoveZ = CanMoveInAllDirection(delta);
        }

        return canMoveX && canMoveZ;
    }

    public bool CanMoveInAllDirection(Vector3 direction)
    {
        Vector3 xOffset = new Vector3(0.45f, 0, 0);
        Vector3 zOffset = new Vector3(0, 0, 0.45f);

        Vector3[] originRaycast = new Vector3[3];

        if (Mathf.Abs(direction.x) > 0)
        {
            originRaycast[0] = transform.position;
            originRaycast[1] = transform.position + zOffset;
            originRaycast[2] = transform.position - zOffset;
        }
        else if (Mathf.Abs(direction.z) > 0)
        {
            originRaycast[0] = transform.position;
            originRaycast[1] = transform.position + xOffset;
            originRaycast[2] = transform.position - xOffset;
        }

        foreach (var origin in originRaycast)
        {
            //Debug.DrawRay(origin, direction * raycastDistance, Color.red, 10f);
            if (Physics.Raycast(origin, direction, out RaycastHit hitInfo, raycastDistance, obstacleLayers))
            {
                if (hitInfo.transform != parent)
                {
                    return false;
                }
            }
        }

        return true;
    }

}
