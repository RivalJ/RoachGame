using UnityEngine;

public class Monster : MonoBehaviour
{
    public string MonsterName { get; private set; }
    public enum MasterState
    {
        Active,
        Inactive,
        Paused
    }
    protected MasterState currentMasterState;
    public MasterState CurrentState => currentMasterState;

    public enum ActionState
    {
        Approaching,
        Attacking,
        Jumpscare,
        Retreating
    }
    protected ActionState currentActionState;
    public ActionState CurrentActionState => currentActionState;
    protected virtual void Start()
    {
        currentMasterState = MasterState.Inactive;
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        switch (currentMasterState)
        {
            case MasterState.Active:
                ActiveUpdate(); 
                break;
            case MasterState.Inactive:
                InactiveUpdate(); 
                break;
            case MasterState.Paused:
                PausedUpdate();
                break;
        }
    }
    protected virtual void ActiveUpdate()
    {
        switch (currentActionState)
        {
            case (ActionState.Approaching):
                ApproachingUpdate(); 
                break;
            case (ActionState.Attacking):
                AttackingUpdate();
                break;
            case (ActionState.Jumpscare):
                JumpscareUpdate();
                break;
            case (ActionState.Retreating):
                RetreatingUpdate();
                break;
        }
    }

    protected void RunStateTimer(GameTimer timer, ActionState targetState)
    {
        timer.Tick(Time.deltaTime);
        if (timer.onTimeout)
        {
            currentActionState = targetState;
            Debug.Log($"changing state {targetState}");
        }
    }
    protected void RunStateTimer(GameTimer timer, MasterState targetState)
    {
        timer.Tick(Time.deltaTime);
        if (timer.onTimeout)
        {
            currentMasterState = targetState;
            Debug.Log($"changing master state {targetState}");
        }
    }
    protected virtual void ApproachingUpdate() { }
    protected virtual void AttackingUpdate() { }
    protected virtual void JumpscareUpdate() { }
    protected virtual void RetreatingUpdate() { }
    protected virtual void PausedUpdate() { }
    protected virtual void InactiveUpdate() { }
}
