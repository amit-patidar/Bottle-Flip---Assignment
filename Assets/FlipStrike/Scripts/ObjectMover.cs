using UnityEngine;


public class ObjectMover : MonoBehaviour
{
    [Header("Movement Area")]
    [SerializeField] private BoxCollider tableBounds;
    [Header("Object to be moved")]
    [SerializeField] private GameObject targetObject;

    [Tooltip("Space reserved from each edge, in table-local units.")]
    [SerializeField, Min(0f)] private float edgeMargin = 0.5f;

    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 1f;
    [SerializeField, Min(0.001f)] private float arrivalDistance = 0.05f;

    private Vector3 targetLocalPosition;
    private float localHeight;

    private bool moving;

    private void OnEnable()
    {
        EventManager.RoundStarted += StartMoving;
        EventManager.RoundCompleted += StopMoving;
    }

    private void OnDisable()
    {
        EventManager.RoundStarted -= StartMoving;
        EventManager.RoundCompleted -= StopMoving;
    }

    private void StartMoving() => moving = true;
    private void StopMoving() => moving = false;

    private void Start()
    {
        // Preserve the object's starting height relative to the table.
        localHeight = tableBounds.transform.InverseTransformPoint(targetObject.transform.position).y;

        PickNextDestination();
    }

    private void Update()
    {
        if (!moving)
            return;

        Vector3 targetWorldPosition = tableBounds.transform.TransformPoint(targetLocalPosition);

        targetObject.transform.position = Vector3.MoveTowards(targetObject.transform.position,targetWorldPosition,moveSpeed * Time.deltaTime);

        if (Vector3.Distance(targetObject.transform.position,targetWorldPosition) <= arrivalDistance)
        {
            PickNextDestination();
        }
    }

    private void PickNextDestination()
    {
        Vector3 center = tableBounds.center;
        Vector3 halfSize = tableBounds.size * 0.5f;

        float availableX = Mathf.Max(0f, halfSize.x - edgeMargin);
        float availableZ = Mathf.Max(0f, halfSize.z - edgeMargin);

        targetLocalPosition = new Vector3(center.x + Random.Range(-availableX, availableX),localHeight,center.z + Random.Range(-availableZ, availableZ));
    }
}
