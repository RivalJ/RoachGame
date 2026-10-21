using UnityEngine;
using UnityEngine.UI;

public class DoorMonster : Monster
{
    private float timer = 0f;
    private float arrivalTime = 10f;
    private float retreatTime = 20f;

    [SerializeField] Slider doorSlider;
    private float doorOpenPercentage = 0f;

    protected override void ApproachingUpdate()
    {
        RunStateTimer(arrivalTime, ActionState.Attacking);
    }
    protected override void RetreatingUpdate()
    {
        RunStateTimer(retreatTime, ActionState.Approaching);
    }
    private void RunStateTimer(float targetTime, ActionState targetState)
    {
        timer += Time.deltaTime;
        if(timer >= targetTime)
        {
            timer = 0;
            currentActionState = targetState;
        }
    }
}
