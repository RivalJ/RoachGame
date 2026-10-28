using NUnit.Framework;
using Photon.Pun;
using System.Collections.Generic;
using UnityEngine;

public class MonsterManager : MonoBehaviour
{
    //turn this into a singleton at some point
    public static MonsterManager Instance { get; private set; }
    private void Awake() => Instance = this;

    [SerializeField] private List<Monster> monsters = new List<Monster>();
    public IReadOnlyList<Monster> Monsters => monsters;

    public Monster GetMonsterFromList(string name)
    {//ideally I'd just use a dictionary but this list is so small it doesn't really matter
        foreach(Monster monster in monsters)
        {
            if(monster.MonsterName == name)
            {
                return monster;
            }
        }
        return null;
    }
    public void UpdateMonsterAggression(int playerID, string monsterName, int amount)
    {
        string dynamicKey = $"{playerID}_{monsterName}";
        PhotonNetwork.CurrentRoom.SetCustomProperties(new ExitGames.Client.Photon.Hashtable { { dynamicKey, amount } });
    }
}
