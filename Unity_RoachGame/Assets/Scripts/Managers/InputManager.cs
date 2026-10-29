using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    private static InputManager instance;
    public static InputManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<InputManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject("!!InputManager!!");
                    instance = go.AddComponent<InputManager>();
                }
            }
            return instance;
        }
    }
    private InputSystem_Actions controls;
    public InputSystem_Actions Controls => controls;
    private void Awake()
    {
        if (instance != null) Destroy(gameObject);
        else instance = this;

        DontDestroyOnLoad(gameObject);

        if (controls == null) controls = new InputSystem_Actions();
    }
    private void OnEnable()
    {
        controls.Enable();
    }
    private void OnDisable()
    {
        controls.Disable();
    }
}
