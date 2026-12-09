using System.Collections.Generic;
using UnityEngine;

public class ObjectActiveOnState : MonoBehaviour
{
    [SerializeField] List<PlayerState.PlayerStates> visibleOn = new List<PlayerState.PlayerStates>();
    [SerializeField] PlayerStateManager playerstateManager;
    [SerializeField] GameObject objectToDisable;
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
            foreach (PlayerState.PlayerStates handle in visibleOn)
            {
                if (playerstateManager.PlayerState?.Handle == handle)
                {
                    objectToDisable.SetActive(true);
                    return;
                }
            }
            objectToDisable.SetActive(false);
        }
    }
}
