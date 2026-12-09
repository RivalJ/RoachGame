using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyManager : MonoBehaviourPunCallbacks
{
    /*
     * create an instianted list of room buttons,
     * we'll need a dictionary of the room buttons that is always kept up to date
     * a dictionary will be used so that deleting buttons for closed rooms is easier
     * when the room list updates, create a list of room names that no longer exist within list of existing rooms
     * feed that list to the dictionary to destroy each room that is closed
     */
    [Header("Primary UI")]
    private NetworkManager networkManager;
    [SerializeField] private RectTransform roomListArea;
    [SerializeField] private GameObject roomSelectBtn;
    private Dictionary<string, GameObject> buttonLookup = new Dictionary<string, GameObject>();

    [Header("Create Room UI")]
    [SerializeField] private TMP_InputField roomNameInput;
    [SerializeField] private Button createRoomButton;
    [SerializeField] private byte maxPlayersPerRoom = 4;
    public override void OnEnable()
    {
        base.OnEnable();
        networkManager = NetworkManager.Instance;
        networkManager.OnRoomCacheUpdated += OnRoomCacheUpdate;
    }
    public override void OnDisable()
    {
        base.OnDisable();
        networkManager.OnRoomCacheUpdated -= OnRoomCacheUpdate;
    }
    void Start()
    {

        if(networkManager != null) CreateNewRoomButtons(networkManager.Rooms.CachedRooms.Keys);
        OnRoomCacheUpdate();
    }

    private void OnRoomCacheUpdate()
    {
        IEnumerable<string> roomCacheKeys = networkManager.Rooms.CachedRooms.Keys;//just to make the next line(s) more clear
        ClearDeadRooms(roomCacheKeys);
        CreateNewRoomButtons(roomCacheKeys);

    }

    private void InstantiateRoomButton(string newRoomName)
    {
        GameObject newButton = Instantiate(roomSelectBtn, roomListArea);
        buttonLookup[newRoomName] = newButton;

        if (newButton.TryGetComponent(out RoomSelectBtn btnScript))
        {
            btnScript.Setup(newRoomName);
        }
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
                buttonLookup.Remove(deadRoom);
            }
        }
    }

    public void CreateRoom()
    {
        string roomName = roomNameInput != null ? roomNameInput.text.Trim() : string.Empty;
        if (string.IsNullOrEmpty(roomName) || !PhotonNetwork.InLobby) return;

        if (createRoomButton != null) createRoomButton.interactable = false;

        RoomOptions roomOptions = new RoomOptions
        {
            MaxPlayers = maxPlayersPerRoom,
            IsVisible = true,
            IsOpen = true
        };

        PhotonNetwork.CreateRoom(roomName, roomOptions);


    }

    public override void OnJoinedRoom()
    {
        Debug.Log($"Joined room: {PhotonNetwork.CurrentRoom.Name}");
        if (PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.LoadLevel("RoomScene");
        }
    }
}
