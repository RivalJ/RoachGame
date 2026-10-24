using UnityEngine;

public class PhoneButtonEventArgs
{
    public enum PhoneButtonType
    {
        Player,
        Monster
    }
    public PhoneButtonType Type {  get; private set; }
    public int CallerPlayer {  get; private set; }
    public int TargetPlayer {  get; private set; }
    public Monster TargetMonster { get; private set; }
    public PhoneButtonEventArgs(PhoneButtonType _type, int _callerPlayer, int _targetPlayer, Monster _targetMonster)
    {
        Type = _type;
        CallerPlayer = _callerPlayer;
        TargetPlayer = _targetPlayer;
        TargetMonster = _targetMonster;
    }
}
