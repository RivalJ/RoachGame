using System;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using Photon.Pun;
using UnityEngine;

public class MonsterManager : MonoBehaviourPunCallbacks
{
    public static MonsterManager Instance { get; private set; }
    public static event Action<int, string, int> OnPlayerMonsterAggressionUpdated;

    [SerializeField] private List<Monster> monsters = new List<Monster>();
    public IReadOnlyList<Monster> Monsters => monsters;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public Monster GetMonsterFromList(string name)
    {
        foreach (Monster monster in monsters)
        {
            if (monster != null && monster.MonsterName == name)
            {
                return monster;
            }
        }
        return null;
    }

    public int GetMonsterAggression(int playerID, string monsterName)
    {
        string dynamicKey = $"{playerID}_{monsterName}";
        if (PhotonNetwork.CurrentRoom != null &&
            PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue(dynamicKey, out object val))
        {
            return (int)val;
        }
        return 0;
    }

    public void UpdateMonsterAggression(int playerID, string monsterName, int amount)
    {
        if (PhotonNetwork.CurrentRoom == null) return;

        string dynamicKey = $"{playerID}_{monsterName}";
        PhotonNetwork.CurrentRoom.SetCustomProperties(new Hashtable { { dynamicKey, amount } });
    }

    public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
    {
        foreach (var entry in propertiesThatChanged)
        {
            if (entry.Key is string key && entry.Value is int newAmount)
            {
                int underscoreIndex = key.IndexOf('_');
                if (underscoreIndex > 0 &&
                    int.TryParse(key.Substring(0, underscoreIndex), out int playerID))
                {
                    string monsterName = key.Substring(underscoreIndex + 1);
                    OnPlayerMonsterAggressionUpdated?.Invoke(playerID, monsterName, newAmount);
                }
            }
        }
    }
}

