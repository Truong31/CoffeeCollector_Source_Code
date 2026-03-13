using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(Rigidbody))]
public class BoxControl : MonoBehaviour
{
    [Header("--------------------Characteristic--------------------")]
    [SerializeField] private float smoothSpeed = 20f;
    [SerializeField] private GameObject outline;
    private float liftHeight = 0.05f;
    private Vector3 mousePositionOffset;
    private Box box;
    private Rigidbody rb;

    [Header("--------------------Mechanics--------------------")]
    [SerializeField] private Ice icing;
    [SerializeField] private LimitDirection limitDirection;
    private bool xLimit = false;
    private bool zLimit = false;

    private bool isDragging = false;
    public bool isFillingSlots = false;
    private Vector3 currentTargetPos;
    private bool firstTouch = false;

    void Awake()
    {
        box = GetComponent<Box>();
        rb = GetComponent<Rigidbody>();
        
        rb.interpolation = RigidbodyInterpolation.Interpolate; 
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        outline.SetActive(false);
    }

    private Vector3 GetMouseWorldPosition()
    {
        return Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }

    void OnMouseDown()
    {
        if (icing != null && icing.gameObject.activeInHierarchy)
        {
            if (!icing.canMoving) return;
        }
        if (isFillingSlots) return;
        PlayerFirstTouch();
        box.StartDragging();

        isDragging = true;
        mousePositionOffset = transform.position - GetMouseWorldPosition();

        currentTargetPos = rb.position;
        currentTargetPos.y = liftHeight;
        
        outline.SetActive(true);
    }

    void OnMouseDrag()
    {
        if (!isDragging || isFillingSlots) return;

        XZLimit();
        
        Vector3 intendPos = GetMouseWorldPosition() + mousePositionOffset;
        intendPos.y = liftHeight;

        bool canMoveX, canMoveZ;
        box.AllChildCanMoveInXZ(intendPos, out canMoveX, out canMoveZ);

        Vector3 nextPos = rb.position;

        if (canMoveX && !xLimit)
            nextPos.x = intendPos.x;
        if (canMoveZ && !zLimit)
            nextPos.z = intendPos.z;
            
        nextPos.y = liftHeight;

        currentTargetPos = nextPos;
    }

    void FixedUpdate()
    {
        if (isDragging)
        {
            Vector3 newPos = Vector3.Lerp(rb.position, currentTargetPos, smoothSpeed * Time.fixedDeltaTime);
            rb.MovePosition(newPos);
        }
    }

    void OnMouseUp()
    {
        if (!isDragging) return;
        isDragging = false;
        box.StopDragging();

        Vector3 snapPosition = rb.position;
        snapPosition.x = Mathf.Round(snapPosition.x);
        snapPosition.z = Mathf.Round(snapPosition.z);
        snapPosition.y = 0;

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.DOMove(snapPosition, 0.1f).OnComplete(() => {
            rb.position = snapPosition;
        });

        outline.SetActive(false);
    }

    void PlayerFirstTouch()
    {
        if (!firstTouch)
        {
            firstTouch = true;
            Observer.Notify("FirstTouch");
        }
    }

    void XZLimit()
    {
        if (limitDirection != null && limitDirection.gameObject.activeInHierarchy)
        {
            if (limitDirection.XLimit()) xLimit = true;
            else if (limitDirection.ZLimit()) zLimit = true;
        }
    }
}