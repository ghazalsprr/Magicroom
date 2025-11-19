using UnityEngine;
using UnityEngine.EventSystems;

public class DragRotatePiece : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    private RectTransform rectTransform;
    private bool isSelected = false;
    private SnapToTarget snap;     // reference to snap script

    public float rotationSpeed = 100f;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        snap = GetComponent<SnapToTarget>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // if already snapped, ignore clicks
        if (snap != null && snap.snapped) return;

        isSelected = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isSelected = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // if snapped, do not move
        if (snap != null && snap.snapped) return;

        rectTransform.position = eventData.position;
    }

    private void Update()
    {
        if (!isSelected) return;
        if (snap != null && snap.snapped) return;

        if (Input.GetKey(KeyCode.Q))
        {
            rectTransform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.E))
        {
            rectTransform.Rotate(0f, 0f, -rotationSpeed * Time.deltaTime);
        }
    }
}

