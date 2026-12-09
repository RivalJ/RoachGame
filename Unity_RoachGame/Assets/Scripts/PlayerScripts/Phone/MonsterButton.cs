using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MonsterButton : MonoBehaviour
{
    private int activePlayerID;
    private Monster targetMonster;
    private MonsterManager monsterManager;
    private Button button;

    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;

    private void Awake()
    {
        button = GetComponent<Button>();
        monsterManager = MonsterManager.Instance;
    }

    public void Setup(Monster monster)
    {
        targetMonster = monster;
        if (nameText != null) nameText.text = targetMonster.MonsterName;
        UpdateDisplayText(0);
    }

    private void OnEnable()
    {
        PlayerButton.onPlayerButtonPressed += OnPlayerButtonPressed;
        MonsterManager.OnPlayerMonsterAggressionUpdated += OnRoomAggressionUpdated;

        if (button != null)
        {
            button.onClick.RemoveListener(OnMonsterButtonPressed);
            button.onClick.AddListener(OnMonsterButtonPressed);
        }
    }

    private void OnDisable()
    {
        PlayerButton.onPlayerButtonPressed -= OnPlayerButtonPressed;
        MonsterManager.OnPlayerMonsterAggressionUpdated -= OnRoomAggressionUpdated;

        if (button != null)
        {
            button.onClick.RemoveListener(OnMonsterButtonPressed);
        }
    }

    private void OnPlayerButtonPressed(int playerID)
    {
        activePlayerID = playerID;

        if (monsterManager == null) monsterManager = MonsterManager.Instance;
        if (monsterManager != null && targetMonster != null)
        {
            int current = monsterManager.GetMonsterAggression(activePlayerID, targetMonster.MonsterName);
            UpdateDisplayText(current);
        }
    }

    private void OnMonsterButtonPressed()
    {
        if (monsterManager == null) monsterManager = MonsterManager.Instance;
        if (monsterManager == null || targetMonster == null)
        {
            Debug.LogWarning("[MonsterButton] Missing MonsterManager or targetMonster.");
            return;
        }

        if (!PhotonNetwork.InRoom)
        {
            Debug.LogWarning("[MonsterButton] Not in a Photon room! CustomProperties will not update.");
            return;
        }

        if (activePlayerID <= 0)
        {
            Debug.LogWarning("[MonsterButton] activePlayerID is 0 — PlayerButton did not pass a valid ActorNumber.");
            return;
        }

        int current = monsterManager.GetMonsterAggression(activePlayerID, targetMonster.MonsterName);
        int nextValue = (PhotonNetwork.LocalPlayer.ActorNumber == activePlayerID)
            ? Mathf.Max(0, current - 1)
            : (current <= 0 ? 1 : current + 1);

        Debug.Log($"[MonsterButton] Updating {activePlayerID}_{targetMonster.MonsterName}: {current} -> {nextValue}");
        monsterManager.UpdateMonsterAggression(activePlayerID, targetMonster.MonsterName, nextValue);
    }

    private void OnRoomAggressionUpdated(int playerID, string monsterName, int newAggression)
    {
        if (targetMonster != null && playerID == activePlayerID && monsterName == targetMonster.MonsterName)
        {
            UpdateDisplayText(newAggression);
        }
    }

    private void UpdateDisplayText(int aggression)
    {
        if (descriptionText == null) return;
        descriptionText.text = aggression <= 0 ? "OFF" : aggression.ToString();
    }
}
