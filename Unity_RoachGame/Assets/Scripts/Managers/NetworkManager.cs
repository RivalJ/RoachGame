using Photon.Pun;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Realtime;
using System;
public class NetworkManager : MonoBehaviourPunCallbacks
{
    public static NetworkManager Instance { get; private set; }
    [SerializeField] private Rooms rooms;
    public Rooms Rooms => rooms;
    public event Action OnRoomCacheUpdated;

    private string[] firstNames = {
        "Bob",
        "Aushlegh",
        "Stump",
        "John",
        "Splimbo",
        "Grubly",
        "Gibby",
        "GumTooth"
    };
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
            rooms = Instantiate(rooms);
            PhotonNetwork.AutomaticallySyncScene = true;
        }
    }
    void Start()
    {
        if (!PhotonNetwork.IsConnectedAndReady)
        {
            if (SceneManager.GetActiveScene().name != "MainMenu")
            {
                SceneManager.LoadScene("MainMenu");
            }

            if (string.IsNullOrEmpty(PhotonNetwork.NickName))
            {
                PhotonNetwork.NickName = GetRandomNickName();
            }

            PhotonNetwork.ConnectUsingSettings();
        }
    }
    public override void OnJoinedLobby()
    {
        SceneManager.LoadScene("LobbySelect");
    }

    public void JoinLobby()
    {
        rooms.ClearCache();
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
                rooms.CacheRoom(roomInfo.Name, new Rooms.CachedRoom(roomInfo.PlayerCount));
            }
        }
        OnRoomCacheUpdated?.Invoke();
    }
    private string GetRandomNickName()
    {
        string firstName = firstNames[UnityEngine.Random.Range(0, firstNames.Length)];
        char lastInitial = (char)UnityEngine.Random.Range('A', 'Z' + 1);

        return $"{firstName} {lastInitial}.";
    }
}
