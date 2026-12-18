using UnityEngine;

public class FlipRaycaster : MonoBehaviour
{
    [Header("Raycast Settings")]
    [SerializeField] private Camera gameplayCamera;
    [SerializeField] private LayerMask raycastLayers = ~0;
    [SerializeField, Min(1f)] private float maxDistance = 100f;

    [Header("Tags")]
    private string tableTag = "Table";
    private string targetTag = "TargetObject";

    public DataContainer GameData;
    public bool TryGetLandingPosition(Vector2 screenPosition, out RaycastHit hit)
    {
        hit = default;
        if (GameData.Phase != DataContainer.GamePhase.Playing)
            return false;

        Ray ray = gameplayCamera.ScreenPointToRay(screenPosition);
        if (!Physics.Raycast(ray, out hit, maxDistance, raycastLayers, QueryTriggerInteraction.Ignore))
            return false;

        return hit.collider.CompareTag(tableTag) || hit.collider.CompareTag(targetTag);
    }

    public bool IsTarget(Collider surface) => surface.CompareTag(targetTag);
}
