using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class ComponentVisibleOnState : MonoBehaviour
{
    [SerializeField] List<PlayerState.PlayerStates> visibleOn = new List<PlayerState.PlayerStates>();
    [SerializeField] PlayerStateManager playerstateManager;
    [SerializeField] Behaviour componentToDisable;
    void Start()
    {
        checkState();
    }
    void Update()
    {
        checkState();   
    }

    private void checkState()
    {
        if (playerstateManager != null)
        {
            foreach(PlayerState.PlayerStates handle in visibleOn){
                if (playerstateManager.PlayerState?.Handle == handle)
                {
                    componentToDisable.enabled = true;
                    return;
                }
            }
            componentToDisable.enabled = false;
        }
    }
}
