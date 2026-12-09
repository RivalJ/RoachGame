using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RoomSceneManager : MonoBehaviourPunCallbacks
{
    /*
     * this entire class is recycled and modified from the labs we did, it has some old code that may get reused at some point.
     * However, I'm crunching this shit rn and so we are only using like 1/16th of it to save time.
     */

    [Header("Room UI")]
    [SerializeField] private TextMeshProUGUI roomTitleText;
    [SerializeField] private TextMeshProUGUI playerCountText;
    [SerializeField] private Button startGameBtn;
    [SerializeField] private Button exitRoomBtn;

    private NetworkManager networkManager;
    private Room room;

    public override void OnEnable()
    {
        base.OnEnable();
        networkManager = NetworkManager.Instance;

        if (startGameBtn != null)
        {
            startGameBtn.onClick.AddListener(OnStartGameBtn);
        }
        if (exitRoomBtn != null)
        {
            exitRoomBtn.onClick.AddListener(OnExitRoomBtn);
        }
    }

    public override void OnDisable()
    {
        if (startGameBtn != null)
        {
            startGameBtn.onClick.RemoveListener(OnStartGameBtn);
        }
        if (exitRoomBtn != null)
        {
            exitRoomBtn.onClick.RemoveListener(OnExitRoomBtn);
        }
        base.OnDisable();
    }

    void Start()
    {
        room = PhotonNetwork.CurrentRoom;

        if (room != null)
        {
            if (roomTitleText != null)
            {
                roomTitleText.text = $"Welcome to: {room.Name}";
            }
            UpdatePlayerCountDisplay();
        }
        else
        {
            ReturnToLobby();
            return;
        }

        if (startGameBtn != null)
        {
            startGameBtn.interactable = PhotonNetwork.IsMasterClient;
        }
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        base.OnPlayerEnteredRoom(newPlayer);
        UpdatePlayerCountDisplay();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        base.OnPlayerLeftRoom(otherPlayer);
        UpdatePlayerCountDisplay();
    }

    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        base.OnMasterClientSwitched(newMasterClient);
        if (startGameBtn != null)
        {
            startGameBtn.interactable = PhotonNetwork.IsMasterClient;
        }
    }

    private void UpdatePlayerCountDisplay()
    {
        if (playerCountText != null && PhotonNetwork.CurrentRoom != null)
        {
            playerCountText.text = $"Players: {PhotonNetwork.CurrentRoom.PlayerCount} / {PhotonNetwork.CurrentRoom.MaxPlayers}";
        }
    }

    private void OnExitRoomBtn()
    {
        if (exitRoomBtn != null) exitRoomBtn.interactable = false;
        PhotonNetwork.LeaveRoom();
    }

    public override void OnLeftRoom()
    {
        base.OnLeftRoom();
        ReturnToLobby();
    }

    private void ReturnToLobby()
    {
        if (networkManager != null && PhotonNetwork.IsConnectedAndReady)
        {
            networkManager.JoinLobby();
        }
        else
        {
            SceneManager.LoadScene("LobbySelect");
        }
    }

    private void OnStartGameBtn()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.CurrentRoom.IsOpen = false;
            PhotonNetwork.CurrentRoom.IsVisible = false;
            PhotonNetwork.LoadLevel("Primary");
        }
    }
}
