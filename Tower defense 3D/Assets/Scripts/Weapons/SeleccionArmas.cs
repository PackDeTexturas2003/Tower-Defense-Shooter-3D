using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SeleccionArmas : MonoBehaviour
{
    [System.Serializable]
    public class OpcionArma
    {
        public string nombre;
        public int precio;
        public Button boton;

        [HideInInspector]
        public Weapon arma;
    }

    [Header("Armas disponibles")]
    [SerializeField] private OpcionArma[] opcionesArmas;

    [Header("Referencias")]
    [SerializeField] private Transform weaponHolder;
    [SerializeField] private WeaponManager weaponManager;
    [SerializeField] private GamePhaseManager gamePhaseManager;
    [SerializeField] private GameObject panelSeleccionArmas;

    [Header("Configuracion")]
    [SerializeField] private int maximoArmas = 2;

    [Header("Dinero")]
    [SerializeField] private DineroJugador dineroJugador;

    [Header("Interfaz")]
    [SerializeField] private TMP_Text textoDineroDisponible;
    [SerializeField] private TMP_Text textoCostoSeleccion;
    [SerializeField] private TMP_Text textoMensaje;

    [Header("Confirmacion")]
    [SerializeField] private Button botonConfirmar;

    private readonly List<OpcionArma> armasSeleccionadas =
        new List<OpcionArma>();

    private int costoSeleccion;
    private bool seleccionConfirmada;

    public bool SeleccionConfirmada => seleccionConfirmada;

    public List<Weapon> ObtenerArmasSeleccionadas()
    {
        List<Weapon> resultado = new List<Weapon>();

        foreach (OpcionArma opcion in armasSeleccionadas)
        {
            if (opcion != null && opcion.arma != null)
                resultado.Add(opcion.arma);
        }

        return resultado;
    }

    private void Awake()
    {
        BuscarArmas();

        if (opcionesArmas != null)
        {
            foreach (OpcionArma opcion in opcionesArmas)
            {
                if (opcion == null || opcion.boton == null)
                    continue;

                OpcionArma opcionActual = opcion;

                opcion.boton.onClick.AddListener(
                    () => AlternarSeleccion(opcionActual)
                );
            }
        }

        if (botonConfirmar != null)
            botonConfirmar.onClick.AddListener(ConfirmarSeleccion);
    }

    private void Start()
    {
        if (panelSeleccionArmas == null)
            panelSeleccionArmas = gameObject;

        ActualizarInterfaz();
        MostrarMensaje("");
    }

    private void BuscarArmas()
    {
        if (weaponHolder == null)
        {
            Debug.LogError(
                "SeleccionArmas: asigna el objeto WeaponHolder."
            );
            return;
        }

        Weapon[] armasEncontradas =
            weaponHolder.GetComponentsInChildren<Weapon>(true);

        if (opcionesArmas == null)
            return;

        foreach (OpcionArma opcion in opcionesArmas)
        {
            if (opcion == null)
                continue;

            opcion.arma = null;

            foreach (Weapon arma in armasEncontradas)
            {
                if (arma == null)
                    continue;

                string tipo = arma.GetType().Name;

                bool coincide =
                    (opcion.nombre == "Pistola" && tipo == "Pistol") ||
                    (opcion.nombre == "Escopeta" && tipo == "Shotgun") ||
                    (opcion.nombre == "SMG" && tipo == "SMG") ||
                    (opcion.nombre == "Rifle" && tipo == "BurstRifle") ||
                    (opcion.nombre == "Sniper" && tipo == "BoltRifle") ||
                    (opcion.nombre == "RPG" && tipo == "RPG");

                if (coincide)
                {
                    opcion.arma = arma;

                    Debug.Log(
                        "SeleccionArmas: " + opcion.nombre +
                        " conectada con " + tipo
                    );

                    break;
                }
            }

            if (opcion.arma == null)
            {
                Debug.LogError(
                    "SeleccionArmas: no se encontro el arma " +
                    opcion.nombre + "."
                );
            }
        }
    }

    private bool EstaDesbloqueada(OpcionArma opcion)
    {
        if (opcion == null)
            return false;

        if (SaveManager.Instance == null)
            return opcion.precio <= 0;

        return SaveManager.Instance.EstaDesbloqueada(opcion.nombre);
    }

    private int ObtenerPrecio(OpcionArma opcion)
    {
        if (EstaDesbloqueada(opcion))
            return 0;

        return Mathf.Max(0, opcion.precio);
    }

    private void AlternarSeleccion(OpcionArma opcion)
    {
        if (seleccionConfirmada || opcion == null)
            return;

        if (armasSeleccionadas.Contains(opcion))
        {
            armasSeleccionadas.Remove(opcion);
        }
        else
        {
            if (armasSeleccionadas.Count >= maximoArmas)
            {
                MostrarMensaje(
                    "Solo puedes seleccionar " +
                    maximoArmas + " armas."
                );
                return;
            }

            if (opcion.arma == null)
            {
                MostrarMensaje(
                    "No se encontro el componente de " +
                    opcion.nombre + "."
                );
                return;
            }

            int precioArma = ObtenerPrecio(opcion);

            int dineroDisponible = dineroJugador != null
                ? dineroJugador.ObtenerDinero()
                : 0;

            if (costoSeleccion + precioArma > dineroDisponible)
            {
                MostrarMensaje("No tienes suficiente dinero.");
                return;
            }

            armasSeleccionadas.Add(opcion);
        }

        CalcularCosto();
        ActualizarInterfaz();
        MostrarMensaje("");
    }

    private void CalcularCosto()
    {
        costoSeleccion = 0;

        foreach (OpcionArma opcion in armasSeleccionadas)
        {
            if (opcion != null)
                costoSeleccion += ObtenerPrecio(opcion);
        }
    }

    private string ObtenerNombreVisible(string nombreInterno)
    {
        switch (nombreInterno)
        {
            case "Pistola":
                return "Soplete";

            case "Escopeta":
                return "Rodillo";

            case "SMG":
                return "Espátula";

            case "Rifle":
                return "Sartén";

            case "Sniper":
                return "Cucharón";

            default:
                return nombreInterno;
        }
    }

    private void ActualizarInterfaz()
    {
        int dineroDisponible = dineroJugador != null
            ? dineroJugador.ObtenerDinero()
            : 0;

        if (textoDineroDisponible != null)
        {
            textoDineroDisponible.text =
                "Dinero disponible: $" + dineroDisponible;
        }

        if (textoCostoSeleccion != null)
        {
            textoCostoSeleccion.text =
                "Costo de armas: $" + costoSeleccion;
        }

        if (opcionesArmas != null)
        {
            foreach (OpcionArma opcion in opcionesArmas)
            {
                if (opcion == null || opcion.boton == null)
                    continue;

                TMP_Text textoBoton =
                    opcion.boton.GetComponentInChildren<TMP_Text>();

                bool seleccionada =
                    armasSeleccionadas.Contains(opcion);

                bool desbloqueada =
                    EstaDesbloqueada(opcion);

                if (textoBoton != null)
                {
                    // Nombre visible para la interfaz.
                    // Se conservan los nombres internos originales para
                    // no afectar las compras, desbloqueos ni la búsqueda.
                    string nombreVisible = ObtenerNombreVisible(opcion.nombre);

                    if (seleccionada)
                    {
                        // Si se selecciona un arma ya comprada, indicar selección.
                        // Si todavía no está desbloqueada, indicar compra.
                        textoBoton.text = desbloqueada
                            ? "SELECCIONANDO " + nombreVisible
                            : "COMPRANDO " + nombreVisible;
                    }
                    else if (desbloqueada)
                    {
                        // Las armas compradas muestran solamente su nombre.
                        textoBoton.text = nombreVisible;
                    }
                    else
                    {
                        // Las armas no compradas muestran su precio.
                        textoBoton.text =
                            nombreVisible +
                            " - $" +
                            Mathf.Max(0, opcion.precio);
                    }
                }

                opcion.boton.interactable = !seleccionConfirmada;
            }
        }

        if (botonConfirmar != null)
        {
            botonConfirmar.interactable = !seleccionConfirmada;
        }
    }

    private void ConfirmarSeleccion()
    {
        if (seleccionConfirmada)
            return;

        // No permitir confirmar mientras el tutorial inicial esta activo.
        if (gamePhaseManager != null && gamePhaseManager.TutorialEnCurso)
        {
            MostrarMensaje("Primero completa el tutorial.");
            return;
        }

        if (armasSeleccionadas.Count == 0)
        {
            MostrarMensaje(
                "Selecciona al menos un arma para continuar."
            );
            return;
        }

        if (dineroJugador == null)
        {
            MostrarMensaje(
                "Falta asignar DineroJugador en el Inspector."
            );
            return;
        }

        if (weaponManager == null)
        {
            MostrarMensaje(
                "Falta asignar WeaponManager en el Inspector."
            );
            return;
        }

        if (gamePhaseManager == null)
        {
            MostrarMensaje(
                "Falta asignar GamePhaseManager en el Inspector."
            );
            return;
        }

        if (SaveManager.Instance == null)
        {
            MostrarMensaje(
                "No se encontro el SaveManager."
            );
            return;
        }

        CalcularCosto();

        if (!dineroJugador.TieneDinero(costoSeleccion))
        {
            MostrarMensaje("No tienes suficiente dinero.");
            return;
        }

        List<Weapon> seleccionadas = ObtenerArmasSeleccionadas();

        if (seleccionadas.Count == 0)
        {
            MostrarMensaje(
                "Selecciona al menos un arma para continuar."
            );
            return;
        }

        // Configurar las armas seleccionadas.
        weaponManager.ConfigurarArmasSeleccionadas(seleccionadas);

        // Cobrar las armas seleccionadas.
        if (!dineroJugador.GastarDinero(costoSeleccion))
        {
            MostrarMensaje("No se pudo realizar el pago.");
            return;
        }

        // Actualizar desbloqueos solo en memoria.
        // El progreso se guarda al ganar el nivel.
        foreach (OpcionArma opcion in armasSeleccionadas)
        {
            if (opcion != null)
            {
                SaveManager.Instance.DesbloquearArma(opcion.nombre);
            }
        }

        seleccionConfirmada = true;
        ActualizarInterfaz();

        MostrarMensaje(
            "Armas confirmadas. Dinero restante: $" +
            dineroJugador.ObtenerDinero()
        );

        Debug.Log(
            "Seleccion confirmada. Armas: " +
            seleccionadas.Count +
            ". Costo: $" + costoSeleccion +
            ". Dinero restante: $" +
            dineroJugador.ObtenerDinero()
        );

        if (panelSeleccionArmas != null)
            panelSeleccionArmas.SetActive(false);

        gamePhaseManager.ConfirmarSeleccionArmas();
    }

    private void MostrarMensaje(string mensaje)
    {
        if (textoMensaje != null)
            textoMensaje.text = mensaje;
    }
}