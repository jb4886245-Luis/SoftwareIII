using UnityEngine;
using UnityEngine.InputSystem;

public class SeedSelectionMenu : MonoBehaviour
{
    [Header("Panel del menú de semillas")]
    [SerializeField] private GameObject menu;

    private TypeSeed selectedSeed = TypeSeed.Comun;

    void Start()
    {
        // El menú inicia cerrado
        if (menu != null)
        {
            menu.SetActive(false);
        }
    }

    void Update()
    {
        // Abrir o cerrar el menú con Q
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            ToggleMenu();
        }
    }

    public void ToggleMenu()
    {
        if (menu != null)
        {
            menu.SetActive(!menu.activeSelf);
        }
    }

    // Este método lo llaman los botones del menú
    public void SelectSeed(int seedIndex)
    {
        selectedSeed = (TypeSeed)seedIndex;

        Debug.Log("Semilla seleccionada: " + selectedSeed);

        if (menu != null)
        {
            menu.SetActive(false);
        }
    }

    public TypeSeed GetSelectedSeed()
    {
        return selectedSeed;
    }
}