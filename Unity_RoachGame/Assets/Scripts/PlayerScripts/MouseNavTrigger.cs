using UnityEngine;

public class MouseNavTrigger : MonoBehaviour
{
    [SerializeField] PlayerState.PlayerStates target;
    [SerializeField] PlayerStateManager playerStateManager;

    public void OnMouseNavigation()
    {
        if(playerStateManager.PlayerState  is PhoneOpen && target == PlayerState.PlayerStates.PhoneOpen)
        {
            playerStateManager?.OnMouseNavigation(PlayerState.PlayerStates.LookingDesk);
            return;
        }
        playerStateManager?.OnMouseNavigation(target);
    }
}
