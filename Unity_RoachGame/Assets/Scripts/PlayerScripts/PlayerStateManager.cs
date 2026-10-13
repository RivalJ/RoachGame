using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerStateManager : MonoBehaviour
{
    private IPlayerState currentState;
    public IPlayerState PlayerState { get { return currentState; } }
    [SerializeField] private Animator playerAnimator;
    public enum States
    {
        LookingDesk,
        LookingLeft,
        LookingForward,
        PhoneOpen
    }
    public void OnMouseNavigation(States target)
    {
        playerAnimator.ResetTrigger("Desk");
        playerAnimator.ResetTrigger("Left");
        playerAnimator.ResetTrigger("Forward");

        switch (target)
        {
            case States.LookingDesk:
                ChangeState(new LookingDesk());
                playerAnimator.SetTrigger("Desk");
                break;
            case States.LookingLeft:
                ChangeState(new LookingLeft());
                playerAnimator.SetTrigger("Left");
                break;
            case States.LookingForward:
                ChangeState(new LookingForward());
                playerAnimator.SetTrigger("Forward");
                break;
            case States.PhoneOpen:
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

    private void ChangeState(IPlayerState newState)
    {
        if (currentState != newState)
        {
            Debug.Log(newState.ToString());
            currentState?.Exit();
            currentState = newState;
            currentState.Enter();
        }
        else return;
    }
}
