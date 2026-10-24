using UnityEngine;
using UnityEngine.UI;

public class PlayerButton : MonoBehaviour
{
    private Button button;
    private PhoneHandler phoneHandler;
    private void OnEnable()
    {
        if(button == null) button = GetComponent<Button>();
        if (phoneHandler != null)
        {
            button.onClick.RemoveListener(phoneHandler.OpenMonsterMenu);
            button.onClick.AddListener(phoneHandler.OpenMonsterMenu);
        }
        
    }
    private void OnDisable()
    {
        button.onClick.RemoveAllListeners();
    }
    public void Setup(PhoneHandler phoneHandler)
    {
        this.phoneHandler = phoneHandler;
        if(button != null) button.onClick.AddListener(phoneHandler.OpenMonsterMenu);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
