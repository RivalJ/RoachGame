using UnityEngine;

public class MouseNavTrigger : MonoBehaviour
{
    [SerializeField] PlayerStateManager.States target;
    [SerializeField] PlayerStateManager playerStateManager;

    public void OnMouseNavigation()
    {
        playerStateManager?.OnMouseNavigation(target);
    }
}
