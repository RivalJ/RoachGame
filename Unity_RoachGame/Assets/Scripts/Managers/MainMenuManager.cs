using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using TMPro;
public class MainMenuManager : MonoBehaviourPunCallbacks
{
    [SerializeField] private Button startButton;
    private NetworkManager networkManager;
    private void Start()
    {
        if(startButton != null)
        {
            startButton.interactable = false;
            var startBtnText = startButton.GetComponentInChildren<TextMeshProUGUI>();
            if (startBtnText != null) startBtnText.text = "Connecting to servers";
        }
        if(NetworkManager.Instance != null) networkManager = NetworkManager.Instance;
        startButton.onClick.AddListener(networkManager.JoinLobby);
    }
    public override void OnDisable()
    {
        base.OnDisable();
        startButton.onClick.RemoveAllListeners();
    }
    public override void OnConnectedToMaster()
    {
        var startBtnText = startButton.GetComponentInChildren<TextMeshProUGUI>();
        if (startBtnText != null) startBtnText.text = "Start";
        startButton.interactable = true;
    }
}
