using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;
using TMPro;
using WebSocketSharp;

public class NameShower : MonoBehaviourPunCallbacks
{
    [SerializeField] private TextMeshProUGUI nameText;

    private void Start()
    {
        if (!PhotonNetwork.NickName.IsNullOrEmpty())
        {
            nameText.text = PhotonNetwork.NickName;
        }
    }
}
