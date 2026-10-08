using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BugMinigameManager : MonoBehaviour
{
    [SerializeField] private Canvas bugTableCanvas;
    [SerializeField] private RectTransform bugTableRectTransform;
    [SerializeField] private Camera mainCamera;
    private InputSystem_Actions.PlayerActions PlayerControls;
    private void Awake()
    {
        PlayerControls = InputManager.Instance.Controls.Player;
    }
    private void OnEnable()
    {
        PlayerControls.Interact.started += OnInteract;
    }
    private void OnDisable()
    {
        PlayerControls.Interact.started -= OnInteract;
    }
    void Start()
    {
        if(mainCamera == null) mainCamera = Camera.main;
        if(bugTableCanvas == null) bugTableCanvas = gameObject.GetComponent<Canvas>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnInteract(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.started)
        {
            if (bugTableRectTransform != null)
            {

                Camera activeCam;
                if (bugTableCanvas.renderMode == RenderMode.ScreenSpaceOverlay) activeCam = null;
                else activeCam = mainCamera;//these 3 lines should allow the code to work in both screenspace and worldspace

                Vector2 tableClickPoint;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    bugTableRectTransform,
                    Mouse.current.position.ReadValue(),
                    activeCam,
                    out tableClickPoint
                );

                /*
                Debug.Log($"Calculated Local Point: {tableClickPoint}");

                // 2. Programmatically create a new UI GameObject for the marker
                GameObject marker = new GameObject("ClickMarker", typeof(RectTransform), typeof(UnityEngine.UI.Image));

                // 3. Set its parent to the table so it scales and moves with your UI space properly
                marker.transform.SetParent(bugTableRectTransform, false);

                // 4. Configure the marker's size and exact position
                RectTransform markerRect = marker.GetComponent<RectTransform>();
                markerRect.anchoredPosition = tableClickPoint;
                markerRect.sizeDelta = new Vector2(25f, 25f); // 25x25 pixels square

                // 5. Turn it red so you can easily see it
                var markerImage = marker.GetComponent<UnityEngine.UI.Image>();
                markerImage.color = Color.red;
                */
            }
        }
    }
}
