using UnityEngine;
using UnityEngine.InputSystem;

public class PlantSeed : MonoBehaviour
{
    [Header("Inventario")]
    [SerializeField] private ContenedorSeedUI contenedor;

    [Header("UI")]
    [SerializeField] private GameObject panelSowSeed;

    [Header("Prefabs de plantas")]
    [SerializeField] private GameObject plantaComun;
    [SerializeField] private GameObject plantaRed;
    [SerializeField] private GameObject plantaGreen;
    [SerializeField] private GameObject plantaBlue;
    [SerializeField] private GameObject plantaGolden;

    [Header("Control de espacio")]
    [SerializeField] private float radioChequeo = 0.4f;

    private TypeSeed semillaSeleccionada = TypeSeed.Comun;

    private ManaSystem manaSystem;

    void Start()
    {
        manaSystem = FindFirstObjectByType<ManaSystem>();
    }

    void Update()
    {
        if (!panelSowSeed.activeSelf)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Plantar();
        }
    }

    void Plantar()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        Collider2D planta = Physics2D.OverlapCircle(mousePosition, radioChequeo);

        if (planta != null && planta.CompareTag("Plant"))
        {
            Debug.Log("Ya hay una planta aquí");
            return;
        }

        TypeSeed tipo = semillaSeleccionada;

        if (contenedor.ObtenerCantidad(tipo) <= 0)
        {
            Debug.Log("No tienes semillas de tipo " + tipo);
            return;
        }

        int manaCosto = ObtenerCostoMana(tipo);

        if (manaSystem != null)
        {
            if (!manaSystem.SpendMana(manaCosto))
            {
                Debug.Log("No hay suficiente mana");
                return;
            }
        }

        GameObject prefab = ObtenerPrefab(tipo);

        if (prefab != null)
        {
            Instantiate(prefab, mousePosition, Quaternion.identity);
            contenedor.UsarSeed(tipo);

            Debug.Log("Semilla plantada: " + tipo);
        }
    }

    public void SeleccionarSemillaComun() => semillaSeleccionada = TypeSeed.Comun;
    public void SeleccionarSemillaRed() => semillaSeleccionada = TypeSeed.Red;
    public void SeleccionarSemillaGreen() => semillaSeleccionada = TypeSeed.Green;
    public void SeleccionarSemillaBlue() => semillaSeleccionada = TypeSeed.Blue;
    public void SeleccionarSemillaGolden() => semillaSeleccionada = TypeSeed.Golden;

    int ObtenerCostoMana(TypeSeed tipo)
    {
        switch (tipo)
        {
            case TypeSeed.Comun: return 5;
            case TypeSeed.Red: return 8;
            case TypeSeed.Green: return 10;
            case TypeSeed.Blue: return 15;
            case TypeSeed.Golden: return 25;
        }

        return 0;
    }

    GameObject ObtenerPrefab(TypeSeed tipo)
    {
        switch (tipo)
        {
            case TypeSeed.Comun: return plantaComun;
            case TypeSeed.Red: return plantaRed;
            case TypeSeed.Green: return plantaGreen;
            case TypeSeed.Blue: return plantaBlue;
            case TypeSeed.Golden: return plantaGolden;
        }

        return null;
    }
}
