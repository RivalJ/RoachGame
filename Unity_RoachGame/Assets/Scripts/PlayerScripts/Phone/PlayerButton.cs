using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerButton : MonoBehaviour
{
    private Button button;
    private PhoneHandler phoneHandler;
    public static Action<int> onPlayerButtonPressed;
    private int playerID;

    [SerializeField] private TextMeshProUGUI playerName;
    [SerializeField] private TextMeshProUGUI playerScore;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        if (button == null) return;

        if (phoneHandler != null)
        {
            button.onClick.RemoveListener(phoneHandler.OpenMonsterMenu);
            button.onClick.AddListener(phoneHandler.OpenMonsterMenu);
        }

        button.onClick.RemoveListener(OnPlayerButtonpressed);
        button.onClick.AddListener(OnPlayerButtonpressed);
    }

    private void OnDisable()
    {
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
        }
    }

    public void Setup(PhoneHandler phoneHandler, string playername = "default", int playerScore = 0, int playerID = 0)
    {
        this.phoneHandler = phoneHandler;
        this.playerID = playerID;
        this.playerName.text = playername;
        this.playerScore.text = playerScore.ToString();

        if (button != null && phoneHandler != null)
        {
            button.onClick.RemoveListener(phoneHandler.OpenMonsterMenu);
            button.onClick.AddListener(phoneHandler.OpenMonsterMenu);
        }
    }

    private void OnPlayerButtonpressed()
    {
        onPlayerButtonPressed?.Invoke(playerID);
    }
}
