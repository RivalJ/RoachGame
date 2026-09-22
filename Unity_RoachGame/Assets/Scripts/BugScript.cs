using UnityEngine;

public class BugScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Canvas canvas;
    private struct CanvasCorners
    {
        public Vector3 bottomLeft;
        public Vector3 topLeft;
        public Vector3 topRight;
        public Vector3 bottomRight;
    }
    private CanvasCorners canvasCorners = new CanvasCorners();
    void Start()
    {
        if (canvas == null)
        {//we do this because the bug cannot function at all without a canvas
            Debug.LogWarning("Bug does not have a canvas and will self destruct!");
            Destroy(gameObject);
        }

        Vector3[] corners = new Vector3[4];
        canvas.GetComponent<RectTransform>().GetWorldCorners(corners);

        canvasCorners.bottomLeft = corners[0];
        canvasCorners.topLeft = corners[1];
        canvasCorners.topRight = corners[2];
        canvasCorners.bottomRight = corners[3];
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
