using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerStateManager : MonoBehaviour
{
    private PlayerState currentState;
    public PlayerState PlayerState { get { return currentState; } }
    [SerializeField] private Animator playerAnimator;
    public void OnMouseNavigation(PlayerState.PlayerStates target)
    {
        playerAnimator.ResetTrigger("Desk");
        playerAnimator.ResetTrigger("Left");
        playerAnimator.ResetTrigger("Forward");

        switch (target)
        {
            case PlayerState.PlayerStates.LookingDesk:
                ChangeState(new LookingDesk());
                playerAnimator.SetTrigger("Desk");
                break;
            case PlayerState.PlayerStates.LookingLeft:
                ChangeState(new LookingLeft());
                playerAnimator.SetTrigger("Left");
                break;
            case PlayerState.PlayerStates.LookingForward:
                ChangeState(new LookingForward());
                playerAnimator.SetTrigger("Forward");
                break;
            case PlayerState.PlayerStates.PhoneOpen:
                ChangeState(new PhoneOpen());
                break;
        }
    }

    void Start()
    {
        ChangeState(new LookingDesk());
    }
    
    void Update()
    {
        currentState?.Update();
    }

    private void ChangeState(PlayerState newState)
    {
        if (newState != null)
        {
            if(currentState == null || currentState?.Handle != newState.Handle)
            {
                Debug.Log(newState.ToString());
                currentState?.Exit();
                currentState = newState;
                currentState.Enter();
            }
        }
    }
}
