
using UnityEngine;
using System.Collections;

public class RayoOdio : MonoBehaviour
{
    [Header("Configuracion del ataque")]
    [SerializeField] private float tiempoCarga = 1.5f;
    [SerializeField] private float tiempoAdvertencia = 0.6f;
    [SerializeField] private float duracionRayo = 0.25f;
    [SerializeField] private float tiempoRecarga = 2f;

    [Header("Rayo")]
    [SerializeField] private float longitudRayo = 20f;
    [SerializeField] private float grosorRayo = 0.6f;

    [Header("Direccion")]
    [SerializeField] private bool apuntarAlJugador = true;
    [SerializeField] private Transform jugador;

    [Header("Visual")]
    [SerializeField] private LineRenderer linea;
    [SerializeField] private SpriteRenderer nucleo;

    [SerializeField] private Color colorCarga =
        new Color(1f, 0f, 0f, 0.3f);

    [SerializeField] private Color colorAdvertencia =
        new Color(1f, 0f, 0f, 0.6f);

    [SerializeField] private Color colorAtaque =
        Color.red;

    [Header("Animacion del nucleo")]
    [SerializeField] private float aplastamiento = 0.65f;
    [SerializeField] private float retroceso = 0.35f;
    [SerializeField] private float avanceDisparo = 0.8f;
    [SerializeField] private float tiempoMovimientoDisparo = 0.08f;
    [SerializeField] private float tiempoRecuperacion = 0.2f;

    [Header("Colision")]
    [SerializeField] private BoxCollider2D colliderRayo;

    private Vector3 posicionInicialNucleo;
    private Vector3 escalaInicialNucleo;
    private Color colorInicialNucleo;

    private void Awake()
    {
        if (linea == null)
            linea = GetComponent<LineRenderer>();

        if (colliderRayo == null)
            colliderRayo = GetComponent<BoxCollider2D>();

        if (nucleo != null)
        {
            posicionInicialNucleo =
                nucleo.transform.localPosition;

            escalaInicialNucleo =
                nucleo.transform.localScale;

            colorInicialNucleo =
                nucleo.color;
        }

        // El collider empieza desactivado
        if (colliderRayo != null)
        {
            colliderRayo.enabled = false;
            colliderRayo.isTrigger = true;
        }

        // El laser empieza invisible
        if (linea != null)
        {
            linea.positionCount = 2;
            linea.useWorldSpace = false;
            linea.enabled = false;

            linea.SetPosition(0, Vector3.zero);
            linea.SetPosition(1, Vector3.right * longitudRayo);
        }
    }

    private void Start()
    {
        if (jugador == null)
        {
            GameObject objetoJugador =
                GameObject.FindGameObjectWithTag("Jugador");

            if (objetoJugador != null)
                jugador = objetoJugador.transform;
        }

        StartCoroutine(CicloAtaque());
    }

    private IEnumerator CicloAtaque()
    {
        while (true)
        {
            // =====================================
            // 1. CARGA Y RETROCESO
            // =====================================

            if (linea != null)
                linea.enabled = false;

            if (colliderRayo != null)
                colliderRayo.enabled = false;

            yield return StartCoroutine(Cargar());

            // =====================================
            // 2. APUNTAR AL JUGADOR
            // =====================================

            Vector2 direccion = transform.right;

            if (apuntarAlJugador && jugador != null)
            {
                direccion =
                    (jugador.position - transform.position).normalized;
            }

            float angulo = Mathf.Atan2(
                direccion.y,
                direccion.x
            ) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(
                0f,
                0f,
                angulo
            );

            // =====================================
            // 3. ADVERTENCIA
            // =====================================

            // El laser NO se muestra durante la advertencia
            if (linea != null)
                linea.enabled = false;

            if (colliderRayo != null)
                colliderRayo.enabled = false;

            yield return new WaitForSeconds(
                tiempoAdvertencia
            );

            // =====================================
            // 4. DISPARO
            // =====================================

            // El laser aparece justo al disparar
            if (linea != null)
            {
                linea.enabled = true;

                linea.startColor = colorAtaque;
                linea.endColor = colorAtaque;

                linea.startWidth = grosorRayo;
                linea.endWidth = grosorRayo;

                linea.SetPosition(0, Vector3.zero);

                linea.SetPosition(
                    1,
                    Vector3.right * longitudRayo
                );
            }

            // Activar el collider del laser
            if (colliderRayo != null)
            {
                colliderRayo.size = new Vector2(
                    longitudRayo,
                    grosorRayo
                );

                colliderRayo.offset = new Vector2(
                    longitudRayo / 2f,
                    0f
                );

                colliderRayo.enabled = true;
            }

            // El nucleo avanza como si escupiera el laser
            yield return StartCoroutine(
                AnimarDisparo()
            );

            // =====================================
            // 5. TERMINAR ATAQUE
            // =====================================

            if (colliderRayo != null)
                colliderRayo.enabled = false;

            if (linea != null)
                linea.enabled = false;

            RestaurarNucleo();

            // =====================================
            // 6. RECARGA
            // =====================================

            yield return new WaitForSeconds(
                tiempoRecarga
            );
        }
    }

    // =========================================
    // CARGA: APLASTAR Y RETROCEDER
    // =========================================

    private IEnumerator Cargar()
    {
        float tiempo = 0f;

        while (tiempo < tiempoCarga)
        {
            tiempo += Time.deltaTime;

            float progreso = Mathf.Clamp01(
                tiempo / tiempoCarga
            );

            float suave = Mathf.SmoothStep(
                0f,
                1f,
                progreso
            );

            // Aplastar el nucleo
            float factorY = Mathf.Lerp(
                1f,
                aplastamiento,
                suave
            );

            // Ensanchar ligeramente
            float factorX = Mathf.Lerp(
                1f,
                1.15f,
                suave
            );

            // Retroceder
            Vector3 posicion = posicionInicialNucleo;

            posicion.x -= retroceso * suave;

            if (nucleo != null)
            {
                nucleo.transform.localPosition = posicion;

                nucleo.transform.localScale =
                    new Vector3(
                        escalaInicialNucleo.x * factorX,
                        escalaInicialNucleo.y * factorY,
                        escalaInicialNucleo.z
                    );

                nucleo.color = Color.Lerp(
                    colorInicialNucleo,
                    colorCarga,
                    suave
                );
            }

            yield return null;
        }

        // Mantenerlo retrocedido y aplastado
        if (nucleo != null)
        {
            Vector3 posicionFinal =
                posicionInicialNucleo;

            posicionFinal.x -= retroceso;

            nucleo.transform.localPosition =
                posicionFinal;

            nucleo.transform.localScale =
                new Vector3(
                    escalaInicialNucleo.x * 1.15f,
                    escalaInicialNucleo.y * aplastamiento,
                    escalaInicialNucleo.z
                );
        }
    }

    // =========================================
    // DISPARO: AVANZAR Y REGRESAR
    // =========================================

    private IEnumerator AnimarDisparo()
    {
        if (nucleo == null)
        {
            yield return new WaitForSeconds(
                duracionRayo
            );

            yield break;
        }

        // Posicion retrocedida
        Vector3 posicionRetrocedida =
            posicionInicialNucleo;

        posicionRetrocedida.x -= retroceso;

        // Posicion hacia delante
        Vector3 posicionAdelantada =
            posicionInicialNucleo;

        posicionAdelantada.x += avanceDisparo;

        // Escala comprimida
        Vector3 escalaComprimida =
            new Vector3(
                escalaInicialNucleo.x * 1.15f,
                escalaInicialNucleo.y * aplastamiento,
                escalaInicialNucleo.z
            );

        // =====================================
        // A. AVANZAR RAPIDAMENTE
        // =====================================

        float tiempo = 0f;

        while (tiempo < tiempoMovimientoDisparo)
        {
            tiempo += Time.deltaTime;

            float progreso = Mathf.Clamp01(
                tiempo / tiempoMovimientoDisparo
            );

            float suave = Mathf.SmoothStep(
                0f,
                1f,
                progreso
            );

            // Avanzar el nucleo
            nucleo.transform.localPosition =
                Vector3.Lerp(
                    posicionRetrocedida,
                    posicionAdelantada,
                    suave
                );

            // Recuperar la forma mientras avanza
            nucleo.transform.localScale =
                Vector3.Lerp(
                    escalaComprimida,
                    escalaInicialNucleo,
                    suave
                );

            nucleo.color = colorAtaque;

            yield return null;
        }

        // Asegurar posicion final
        nucleo.transform.localPosition =
            posicionAdelantada;

        nucleo.transform.localScale =
            escalaInicialNucleo;

        // =====================================
        // B. MANTENER EL RAYO
        // =====================================

        float tiempoMantenimiento =
            duracionRayo - tiempoMovimientoDisparo;

        if (tiempoMantenimiento > 0f)
        {
            yield return new WaitForSeconds(
                tiempoMantenimiento
            );
        }

        // =====================================
        // C. REGRESAR A SU POSICION ORIGINAL
        // =====================================

        tiempo = 0f;

        while (tiempo < tiempoRecuperacion)
        {
            tiempo += Time.deltaTime;

            float progreso = Mathf.Clamp01(
                tiempo / tiempoRecuperacion
            );

            float suave = Mathf.SmoothStep(
                0f,
                1f,
                progreso
            );

            nucleo.transform.localPosition =
                Vector3.Lerp(
                    posicionAdelantada,
                    posicionInicialNucleo,
                    suave
                );

            yield return null;
        }

        RestaurarNucleo();
    }

    // =========================================
    // RESTAURAR ESTADO ORIGINAL
    // =========================================

    private void RestaurarNucleo()
    {
        if (nucleo == null)
            return;

        nucleo.transform.localPosition =
            posicionInicialNucleo;

        nucleo.transform.localScale =
            escalaInicialNucleo;

        nucleo.color =
            colorInicialNucleo;
    }

    // =========================================
    // GIZMOS
    // =========================================

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawRay(
            transform.position,
            transform.right * longitudRayo
        );
    }
}
