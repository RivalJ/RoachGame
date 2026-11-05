using TMPro;
using UnityEngine;

public class RoomSelectBtn : MonoBehaviour
{
    private string roomName;
    [SerializeField] TextMeshProUGUI roomNameText;
    public void Setup(string _roomName)
    {
        roomName = _roomName;
        if(roomNameText != null ) roomNameText.text = roomName;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
