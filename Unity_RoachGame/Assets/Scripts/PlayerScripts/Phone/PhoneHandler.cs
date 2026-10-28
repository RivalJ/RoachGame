using UnityEngine;
using Photon.Realtime;
using System.Collections.Generic;

public class PhoneHandler : MonoBehaviour
{
    //create multiplayer manager class to handle multiplayer events(no shit)
    //need player photon object and score
    [Header("Player menu objects")]
    [SerializeField] private GameObject playerMenu;
    [SerializeField] private RectTransform playerListArea;

    [Header("Monster menu objects")]
    [SerializeField] private GameObject monsterMenu;
    [SerializeField] private RectTransform monsterListArea;

    [Header("Buttons")]
    [SerializeField] private GameObject playerButton;
    [SerializeField] private GameObject monsterButton;

    [Header("DEBUG")]
    [SerializeField] private List<string> players = new List<string>();

    private MonsterManager monsterManager;

    void Start()
    {
        playerMenu.SetActive(true);
        monsterMenu.SetActive(false);

        foreach (var player in players)
        {
            GameObject gameObject = Instantiate(playerButton, playerListArea, false);
            PlayerButton pb = gameObject.GetComponent<PlayerButton>();
            if (pb != null) pb.Setup(this);
        }

        monsterManager = MonsterManager.Instance;
        if(monsterManager != null)
        {
            foreach(Monster monster in monsterManager.Monsters)
            {
                GameObject gameObject = Instantiate(monsterButton, monsterListArea, false);
                MonsterButton mb = gameObject.GetComponent<MonsterButton>();
                mb.Setup(monster);
            }
        }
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
