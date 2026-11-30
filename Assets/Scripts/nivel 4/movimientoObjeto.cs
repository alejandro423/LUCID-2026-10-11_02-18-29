using UnityEngine;
using System.Collections;

public class MovimientoObjeto : MonoBehaviour
{
    public enum EfectoMovimiento
    {
        Ninguno,
        Acelerar,
        Desacelerar,
        AcelerarDesacelerar,
        Trampolin,
        Elastico
    }

    [Header("Desplazamiento")]
    [SerializeField] private Vector3 desplazamiento = new Vector3(1, 0, 0);

    [Header("Movimiento")]
    [SerializeField] private float velocidad = 3f;
    [SerializeField] private float esperaEnDestino = 0f;

    [Header("Efecto de movimiento")]
    [SerializeField] private EfectoMovimiento efecto = EfectoMovimiento.Ninguno;

    [Header("Opciones")]
    [SerializeField] private bool regresarAlInicio = false;

    private Vector3 posicionInicial;
    private bool moviendose = false;

    private Coroutine movimientoActual;

    private void Start()
    {
        posicionInicial = transform.position;
    }

    // Este metodo sera llamado por el boton
    public void IniciarMovimiento()
    {
        if (moviendose)
            return;

        // Sumar el desplazamiento a la posicion actual
        Vector3 posicionObjetivo = transform.position + desplazamiento;

        movimientoActual = StartCoroutine(Mover(posicionObjetivo));
    }

    private IEnumerator Mover(Vector3 posicionObjetivo)
    {
        moviendose = true;

        yield return MoverHacia(posicionObjetivo);

        // Esperar al llegar al destino
        if (esperaEnDestino > 0)
            yield return new WaitForSeconds(esperaEnDestino);

        // Regresar a la posicion original
        if (regresarAlInicio)
        {
            yield return MoverHacia(posicionInicial);
        }

        moviendose = false;
        movimientoActual = null;
    }

    private IEnumerator MoverHacia(Vector3 posicionObjetivo)
    {
        Vector3 posicionOrigen = transform.position;

        float distancia = Vector3.Distance(posicionOrigen, posicionObjetivo);

        if (distancia <= 0.001f)
        {
            transform.position = posicionObjetivo;
            yield break;
        }

        // Calcular duracion segun distancia y velocidad
        float duracion = distancia / Mathf.Max(velocidad, 0.01f);

        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;

            float progreso = Mathf.Clamp01(tiempo / duracion);

            // Aplicar efecto al progreso
            float progresoEfectuado = AplicarEfecto(progreso);

            transform.position = Vector3.LerpUnclamped(
                posicionOrigen,
                posicionObjetivo,
                progresoEfectuado
            );

            yield return null;
        }

        transform.position = posicionObjetivo;
    }

    private float AplicarEfecto(float t)
    {
        switch (efecto)
        {
            case EfectoMovimiento.Ninguno:
                return t;

            case EfectoMovimiento.Acelerar:
                return t * t;

            case EfectoMovimiento.Desacelerar:
                return 1f - (1f - t) * (1f - t);

            case EfectoMovimiento.AcelerarDesacelerar:
                return t * t * (3f - 2f * t);

            case EfectoMovimiento.Trampolin:
                return EfectoRebote(t);

            case EfectoMovimiento.Elastico:
                return EfectoElastico(t);
        }

        return t;
    }

    // Efecto de rebote al llegar
    private float EfectoRebote(float t)
    {
        const float n1 = 7.5625f;
        const float d1 = 2.75f;

        if (t < 1f / d1)
        {
            return n1 * t * t;
        }
        else if (t < 2f / d1)
        {
            t -= 1.5f / d1;
            return n1 * t * t + 0.75f;
        }
        else if (t < 2.5f / d1)
        {
            t -= 2.25f / d1;
            return n1 * t * t + 0.9375f;
        }
        else
        {
            t -= 2.625f / d1;
            return n1 * t * t + 0.984375f;
        }
    }

    // Efecto elastico
    private float EfectoElastico(float t)
    {
        if (t == 0f || t == 1f)
            return t;

        float c4 = (2f * Mathf.PI) / 3f;

        return Mathf.Pow(2f, -10f * t) *
               Mathf.Sin((t * 10f - 0.75f) * c4) + 1f;
    }

    // Detener el movimiento
    public void DetenerMovimiento()
    {
        if (movimientoActual != null)
        {
            StopCoroutine(movimientoActual);
            movimientoActual = null;
        }

        moviendose = false;
    }

    // Volver a la posicion inicial
    public void ReiniciarPosicion()
    {
        DetenerMovimiento();
        transform.position = posicionInicial;
    }
}