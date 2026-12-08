using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    //Jugador y panel para las transiciones
    public CharacterController playerController;
    public CanvasGroup fadePanel;

    private static GameManager instance;

    //Indica si estamos reiniciando el nivel
    private bool restartingLevel = false;

    void Awake()
    {
        //Evitar crear dos GameManager
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        //Conservar el GameManager al cambiar de escena
        DontDestroyOnLoad(gameObject);

        //Detectar cuando se carga una escena
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            instance = null;
        }
    }

    //Reiniciar la escena actual
    public void RestartLevel()
    {
        restartingLevel = true;
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    //Se ejecuta cuando termina de cargar una escena
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        //Eliminar GameManager al regresar al menu principal
        if (scene.name == "MainMenu")
        {
            Destroy(gameObject);
            return;
        }

        //Restablecer el estado del jugador si hemos reiniciado
        if (restartingLevel && playerController != null)
        {
            PlayerBattery battery =
                playerController.GetComponent<PlayerBattery>();

            PlayerMovement movement =
                playerController.GetComponent<PlayerMovement>();

            //Vaciar la bateria
            if (battery != null && battery.HasEnergy())
            {
                battery.UseEnergy();
            }

            //Reiniciar la velocidad de caida
            if (movement != null)
            {
                movement.ResetMovement();
            }
        }

        restartingLevel = false;

        //Buscar el punto de aparicion de la nueva escena
        GameObject spawnPoint = GameObject.Find("PlayerSpawn");

        if (spawnPoint != null && playerController != null)
        {
            playerController.enabled = false;

            playerController.transform.SetPositionAndRotation(
                spawnPoint.transform.position,
                spawnPoint.transform.rotation
            );

            playerController.enabled = true;
        }

        //Mostrar progresivamente el nivel
        if (fadePanel != null)
        {
            StopAllCoroutines();
            StartCoroutine(FadeIn());
        }
    }

    //Fundido desde negro hasta mostrar el nivel
    IEnumerator FadeIn()
    {
        float timer = 0f;
        float duration = 1f;

        fadePanel.alpha = 1f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;

            fadePanel.alpha =
                1f - Mathf.Clamp01(timer / duration);

            yield return null;
        }

        fadePanel.alpha = 0f;
    }
}