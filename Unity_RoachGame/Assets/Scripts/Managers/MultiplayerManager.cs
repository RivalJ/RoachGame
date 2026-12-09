using System;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class MultiplayerManager : MonoBehaviourPunCallbacks
{
    public static MultiplayerManager Instance { get; private set; }

    public event Action OnPlayerListChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (PhotonNetwork.InRoom)
        {
            SetLocalPlayerScore(0);
        }
    }

    public Player[] GetPlayers()
    {
        return PhotonNetwork.PlayerList;
    }

    public void AddScore(int pointsToAdd)
    {
        int currentScore = GetPlayerScore(PhotonNetwork.LocalPlayer);
        SetLocalPlayerScore(currentScore + pointsToAdd);
    }

    public void SetLocalPlayerScore(int newScore)
    {
        Hashtable props = new Hashtable { { "Score", newScore } };
        PhotonNetwork.LocalPlayer.SetCustomProperties(props);
    }

    public int GetPlayerScore(Player player)
    {
        if (player != null && player.CustomProperties.TryGetValue("Score", out object score))
        {
            return (int)score;
        }
        return 0;
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        OnPlayerListChanged?.Invoke();
    }

    public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
    {
        if (changedProps.ContainsKey("Score"))
        {
            OnPlayerListChanged?.Invoke();
        }
    }
}
