using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Threading;

public class DoorMonster : Monster
{
    private float timer = 0f;
    private float aggressionTimer;
    private float arrivalTime = 10f;
    private float retreatTime = 20f;
    private float attackTime = 10f;
    private float aggressionTime = 3f;

    [SerializeField] Slider doorSlider;
    [SerializeField]private float defaultDoorSlideRate = 1f;
    [SerializeField]private float monsterDoorSlideRate = 5f;

    [SerializeField] GameObject monsterOutline;
    [SerializeField] GameObject doorPuppet;
    private float attackDoorOpenAmount = 10f;
    private float currentDoorSlideRate;
    private void OnEnable()
    {
        doorSlider.onValueChanged.AddListener(OnDoorMoved);
    }
    private void OnDisable()
    {
        doorSlider.onValueChanged.RemoveListener(OnDoorMoved);
    }
    protected override void Start()
    {
        base.Start();
        currentDoorSlideRate = defaultDoorSlideRate;
        doorPuppet.SetActive(false);
        monsterOutline.SetActive(false);

        currentMasterState = MasterState.Active;//DEBUG, REMOVE THIS LATER
    }
    protected override void Update()
    {
        base.Update();
        doorSlider.value -= currentDoorSlideRate * Time.deltaTime;
    }
    protected override void ApproachingUpdate()
    {
        currentDoorSlideRate = defaultDoorSlideRate;
        RunStateTimer(arrivalTime, ActionState.Attacking);
    }
    protected override void AttackingUpdate()
    {
        if(!doorPuppet.activeSelf) monsterOutline.SetActive(true);
        currentDoorSlideRate = monsterDoorSlideRate;
        if(doorSlider.value < attackDoorOpenAmount)
        {
            aggressionTimer += Time.deltaTime;
            if(aggressionTimer >= aggressionTime)
            {
                aggressionTimer = 0;
                timer = 0;
                currentActionState = ActionState.Jumpscare;
                return;
            }
        }
        RunStateTimer(attackTime, ActionState.Retreating);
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
        RunStateTimer(retreatTime, ActionState.Approaching);
    }
    private void RunStateTimer(float targetTime, ActionState targetState)
    {
        timer += Time.deltaTime;
        if(timer >= targetTime)
        {
            timer = 0;
            currentActionState = targetState;
            Debug.Log($"changing state {targetState}");
        }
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
