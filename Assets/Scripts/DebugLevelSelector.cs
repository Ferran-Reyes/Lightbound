using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DebugLevelSelector : MonoBehaviour
{
    private void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        // Cargar el nivel correspondiente al número pulsado.
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Tutorial");
        }
        else if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Level_01");
        }
        else if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            SceneManager.LoadScene("TutorialLaser");
        }
        else if (Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Level_02");
        }
    }
}