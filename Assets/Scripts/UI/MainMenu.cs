using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    void Start()
    {
        //Permitir utilizar el raton en el menu principal
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    //Iniciar el primer nivel
    public void StartGame()
    {
        SceneManager.LoadScene("Tutorial");
    }

    //Cerrar el juego
    public void QuitGame()
    {
        Application.Quit();
    }
}