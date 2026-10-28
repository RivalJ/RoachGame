using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerButton : MonoBehaviour
{
    private Button button;
    private PhoneHandler phoneHandler;
    public static Action<int> onPlayerButtonPressed;
    private int playerID;
    private void OnEnable()
    {
        if(button == null) button = GetComponent<Button>();
        if (phoneHandler != null)
        {
            button.onClick.RemoveListener(phoneHandler.OpenMonsterMenu);
            button.onClick.AddListener(phoneHandler.OpenMonsterMenu);
        }
        //button.onClick.RemoveListener(OnPlayerButtonpressed); //uncomment this line if we end up accidentally subscribing multiple times
        button.onClick.AddListener(OnPlayerButtonpressed);
        
    }
    private void OnDisable()
    {
        button.onClick.RemoveAllListeners();
    }
    //FIXME: this needs a player ID as an input at some point
    public void Setup(PhoneHandler phoneHandler)
    {
        this.phoneHandler = phoneHandler;
        if(button != null) button.onClick.AddListener(phoneHandler.OpenMonsterMenu);
    }

    private void OnPlayerButtonpressed()
    {
        onPlayerButtonPressed?.Invoke(playerID);
    }
}
