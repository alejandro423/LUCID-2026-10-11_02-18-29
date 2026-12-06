using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Colocá este componente en un GameObject con Collider2D en modo Trigger
/// y asigná una StorySequence. Al entrar el jugador, se abre el panel de historia.
/// </summary>
[AddComponentMenu("LUCID/Story Trigger")]
[RequireComponent(typeof(Collider2D))]
public class StoryTrigger : MonoBehaviour
{
    [SerializeField] private StorySequence secuencia;
    [SerializeField] private bool unaSolaVez = true;

    private bool usado;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (secuencia == null || StoryPanelUI.Activo)
            return;

        if (!otro.CompareTag("Jugador"))
            return;

        if (unaSolaVez && usado)
            return;

        usado = true;

        ChapterDefinition capitulo = null;

        if (GameFlow.Instancia != null && GameFlow.Instancia.Config != null)
            capitulo = GameFlow.Instancia.Config.CapituloPorEscena(SceneManager.GetActiveScene().name);

        StoryPanelUI.Mostrar(secuencia, "", "", false, capitulo, null);
    }

    private void OnDrawGizmos()
    {
        Collider2D colisionador = GetComponent<Collider2D>();

        if (colisionador == null)
            return;

        Gizmos.color = new Color(0.5f, 0.8f, 0.9f, 0.35f);

        if (colisionador is BoxCollider2D caja)
            Gizmos.DrawWireCube(transform.position + (Vector3)caja.offset, caja.size);
        else
            Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}
