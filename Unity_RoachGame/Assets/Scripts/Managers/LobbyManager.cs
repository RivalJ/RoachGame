using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LobbyManager : MonoBehaviourPunCallbacks
{
    /*
     * create an instianted list of room buttons,
     * we'll need a dictionary of the room buttons that is always kept up to date
     * a dictionary will be used so that deleting buttons for closed rooms is easier
     * when the room list updates, create a list of room names that no longer exist within list of existing rooms
     * feed that list to the dictionary to destroy each room that is closed
     */
    private NetworkManager networkManager;
    [SerializeField] private RectTransform roomListArea;
    [SerializeField] private GameObject roomSelectBtn;
    private Dictionary<string, GameObject> buttonLookup = new Dictionary<string, GameObject>();
    void Start()
    {
        networkManager = NetworkManager.Instance;
        CreateNewRoomButtons(networkManager.Rooms.CachedRooms.Keys);
    }

    
    void Update()
    {
        
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        IEnumerable<string> roomCacheKeys = networkManager.Rooms.CachedRooms.Keys;//just to make the next line(s) more clear
        ClearDeadRooms(roomCacheKeys);
        CreateNewRoomButtons(roomCacheKeys);

    }

    private void InstantiateRoomButton(string newRoomName)
    {
        GameObject newButton = Instantiate(roomSelectBtn, roomListArea);
        buttonLookup[newRoomName] = newButton;
    }

    private void CreateNewRoomButtons(IEnumerable<string> roomCacheKeys)
    {
        List<string> newRooms = new List<string>();
        if (roomCacheKeys.Any()) newRooms = roomCacheKeys.Except(buttonLookup.Keys).ToList();
        else return;

        foreach (string newRoomName in newRooms)
        {
            InstantiateRoomButton(newRoomName);
        }
    }
    private void ClearDeadRooms(IEnumerable<string> roomCacheKeys)
    {
        List<string> deadRooms = buttonLookup.Keys.Except(roomCacheKeys).ToList();
        foreach (string deadRoom in deadRooms)
        {
            if (buttonLookup.ContainsKey(deadRoom))
            {
                Destroy(buttonLookup[deadRoom]);
            }
        }
    }
}
