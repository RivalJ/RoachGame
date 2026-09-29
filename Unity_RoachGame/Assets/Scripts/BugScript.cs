using UnityEngine;

public class BugScript : MonoBehaviour
{
    private enum BugState { 
        Wander,
        TurnAround
    }
    private BugState state = BugState.Wander;
    [SerializeField] private float moveSpeed = 40f;
    [SerializeField] private float turnSpeed = 40f;
    [SerializeField] private float edgeCorrectionMoveSpeedModifyer = 0.1f;
    [SerializeField] private float edgeCorrectionTurnSpeedModifyer = 2f;
    private float turnDirectionModifyer;
    [SerializeField] private Canvas canvas;
    private RectTransform canvasRect;
    private RectTransform rectTransform;
    private int cornersOnTable = 0;
    private bool holdTurnDirection = false;
    private float rotationTimeOffset = 0f;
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
        rectTransform = GetComponent<RectTransform>();
        if (canvas == null || rectTransform == null)
        {//we do this because the bug cannot function at all without a canvas
            Debug.LogWarning("Bug does not have a canvas and will self destruct!");
            Destroy(gameObject);
        }

        Vector3[] corners = new Vector3[4];
        canvasRect = canvas.GetComponent<RectTransform>();
        canvasRect.GetWorldCorners(corners);

        canvasCorners.bottomLeft = corners[0];
        canvasCorners.topLeft = corners[1];
        canvasCorners.topRight = corners[2];
        canvasCorners.bottomRight = corners[3];

        turnDirectionModifyer = Mathf.Sign(Random.Range(-1f, 1f));//get either a 1 or -1
        rotationTimeOffset = Random.Range(0f, 5f);
    }

    // Update is called once per frame
    void Update()
    {
        float offsetTime = Time.time + rotationTimeOffset;
        if (state == BugState.Wander)
        {
            float frontMargin = 100f + 100f*Mathf.Sin(offsetTime);
            if(!TableCheck(frontMargin)) state = BugState.TurnAround;

            rectTransform.Rotate(0f, 0f, turnSpeed * Time.deltaTime * (Mathf.Sin(offsetTime * 5f)) * Mathf.Sin(offsetTime * 34f));
            rectTransform.position += rectTransform.up * moveSpeed * Time.deltaTime;
            holdTurnDirection = false;
        }
        if (state == BugState.TurnAround)
        {
            if (TableCheck(200)) state = BugState.Wander;

            if (!holdTurnDirection)
            {
                if(Random.value < 0.5f) turnDirectionModifyer = turnDirectionModifyer * -1;
            }
            holdTurnDirection = true;

            rectTransform.Rotate(0f, 0f, turnSpeed * edgeCorrectionTurnSpeedModifyer * Time.deltaTime * turnDirectionModifyer);//turn in a random direction until we are back on the table
            //rectTransform.position += rectTransform.up * moveSpeed * edgeCorrectionMoveSpeedModifyer * Time.deltaTime;
        }
    }

    private bool TableCheck(float forwardCornerMargin)
    {
        int validCornerCount = 2;
        cornersOnTable = validCornerCount;
        Vector3[] rectCorners = new Vector3[4];
        rectTransform.GetWorldCorners(rectCorners);
        for (int i = 0; i < 4; i++)
        {
            Vector3 localPoint;
            if (i == 1 || i == 2)
            {
                rectCorners[i] += rectTransform.up*forwardCornerMargin;
                localPoint = canvasRect.InverseTransformPoint(rectCorners[i]);
                if (!canvasRect.rect.Contains(localPoint))
                {
                    cornersOnTable -= 1;
                }
            }
        }
        if (cornersOnTable < validCornerCount)
        {
            return false;
        }
        return true;
    }
}
