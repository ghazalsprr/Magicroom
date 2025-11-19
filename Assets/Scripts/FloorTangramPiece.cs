using UnityEngine;

public class FloorTangramPiece : MonoBehaviour
{
    [Tooltip("Name of this piece, e.g. Triangle1")]
    public string pieceId;

    [Tooltip("UI prefab of this piece")]
    public GameObject uiPiecePrefab;

    [Tooltip("Parent transform (Canvas) for UI piece")]
    public Transform uiParent;

    [Tooltip("Seconds player must stay on this piece")]
    public float requiredTime = 5f;

    private float timer = 0f;
    private bool spawned = false;

    private void OnTriggerStay(Collider other)
    {
        if (spawned) return;

        if (other.CompareTag("Player"))
        {
            timer += Time.deltaTime;

            if (timer >= requiredTime)
            {
                SpawnUIPiece();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            timer = 0f;
        }
    }

    private void SpawnUIPiece()
    {
        spawned = true;

        if (uiPiecePrefab != null && uiParent != null)
        {
            GameObject uiPiece = Instantiate(uiPiecePrefab, uiParent);

            RectTransform rt = uiPiece.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchoredPosition = Vector2.zero; // center of canvas
            }
        }
        else
        {
            Debug.LogWarning("FloorTangramPiece: uiPiecePrefab or uiParent not set!");
        }
    }
}

