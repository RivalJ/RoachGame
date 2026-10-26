using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMonsterData
{
    public class MonsterData
    {
        public Monster monster { get; private set; }
        public int aggression { get; private set; }
        public int playerID { get; private set; }
        public MonsterData(Monster _monster)
        {
            monster = _monster;
        }
    }
    private Dictionary<string, MonsterData> monsterDataLookup;
    public IReadOnlyDictionary<string, MonsterData> MonsterDataLookup => monsterDataLookup;

    public PlayerMonsterData(Monster[] monsters)
    {
        monsterDataLookup = new Dictionary<string, MonsterData>();
        foreach (Monster monster in monsters)
        {
            monsterDataLookup[monster.name] = new MonsterData(monster);
        }
    }
    //monster will register an event to keep track of level, when the level changes it passes 
}
