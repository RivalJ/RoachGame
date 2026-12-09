using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Threading;

public class DoorMonster : Monster
{
    
    [SerializeField] private GameTimer arrivalTimer = new GameTimer(GameTimer.TimerType.Repeating);
    [SerializeField] private GameTimer retreatTimer = new GameTimer(GameTimer.TimerType.Repeating);
    [SerializeField] private GameTimer attackTimer = new GameTimer(GameTimer.TimerType.Repeating);
    [SerializeField] private GameTimer aggressionTimer = new GameTimer(GameTimer.TimerType.Repeating);

    [SerializeField] Slider doorSlider;
    [SerializeField]private float defaultDoorSlideRate = 1f;
    [SerializeField]private float monsterDoorSlideRate = 5f;

    [SerializeField] GameObject monsterOutline;
    [SerializeField] GameObject doorPuppet;
    private float attackDoorOpenAmount = 10f;
    private float currentDoorSlideRate;
    public override void OnEnable()
    {
        base.OnEnable();
        doorSlider.onValueChanged.AddListener(OnDoorMoved);
    }
    public override void OnDisable()
    {
        base.OnDisable();
        doorSlider.onValueChanged.RemoveListener(OnDoorMoved);
    }
    protected override void Start()
    {
        base.Start();
        currentDoorSlideRate = defaultDoorSlideRate;
        doorPuppet.SetActive(false);
        monsterOutline.SetActive(false);

        //currentMasterState = MasterState.Active;//DEBUG, REMOVE THIS LATER
    }
    protected override void Update()
    {
        base.Update();
        doorSlider.value -= currentDoorSlideRate * Time.deltaTime;
    }
    protected override void ApproachingUpdate()
    {
        currentDoorSlideRate = defaultDoorSlideRate;
        RunStateTimer(arrivalTimer, ActionState.Attacking);
    }
    protected override void AttackingUpdate()
    {
        if(!doorPuppet.activeSelf) monsterOutline.SetActive(true);
        currentDoorSlideRate = monsterDoorSlideRate;
        if(doorSlider.value < attackDoorOpenAmount)
        {
            RunStateTimer(aggressionTimer, ActionState.Jumpscare);
            if (aggressionTimer.onTimeout) return;
        }
        RunStateTimer(attackTimer, ActionState.Retreating);
    }
    protected override void JumpscareUpdate()
    {
        base.JumpscareUpdate();//might move jumpscare logic to base class
        Debug.Log("Jumpscare!");
        currentActionState = ActionState.Retreating;
    }
    protected override void RetreatingUpdate()
    {
        doorPuppet.SetActive(false);
        currentDoorSlideRate = defaultDoorSlideRate;
        RunStateTimer(retreatTimer, ActionState.Approaching);
    }

    private void OnDoorMoved(float newValue)
    {
        if(currentActionState == ActionState.Attacking)
        {
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == doorSlider.gameObject)
            {
                if (!doorPuppet.activeSelf)
                {
                    monsterOutline.SetActive(false);
                    doorPuppet.SetActive(true);
                }
            }
        }
    }
}
