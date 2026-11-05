using Photon.Pun;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Realtime;
public class NetworkManager : MonoBehaviourPunCallbacks
{
    public static NetworkManager Instance { get; private set; }
    [SerializeField] private Rooms rooms;
    public Rooms Rooms => rooms;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    void Start()
    {
        if (!PhotonNetwork.IsConnectedAndReady) SceneManager.LoadScene("MainMenu");
        PhotonNetwork.ConnectUsingSettings();
    }
    public override void OnJoinedLobby()
    {
        SceneManager.LoadScene("LobbySelect");
    }

    public void JoinLobby()
    {
        PhotonNetwork.JoinLobby();
    }

    public void JoinRoom(string roomName)
    {
        PhotonNetwork.JoinRoom(roomName);
    }
    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        base.OnRoomListUpdate(roomList);
        StringBuilder stringBuilder = new StringBuilder();

        foreach (RoomInfo roomInfo in roomList)
        {
            if (roomInfo.RemovedFromList)
            {
                rooms.RemoveRoom(roomInfo.Name);
            }
            else
            {
                if (roomInfo.PlayerCount > 0)
                {
                    //stringBuilder.AppendLine($"Room name: {roomInfo.Name}   Player Count: {roomInfo.PlayerCount}");
                    rooms.CacheRoom(roomInfo.Name, new Rooms.CachedRoom(roomInfo.PlayerCount));
                }
            }
        }

    }
}
