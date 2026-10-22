using UnityEngine;

[System.Serializable]
public class GameTimer
{
    [SerializeField] private float baseTime = 10f;
    private float currentTimerValue;
    public bool onTimeout { get; private set; }
    public enum TimerType
    {
        Repeating = 0,
        OneFrameTrigger,
        HoldTrigger
    }
    private TimerType timerType;
    public GameTimer(float _baseTime, TimerType _timerType = default)
    {
        baseTime = _baseTime;
        currentTimerValue = baseTime;
        timerType = _timerType;
    }
    public GameTimer(TimerType _timerType = default)
    {
        currentTimerValue = baseTime;
        timerType = _timerType;
    }
    public void Tick(float deltaTime)
    {
        bool shouldTimeoutReset = onTimeout && (timerType == TimerType.Repeating || timerType == TimerType.OneFrameTrigger);
        if (shouldTimeoutReset) onTimeout = false;//turns onTimeout into a one frame tick event
        if (currentTimerValue > 0)
        {
            currentTimerValue -= deltaTime;
            if (currentTimerValue < 0)
            {
                onTimeout = true;
                if (timerType == TimerType.Repeating) currentTimerValue += baseTime;
                else currentTimerValue = 0;
            }
        }
    }
}
