
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RamasOdio : MonoBehaviour
{
    [Header("Generacion")]
    [SerializeField] private int generaciones = 4;

    [SerializeField] private float longitudMinima = 1f;
    [SerializeField] private float longitudMaxima = 2f;

    [SerializeField] private float variacionAngulo = 35f;

    [SerializeField] private float anguloInicial = 0f;

    [Header("Crecimiento")]
    [SerializeField] private float duracionCrecimiento = 0.4f;

    [SerializeField] private float retrasoEntreRamas = 0.1f;

    [Header("Peligro")]
    [SerializeField] private float tiempoAdvertencia = 0.5f;

    [SerializeField] private float duracionPeligro = 1.5f;

    [Header("Desvanecimiento")]
    [SerializeField] private float duracionDesvanecimiento = 1f;

    [SerializeField] private float tiempoRecarga = 2f;

    [Header("Visual")]
    [SerializeField] private float grosorInicial = 0.15f;

    [SerializeField] private float reduccionGrosor = 0.8f;

    [SerializeField] private Color colorAdvertencia =
        new Color(1f, 0f, 0f, 0.25f);

    [SerializeField] private Color colorPeligro =
        new Color(1f, 0f, 0f, 1f);

    [Header("Material")]
    [SerializeField] private Material materialRamas;


    private class Segmento
    {
        public GameObject objeto;

        public LineRenderer linea;

        public BoxCollider2D collider;

        public Vector2 inicio;

        public Vector2 final;

        public int generacion;

        public float grosor;
    }


    private List<Segmento> segmentos =
        new List<Segmento>();


    private void Start()
    {
        StartCoroutine(CicloRamas());
    }


    // =========================================
    // CICLO PRINCIPAL
    // =========================================

    private IEnumerator CicloRamas()
    {
        while (true)
        {
            segmentos.Clear();

            Vector2 origen = transform.position;

            Vector2 direccionInicial =
                DireccionDesdeAngulo(anguloInicial);


            // CREAR Y CRECER TODO EL ARBOL
            // DE FORMA SECUENCIAL
            yield return StartCoroutine(
                CrearRamaAnimada(
                    origen,
                    direccionInicial,
                    0
                )
            );


            // ADVERTENCIA
            yield return new WaitForSeconds(
                tiempoAdvertencia
            );


            // ACTIVAR DAÑO
            ActivarPeligro();

            yield return new WaitForSeconds(
                duracionPeligro
            );


            // DESVANECER
            yield return StartCoroutine(
                Desvanecer()
            );


            // ELIMINAR
            EliminarRamas();

            yield return new WaitForSeconds(
                tiempoRecarga
            );
        }
    }


    // =========================================
    // CREACION RECURSIVA SECUENCIAL
    // =========================================

    private IEnumerator CrearRamaAnimada(
        Vector2 origen,
        Vector2 direccion,
        int generacion
    )
    {
        // Detener si llegamos
        // a la ultima generacion.
        if (generacion >= generaciones)
            yield break;


        // Longitud de esta rama
        float longitud = Random.Range(
            longitudMinima,
            longitudMaxima
        );


        // Punto final
        Vector2 final = origen +
            direccion.normalized * longitud;


        // Grosor
        float grosor = grosorInicial *
            Mathf.Pow(reduccionGrosor, generacion);


        // =====================================
        // CREAR ESTA RAMA
        // =====================================

        Segmento segmento = CrearSegmento(
            origen,
            final,
            generacion,
            grosor
        );


        // =====================================
        // HACER CRECER ESTA RAMA
        // =====================================

        yield return StartCoroutine(
            AnimarSegmento(segmento)
        );


        // La rama ya termino de crecer.
        // Ahora se pueden crear sus hijas.

        if (generacion + 1 >= generaciones)
            yield break;


        // =====================================
        // CALCULAR LAS DOS DIRECCIONES
        // =====================================

        float separacion = Random.Range(
            variacionAngulo * 0.7f,
            variacionAngulo * 1.3f
        );


        Vector2 direccionIzquierda =
            RotarVector(
                direccion,
                separacion
            );


        Vector2 direccionDerecha =
            RotarVector(
                direccion,
                -separacion
            );


        // =====================================
        // PRIMERA HIJA
        // =====================================

        // Nace exactamente desde el final
        // de la rama padre.

        yield return new WaitForSeconds(
            retrasoEntreRamas
        );


        yield return StartCoroutine(
            CrearRamaAnimada(
                final,
                direccionIzquierda,
                generacion + 1
            )
        );


        // =====================================
        // SEGUNDA HIJA
        // =====================================

        // La primera hija ya terminó
        // todo su crecimiento.

        yield return new WaitForSeconds(
            retrasoEntreRamas
        );


        yield return StartCoroutine(
            CrearRamaAnimada(
                final,
                direccionDerecha,
                generacion + 1
            )
        );
    }


    // =========================================
    // ANIMAR UNA SOLA RAMA
    // =========================================

    private IEnumerator AnimarSegmento(
        Segmento segmento
    )
    {
        float tiempo = 0f;


        while (tiempo < duracionCrecimiento)
        {
            tiempo += Time.deltaTime;


            float progreso = Mathf.Clamp01(
                tiempo / duracionCrecimiento
            );


            Vector2 puntoActual = Vector2.Lerp(
                segmento.inicio,
                segmento.final,
                progreso
            );


            // Inicio fijo
            segmento.linea.SetPosition(
                0,
                segmento.inicio
            );


            // La punta avanza
            segmento.linea.SetPosition(
                1,
                puntoActual
            );


            yield return null;
        }


        // Asegurar posicion final
        segmento.linea.SetPosition(
            0,
            segmento.inicio
        );

        segmento.linea.SetPosition(
            1,
            segmento.final
        );
    }


    // =========================================
    // CREAR SEGMENTO
    // =========================================

    private Segmento CrearSegmento(
        Vector2 inicio,
        Vector2 final,
        int generacion,
        float grosor
    )
    {
        GameObject objeto = new GameObject(
            "Segmento_Rama_" + generacion
        );


        objeto.transform.SetParent(transform);


        // LINE RENDERER
        LineRenderer lr =
            objeto.AddComponent<LineRenderer>();

        lr.positionCount = 2;

        lr.useWorldSpace = true;

        lr.startWidth = grosor;

        lr.endWidth = grosor * 0.7f;

        lr.startColor = colorAdvertencia;

        lr.endColor = colorAdvertencia;

        lr.numCapVertices = 4;

        lr.numCornerVertices = 4;

        lr.material = ObtenerMaterial();

        lr.enabled = true;


        // Empieza desde el origen
        lr.SetPosition(0, inicio);

        lr.SetPosition(1, inicio);


        // COLLIDER
        BoxCollider2D col =
            objeto.AddComponent<BoxCollider2D>();

        col.isTrigger = true;

        col.enabled = false;


        // GUARDAR DATOS
        Segmento nuevo = new Segmento();

        nuevo.objeto = objeto;

        nuevo.linea = lr;

        nuevo.collider = col;

        nuevo.inicio = inicio;

        nuevo.final = final;

        nuevo.generacion = generacion;

        nuevo.grosor = grosor;


        segmentos.Add(nuevo);


        return nuevo;
    }


    // =========================================
    // ACTIVAR DAÑO
    // =========================================

    private void ActivarPeligro()
    {
        foreach (Segmento s in segmentos)
        {
            s.linea.startColor =
                colorPeligro;

            s.linea.endColor =
                colorPeligro;


            Vector2 diferencia =
                s.final - s.inicio;


            float longitud =
                diferencia.magnitude;


            float angulo = Mathf.Atan2(
                diferencia.y,
                diferencia.x
            ) * Mathf.Rad2Deg;


            s.collider.size = new Vector2(
                longitud,
                s.grosor
            );


            s.collider.offset =
                Vector2.zero;


            s.collider.transform.position =
                (s.inicio + s.final) / 2f;


            s.collider.transform.rotation =
                Quaternion.Euler(
                    0f,
                    0f,
                    angulo
                );


            s.collider.enabled = true;
        }
    }


    // =========================================
    // DESVANECIMIENTO
    // =========================================

    private IEnumerator Desvanecer()
    {
        float tiempo = 0f;


        while (tiempo < duracionDesvanecimiento)
        {
            tiempo += Time.deltaTime;


            float alpha = 1f - Mathf.Clamp01(
                tiempo / duracionDesvanecimiento
            );


            Color color = colorPeligro;

            color.a = alpha;


            foreach (Segmento s in segmentos)
            {
                s.linea.startColor = color;

                s.linea.endColor = color;

                s.collider.enabled = false;
            }


            yield return null;
        }
    }


    // =========================================
    // ELIMINAR RAMAS
    // =========================================

    private void EliminarRamas()
    {
        foreach (Segmento s in segmentos)
        {
            if (s.objeto != null)
            {
                Destroy(s.objeto);
            }
        }

        segmentos.Clear();
    }


    // =========================================
    // UTILIDADES
    // =========================================

    private Vector2 DireccionDesdeAngulo(
        float angulo
    )
    {
        float radianes =
            angulo * Mathf.Deg2Rad;

        return new Vector2(
            Mathf.Cos(radianes),
            Mathf.Sin(radianes)
        );
    }


    private Vector2 RotarVector(
        Vector2 vector,
        float angulo
    )
    {
        float radianes =
            angulo * Mathf.Deg2Rad;

        float cos = Mathf.Cos(radianes);

        float sin = Mathf.Sin(radianes);


        return new Vector2(
            vector.x * cos - vector.y * sin,
            vector.x * sin + vector.y * cos
        ).normalized;
    }


    // =========================================
    // MATERIAL
    // =========================================

    private Material ObtenerMaterial()
    {
        if (materialRamas != null)
        {
            return materialRamas;
        }


        Shader shader = Shader.Find(
            "Sprites/Default"
        );

        return new Material(shader);
    }


    // =========================================
    // GIZMOS
    // =========================================

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawSphere(
            transform.position,
            0.15f
        );


        Vector2 direccion =
            DireccionDesdeAngulo(anguloInicial);


        Gizmos.DrawRay(
            transform.position,
            direccion * 2f
        );
    }
}
