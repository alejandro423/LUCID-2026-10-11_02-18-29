using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ControlSeleccionNivel : MonoBehaviour
{
    private bool volviendo;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            VolverAlMenu();
    }

    public void VolverAlMenu()
    {
        if (volviendo)
            return;

        volviendo = true;
        AudioManager.Clic();
        SceneManager.LoadScene("Menu");
    }

    public void AbrirNivel1()
    {
        AudioManager.Clic();
        SceneManager.LoadScene("SampleScene");
    }

    public void AbrirNivel2()
    {
        AudioManager.Clic();
        SceneManager.LoadScene("JSAB");
    }

    public void AbrirNivel3()
    {
        AudioManager.Clic();
        SceneManager.LoadScene("Nostalgia");
    }

    public void AbrirNivel4()
    {
        AudioManager.Clic();
        SceneManager.LoadScene("Mecanismos");
    }

    public void AbrirNivel5()
    {
        AudioManager.Clic();
        SceneManager.LoadScene("Nivel 5");
    }
}
