using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MonsterButton : MonoBehaviour
{//FIXME: this only reads the the local monster aggression level, not the corresponding player's 
    private int activePlayerID;
    private Monster targetMonster;
    private MonsterManager monsterManager;
    private Button button;

    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    public void Setup(Monster monster)
    {
        targetMonster = monster;
        if (nameText != null) nameText.text = targetMonster.MonsterName;
        if (descriptionText != null) descriptionText.text = monster.Aggression.ToString();
    }
    private void OnEnable()
    {
        PlayerButton.onPlayerButtonPressed += OnPlayerButtonPressed;
        Monster.onMonsterAggressionUpdate += OnMonsterAggressionUpdate;
        if(monsterManager != null)
        {
            button.onClick.AddListener(OnMonsterButtonPressed);
        }
    }
    private void OnDisable()
    {
        PlayerButton.onPlayerButtonPressed -= OnPlayerButtonPressed;
        Monster.onMonsterAggressionUpdate -= OnMonsterAggressionUpdate;
        button.onClick?.RemoveListener(OnMonsterButtonPressed);
    }
    private void Start()
    {
        if(monsterManager == null) monsterManager = MonsterManager.Instance;
        button = GetComponent<Button>();
    }
    private void OnMonsterButtonPressed()
    {
        int newMonsterAggression = targetMonster.Aggression;
        if (PhotonNetwork.LocalPlayer.ActorNumber == activePlayerID)
        {
            newMonsterAggression -= 1;
        }
        else
        {
            newMonsterAggression += 1;
        }

        monsterManager.UpdateMonsterAggression(
            activePlayerID,
            targetMonster.MonsterName,
            newMonsterAggression
            );

    }
    private void OnPlayerButtonPressed(int playerID)
    {
        activePlayerID = playerID;
    }
    private void OnMonsterAggressionUpdate(Monster monster)
    {
        if(monster.MonsterName ==  targetMonster.MonsterName)
        {
            if(descriptionText != null) descriptionText.text = monster.Aggression.ToString();
        }
    }
}
