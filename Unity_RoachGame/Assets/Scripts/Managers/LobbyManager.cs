using Photon.Pun;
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
    void Start()
    {
        networkManager = NetworkManager.Instance;
    }

    
    void Update()
    {
        
    }
}
