using UnityEngine;
using Photon.Realtime;
using System.Collections.Generic;

public class PhoneHandler : MonoBehaviour
{
    [Header("Player menu objects")]
    [SerializeField] private GameObject playerMenu;
    [SerializeField] private RectTransform playerListArea;

    [Header("Monster menu objects")]
    [SerializeField] private GameObject monsterMenu;
    [SerializeField] private RectTransform monsterListArea;

    [Header("Buttons")]
    [SerializeField] private GameObject playerButton;
    [SerializeField] private GameObject monsterButton;

    [Header("Other")]
    [SerializeField] private MultiplayerManager multiplayerManager;

    private MonsterManager monsterManager;

    private void OnEnable()
    {
        var manager = GetMultiplayerManager();
        if (manager != null)
        {
            manager.OnPlayerListChanged += RefreshPlayerList;
        }

        RefreshPlayerList();
    }

    private void OnDisable()
    {
        var manager = GetMultiplayerManager();
        if (manager != null)
        {
            manager.OnPlayerListChanged -= RefreshPlayerList;
        }
    }

    private void Start()
    {
        playerMenu.SetActive(true);
        monsterMenu.SetActive(false);

        monsterManager = MonsterManager.Instance;
        if (monsterManager != null)
        {
            foreach (Monster monster in monsterManager.Monsters)
            {
                GameObject btnObj = Instantiate(monsterButton, monsterListArea, false);
                MonsterButton mb = btnObj.GetComponent<MonsterButton>();
                if (mb != null) mb.Setup(monster);
            }
        }
    }

    private void RefreshPlayerList()
    {
        foreach (Transform child in playerListArea)
        {
            Destroy(child.gameObject);
        }

        var manager = GetMultiplayerManager();
        if (manager == null) return;

        foreach (Player player in manager.GetPlayers())
        {
            GameObject btnObj = Instantiate(playerButton, playerListArea, false);
            PlayerButton pb = btnObj.GetComponent<PlayerButton>();
            if (pb != null)
            {
                string displayName = string.IsNullOrEmpty(player.NickName)
                    ? $"Player {player.ActorNumber}"
                    : player.NickName;
                int score = manager.GetPlayerScore(player);

                pb.Setup(this, displayName, score, player.ActorNumber);
            }
        }
    }

    private MultiplayerManager GetMultiplayerManager()
    {
        if (multiplayerManager == null)
        {
            multiplayerManager = MultiplayerManager.Instance;
        }
        return multiplayerManager;
    }

    public void OpenMonsterMenu()
    {
        playerMenu.SetActive(false);
        monsterMenu.SetActive(true);
    }

    public void OpenPlayerMenu()
    {
        playerMenu.SetActive(true);
        monsterMenu.SetActive(false);
    }
}
