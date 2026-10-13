using UnityEngine;

public abstract class PlayerState : IPlayerState
{
    public PlayerState(PlayerStates _handle = PlayerStates.None)
    {
        this.handle = _handle;
    }
    public enum PlayerStates
    {
        None,
        LookingDesk,
        LookingLeft,
        LookingForward,
        PhoneOpen
    }
    protected PlayerStates handle;
    public PlayerStates Handle {  get { return handle; } }
    public void Enter()
    {

    }
    public void Exit()
    {

    }
    public void Update()
    {

    }
}
