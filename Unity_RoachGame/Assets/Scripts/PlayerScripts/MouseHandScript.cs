using UnityEngine;
using UnityEngine.InputSystem;

public class MouseHandScript : MonoBehaviour
{
    [SerializeField] private Animator mouseHandAnimator;
    [SerializeField] private RectTransform mouseHand;
    private InputSystem_Actions.PlayerActions PlayerControls;


    //FIXME: this will eventually move to a system that listens to a player state machine, this will allow us to easily switch which animation plays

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
        Cursor.visible = false;//FIXME: remove this later, this is something to go on the player script
    }
    private void Update()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        mouseHand.position = mousePos;
    }
    private void OnInteract(InputAction.CallbackContext callback)
    {
        mouseHandAnimator.SetTrigger("Smash");
    }
}
