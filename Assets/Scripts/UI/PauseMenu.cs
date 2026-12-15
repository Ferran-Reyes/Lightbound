using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    //Panel que contiene el menu de pausa
    public GameObject pausePanel;

    //Scripts que desactivaremos al pausar
    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;
    public CameraFollow cameraFollow;
    //Referencia al sistema de ajustes
    public AudioSettings audioSettings;
    //EventSystem utilizado durante la partida
    public GameObject gameplayEventSystem;

    //Indica si el juego esta pausado
    private bool isPaused = false;

    void Start()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    void Update()
    {
        if (CameraSequence.IsPlaying)
        {
            return;
        }
        //Abrir o cerrar el menu con ESC
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            //Cerrar los ajustes antes de salir del menu de pausa
            if (audioSettings != null &&
                audioSettings.settingsPanel.activeSelf)
            {
                audioSettings.CloseSettings();
                return;
            }

            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    //Pausar el juego
    public void PauseGame()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        //Detiene el tiempo en el juego
        Time.timeScale = 0f;

        //Mostrar el cursor para utilizar los botones
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        //Bloquear controles del jugador
        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        if (playerInteraction != null)
        {
            playerInteraction.enabled = false;
        }

        if (cameraFollow != null)
        {
            cameraFollow.enabled = false;
        }
    }

    //Continuar jugando
    public void ResumeGame()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;

        //Volver a ocultar el cursor al continuar
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        //Recuperar controles del jugador
        if (playerMovement != null)
            playerMovement.enabled = true;

        if (playerInteraction != null)
            playerInteraction.enabled = true;

        if (cameraFollow != null)
            cameraFollow.enabled = true;
    }

    //Volver al menu principal
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        //Mostrar el cursor al volver al menu principal
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        //Desactivar el EventSystem antes de cambiar de escena
        if (gameplayEventSystem != null)
        {
            gameplayEventSystem.SetActive(false);
        }

        SceneManager.LoadScene("MainMenu");
    }

    //Reiniciar el nivel desde el principio
    //Reiniciar el nivel desde el principio
    public void RestartLevel()
    {
        //Cerrar la pausa y recuperar los controles
        ResumeGame();

        GameManager gameManager = FindAnyObjectByType<GameManager>();

        if (gameManager != null)
        {
            //Reiniciar tambien los estados del jugador
            gameManager.RestartLevel();
        }
        else
        {
            //Reiniciar normalmente si no existe GameManager
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}