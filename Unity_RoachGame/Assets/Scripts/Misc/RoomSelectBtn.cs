using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoomSelectBtn : MonoBehaviour
{
    private string roomName;
    [SerializeField] TextMeshProUGUI roomNameText;
    private Button button;
    public void Setup(string _roomName)
    {
        roomName = _roomName;
        if(roomNameText != null ) roomNameText.text = roomName;
        button = GetComponent<Button>();
        if(button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(JoinAssignedRoom);
        }
    }

    private void JoinAssignedRoom()
    {
        if (!string.IsNullOrEmpty(roomName))
        {
            if (roomNameText != null) roomNameText.text = "Joining...";
            PhotonNetwork.JoinRoom(roomName);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
