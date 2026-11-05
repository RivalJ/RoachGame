using System.Collections.Generic;
using UnityEngine;
using Photon;

[CreateAssetMenu(fileName = "Rooms", menuName = "Data/RoomCache")]
public class Rooms : ScriptableObject
{
    public struct CachedRoom
    {
        public int playerCount;
        public CachedRoom(int _playerCount)
        {
            playerCount = _playerCount;
        }
    }
    private Dictionary<string, CachedRoom> cachedRooms = new Dictionary<string, CachedRoom>();
    public IReadOnlyDictionary<string, CachedRoom> CachedRooms { get { return cachedRooms; } }
    public void CacheRoom(string roomName, CachedRoom roomInfo)
    {
        cachedRooms[roomName] = roomInfo;
    }
    public void RemoveRoom(string roomName)
    {
        cachedRooms.Remove(roomName);
    }
    public void ClearCache()
    {
        cachedRooms.Clear();
    }
    public bool CheckCacheForRoom(string roomName)
    {
        return cachedRooms.ContainsKey(roomName);
    }
}
