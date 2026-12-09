using ExitGames.Client.Photon;
using Photon.Pun;
using System;
using UnityEngine;

public class Monster : MonoBehaviourPunCallbacks
{
    public static Action<Monster> onMonsterAggressionUpdate;

    [SerializeField] private string monsterName;
    public string MonsterName => monsterName;

    private int aggression = 0;
    public int Aggression => aggression;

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

    public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
    {
        if (PhotonNetwork.LocalPlayer == null) return;

        string myNetworkKey = $"{PhotonNetwork.LocalPlayer.ActorNumber}_{MonsterName}";

        if (propertiesThatChanged.ContainsKey(myNetworkKey))
        {
            int newAggression = (int)propertiesThatChanged[myNetworkKey];
            UpdateAggression(newAggression);
        }
    }

    private int UpdateAggression(int newAggressionTotal)
    {
        bool wasInactive = aggression <= 0 || currentMasterState == MasterState.Inactive;
        aggression = Mathf.Max(0, newAggressionTotal);

        if (aggression <= 0)
        {
            currentMasterState = MasterState.Inactive;
        }
        else if (wasInactive)
        {
            currentMasterState = MasterState.Active;
            currentActionState = ActionState.Approaching;
            OnMonsterActivated();
        }

        onMonsterAggressionUpdate?.Invoke(this);
        return aggression;
    }

    protected virtual void OnMonsterActivated() { }

    #region StateLogic
    protected virtual void Start()
    {
        currentMasterState = MasterState.Inactive;
    }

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
            case ActionState.Approaching:
                ApproachingUpdate();
                break;
            case ActionState.Attacking:
                AttackingUpdate();
                break;
            case ActionState.Jumpscare:
                JumpscareUpdate();
                break;
            case ActionState.Retreating:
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
    #endregion
}
