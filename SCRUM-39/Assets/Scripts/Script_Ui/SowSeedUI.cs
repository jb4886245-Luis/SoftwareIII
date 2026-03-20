using UnityEngine;
using UnityEngine.InputSystem;

public class SowSeedUI : MonoBehaviour
{
    [SerializeField] private GameObject panelSowSeed;

    PlayerInput playerInput;
    InputAction openPlantMenu;

    void Awake()
    {
        playerInput = FindFirstObjectByType<PlayerInput>();
        openPlantMenu = playerInput.actions["Plant"];
    }

    void OnEnable()
    {
        if (openPlantMenu != null)
            openPlantMenu.performed += TogglePanel;
    }

    void OnDisable()
    {
        if (openPlantMenu != null)
            openPlantMenu.performed -= TogglePanel;
    }

    void TogglePanel(InputAction.CallbackContext ctx)
    {
        panelSowSeed.SetActive(!panelSowSeed.activeSelf);
    }
}