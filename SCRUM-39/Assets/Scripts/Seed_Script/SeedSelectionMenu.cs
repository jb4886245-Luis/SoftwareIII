using UnityEngine;
using UnityEngine.InputSystem;

public class SeedSelectionMenu : MonoBehaviour
{
    [Header("Panel del menú de semillas")]
    [SerializeField] private GameObject menu;

    private TypeSeed selectedSeed = TypeSeed.Comun;

    PlayerInput playerInput;
    InputAction inventarioAction;

    void Start()
    {
        playerInput      = FindFirstObjectByType<PlayerInput>();
        inventarioAction = playerInput.actions["Inventario"];

        if (menu != null)
            menu.SetActive(false);
    }

    void Update()
    {
        if (inventarioAction.WasPressedThisFrame())
            ToggleMenu();
    }

    public void ToggleMenu()
    {
        if (menu != null)
            menu.SetActive(!menu.activeSelf);
    }

    public void SelectSeed(int seedIndex)
    {
        selectedSeed = (TypeSeed)seedIndex;
        Debug.Log("Semilla seleccionada: " + selectedSeed);

        if (menu != null)
            menu.SetActive(false);
    }

    public TypeSeed GetSelectedSeed()
    {
        return selectedSeed;
    }
}
