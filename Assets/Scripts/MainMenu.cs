using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    //Iniciar el primer nivel
    public void StartGame()
    {
        SceneManager.LoadScene("Level_01");
    }

    //Cerrar el juego
    public void QuitGame()
    {
        Application.Quit();
    }
}