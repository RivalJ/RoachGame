using UnityEngine;

public class MouseNavTrigger : MonoBehaviour
{
    [SerializeField] PlayerState.PlayerStates target;
    [SerializeField] PlayerStateManager playerStateManager;

    public void OnMouseNavigation()
    {
        playerStateManager?.OnMouseNavigation(target);
    }
}
