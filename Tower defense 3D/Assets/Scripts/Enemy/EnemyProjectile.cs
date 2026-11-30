
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class EnemyProjectile : MonoBehaviour
{
    private Vector3 direccion;
    private float velocidad;
    private float dano;
    private float tiempoVida;

    private Rigidbody rb;
    private Collider[] collidersProyectil;
    private bool impacto;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        collidersProyectil = GetComponents<Collider>();

        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    public void Configurar(
        Vector3 nuevaDireccion,
        float nuevaVelocidad,
        float nuevoDano,
        float nuevoTiempoVida)
    {
        direccion = nuevaDireccion.normalized;
        velocidad = nuevaVelocidad;
        dano = nuevoDano;
        tiempoVida = nuevoTiempoVida;

        if (direccion.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(direccion);

        Destroy(gameObject, tiempoVida);
    }

    private void FixedUpdate()
    {
        if (impacto || rb == null)
            return;

        rb.linearVelocity = direccion * velocidad;
    }

    // Buscar el tag en el objeto y sus padres.
    private Transform BuscarObjetivoPorTag(Transform objeto)
    {
        Transform actual = objeto;

        while (actual != null)
        {
            if (actual.CompareTag("Objetivo") ||
                actual.CompareTag("Player"))
            {
                return actual;
            }

            actual = actual.parent;
        }

        return null;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision == null || impacto)
            return;

        ProcesarImpacto(collision.collider);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (impacto || other == null)
            return;

        ProcesarImpacto(other);
    }

    private void ProcesarImpacto(Collider objetivo)
    {
        if (impacto || objetivo == null)
            return;

        // Buscar solamente objetos con los tags permitidos.
        Transform objetivoValido =
            BuscarObjetivoPorTag(objetivo.transform);

        // Ignorar todo lo que no sea Objetivo o Player.
        if (objetivoValido == null)
        {
            // Evitar que las colisiones normales detengan el proyectil.
            if (!objetivo.isTrigger)
            {
                foreach (Collider col in collidersProyectil)
                {
                    if (col != null)
                    {
                        Physics.IgnoreCollision(
                            col,
                            objetivo,
                            true
                        );
                    }
                }
            }

            Debug.Log(
                "PROYECTIL IGNORO: " + objetivo.name +
                " | Layer: " +
                LayerMask.LayerToName(objetivo.gameObject.layer)
            );

            return;
        }

        // Buscar el componente de vida.
        PlayerHealth vidaJugador =
            objetivoValido.GetComponentInParent<PlayerHealth>();

        IDamageable vidaObjetivo =
            objetivoValido.GetComponentInParent<IDamageable>();

        // Comprobar que el objetivo pueda recibir daño.
        if (vidaJugador == null && vidaObjetivo == null)
        {
            Debug.LogWarning(
                "EL OBJETIVO TIENE TAG VALIDO PERO NO TIENE VIDA: " +
                objetivoValido.name
            );

            return;
        }

        impacto = true;

        // Aplicar daño al jugador.
        if (objetivoValido.CompareTag("Player") &&
            vidaJugador != null)
        {
            vidaJugador.RecibirDanio(dano);

            Debug.Log(
                "PROYECTIL DAÑO AL JUGADOR: " +
                dano
            );
        }
        else if (vidaObjetivo != null)
        {
            vidaObjetivo.RecibirDanio(dano);

            Debug.Log(
                "PROYECTIL DAÑO AL OBJETIVO: " +
                objetivoValido.name +
                " | Daño: " + dano
            );
        }
        else if (vidaJugador != null)
        {
            vidaJugador.RecibirDanio(dano);

            Debug.Log(
                "PROYECTIL DAÑO AL JUGADOR: " +
                dano
            );
        }

        Destroy(gameObject);
    }
}
