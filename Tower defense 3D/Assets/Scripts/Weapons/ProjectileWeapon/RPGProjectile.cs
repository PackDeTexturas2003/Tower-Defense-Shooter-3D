using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class RPGProjectile : MonoBehaviour
{
    [Header("Visual de explosion")]
    [SerializeField] private GameObject visualExplosion;
    [SerializeField] private float duracionVisualExplosion = 0.5f;

    [Header("Audio")]
    [SerializeField] private SFXManager sfxManager;

    [Header("Tiempo de vida")]
    [SerializeField] private float tiempoMaximo = 10f;

    private float danoExplosion;
    private float radioExplosion;
    private float fuerzaExplosion;

    private bool yaExploto;

    private Collider[] collidersProyectil;
    private readonly System.Collections.Generic.HashSet<EnemyHealth>
        enemigosDanados = new System.Collections.Generic.HashSet<EnemyHealth>();

    // =========================================
    // CONFIGURAR DESDE EL RPG
    // =========================================

    public void Configurar(float dano, float radio, float fuerza)
    {
        danoExplosion = dano;
        radioExplosion = radio;
        fuerzaExplosion = fuerza;
    }

    // =========================================
    // INICIO
    // =========================================

    private void Awake()
    {
        collidersProyectil = GetComponents<Collider>();
    }

    private void Start()
    {
        if (sfxManager == null)
            sfxManager = FindFirstObjectByType<SFXManager>();

        Destroy(gameObject, tiempoMaximo);
    }

    // =========================================
    // COMPROBAR SI ES EL JUGADOR
    // =========================================

    private bool TieneTagPlayer(Transform objeto)
    {
        Transform actual = objeto;

        while (actual != null)
        {
            if (actual.CompareTag("Player"))
                return true;

            actual = actual.parent;
        }

        return false;
    }

    private void IgnorarColisionConJugador(Collider colliderJugador)
    {
        if (colliderJugador == null || collidersProyectil == null)
            return;

        foreach (Collider colliderProyectil in collidersProyectil)
        {
            if (colliderProyectil != null)
            {
                Physics.IgnoreCollision(
                    colliderProyectil,
                    colliderJugador,
                    true
                );
            }
        }
    }

    // =========================================
    // COLISION
    // =========================================

    private void OnCollisionEnter(Collision collision)
    {
        if (yaExploto || collision == null)
            return;

        // El contacto directo con el jugador NO detona el RPG.
        if (TieneTagPlayer(collision.collider.transform))
        {
            IgnorarColisionConJugador(collision.collider);

            Debug.Log(
                "RPG ATRAVESO AL JUGADOR SIN EXPLOTAR: " +
                collision.collider.name
            );

            return;
        }

        Explota();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (yaExploto || other == null)
            return;

        // El Trigger del jugador tampoco detona el RPG.
        if (TieneTagPlayer(other.transform))
        {
            Debug.Log(
                "RPG IGNORO CONTACTO DIRECTO CON PLAYER: " +
                other.name
            );

            return;
        }

        Explota();
    }

    // =========================================
    // EXPLOSION
    // =========================================

    private void Explota()
    {
        if (yaExploto)
            return;

        yaExploto = true;

        // SONIDO
        if (sfxManager != null)
            sfxManager.ReproducirExplosionRPG();

        // VISUAL
        MostrarVisualExplosion();

        // DETECTAR OBJETOS DENTRO DEL RADIO.
        // IMPORTANTE: aqui NO se excluye al jugador.
        Collider[] objetos = Physics.OverlapSphere(
            transform.position,
            radioExplosion
        );

        bool jugadorDanado = false;

        foreach (Collider objeto in objetos)
        {
            if (objeto == null)
                continue;

            // =================================
            // JUGADOR: SI RECIBE DAÑO DE EXPLOSION
            // =================================

            PlayerHealth jugador =
                objeto.GetComponentInParent<PlayerHealth>();

            if (jugador == null)
                jugador = objeto.GetComponent<PlayerHealth>();

            if (jugador != null)
            {
                if (!jugadorDanado)
                {
                    float danoJugador = danoExplosion * 0.5f;

                    jugador.RecibirDanio(danoJugador);
                    jugadorDanado = true;

                    Debug.Log(
                        "RPG DAÑO AL JUGADOR POR EXPLOSION | Daño: " +
                        danoJugador
                    );
                }

                continue;
            }

            // =================================
            // ENEMIGO
            // =================================

            EnemyHealth enemigo =
                objeto.GetComponentInParent<EnemyHealth>();

            if (enemigo == null)
                enemigo = objeto.GetComponent<EnemyHealth>();

            if (enemigo == null || !enemigosDanados.Add(enemigo))
                continue;

            enemigo.RecibirDanio(danoExplosion);

            // =================================
            // EMPUJE
            // =================================

            EnemyController enemyController =
                enemigo.GetComponent<EnemyController>();

            if (enemyController == null)
                enemyController =
                    enemigo.GetComponentInParent<EnemyController>();

            if (enemyController != null)
            {
                Vector3 direccion =
                    enemigo.transform.position - transform.position;

                direccion.y = 0f;

                if (direccion.sqrMagnitude > 0.01f)
                {
                    direccion.Normalize();

                    enemyController.RecibirEmpuje(
                        direccion,
                        fuerzaExplosion
                    );
                }
            }
        }

        Debug.Log(
            "RPG EXPLOTO | Daño enemigos: " +
            danoExplosion +
            " | Daño jugador: " +
            (danoExplosion * 0.5f) +
            " | Radio: " +
            radioExplosion
        );

        Destroy(gameObject);
    }

    // =========================================
    // VISUAL DE EXPLOSION
    // =========================================

    private void MostrarVisualExplosion()
    {
        if (visualExplosion == null)
            return;

        GameObject explosion = Instantiate(
            visualExplosion,
            transform.position,
            Quaternion.identity
        );

        float diametro = radioExplosion * 2f;

        explosion.transform.localScale =
            Vector3.one * diametro;

        Destroy(explosion, duracionVisualExplosion);
    }

    // =========================================
    // GIZMO DEL RADIO
    // =========================================

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position,
            radioExplosion
        );
    }
}
