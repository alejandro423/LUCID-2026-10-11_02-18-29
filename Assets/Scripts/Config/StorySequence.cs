using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Secuencia de líneas de historia. Por ahora se puede editar y guardar
/// desde el panel; el presentador visual se elige en la próxima etapa.
/// </summary>
[CreateAssetMenu(fileName = "StorySequence", menuName = "LUCID/Secuencia de historia")]
public class StorySequence : ScriptableObject
{
    public List<StoryBeat> beats = new List<StoryBeat>();
}

[Serializable]
public class StoryBeat
{
    public string hablante = "";

    [TextArea(2, 5)]
    public string texto = "";

    [Tooltip("Segundos que la línea queda en pantalla si no se avanza con una tecla.")]
    public float pausa = 2.5f;

    [Tooltip("Si está activo, el jugador tiene que apretar una tecla para pasar.")]
    public bool esperarInput = true;

    public AudioClip sonido;
}
