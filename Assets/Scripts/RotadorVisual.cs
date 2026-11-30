using UnityEngine;

/// <summary>
/// Rotates a transform continuously. Used for abstract gears and saw blades.
/// </summary>
public class RotadorVisual : MonoBehaviour
{
    [SerializeField] private float velocidad = 30f;

    private void Update()
    {
        transform.Rotate(0f, 0f, velocidad * Time.deltaTime);
    }
}
