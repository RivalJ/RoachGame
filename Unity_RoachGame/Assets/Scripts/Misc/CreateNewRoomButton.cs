using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using TMPro;

public class CreateNewRoomButton : MonoBehaviourPunCallbacks
{
    public TMP_InputField roomInputField;

    public void CreateNewRoom()
    {
        if (string.IsNullOrEmpty(roomInputField.text)) return;
        //add room name checking to ensure valid room names

        RoomOptions roomOptions = new RoomOptions();
        roomOptions.MaxPlayers = 0;
        roomOptions.IsVisible = true;
        roomOptions.IsOpen = true;

        PhotonNetwork.CreateRoom(roomInputField.text, roomOptions, TypedLobby.Default);
    }

    public override void OnCreatedRoom()
    {
        Debug.Log("Room successfully created: " + PhotonNetwork.CurrentRoom.Name);
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.LogError("Room creation failed: " + message);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("Joined room: " + PhotonNetwork.CurrentRoom.Name);
    }
}
