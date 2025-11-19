using UnityEngine;

public class SnapToTarget : MonoBehaviour
{
    [Header("The name of the snap point object in the Canvas")]
    public string snapPointName = "Snap_Triangle1";

    public float snapDistance = 50f;   // how close to snap (you can change)
    public bool snapped = false;

    private RectTransform rect;        // this piece
    private RectTransform snapPoint;   // target position

    void Awake()
    {
        rect = GetComponent<RectTransform>();

        // find snap point by name in scene
        GameObject sp = GameObject.Find(snapPointName);
        if (sp != null)
        {
            snapPoint = sp.GetComponent<RectTransform>();
        }
        else
        {
            Debug.LogError("SnapToTarget: Cannot find snap point with name: " + snapPointName);
        }
    }

    void Update()
    {
        if (snapped) return;
        if (snapPoint == null) return;

        // use world position of UI elements
        float dist = Vector2.Distance(rect.position, snapPoint.position);

        // only snap if VERY close
        if (dist < snapDistance)
        {
            rect.position = snapPoint.position;
            rect.rotation = snapPoint.rotation;
            snapped = true;
            Debug.Log("SNAPPED: " + gameObject.name + " at distance " + dist);
        }
    }
}
