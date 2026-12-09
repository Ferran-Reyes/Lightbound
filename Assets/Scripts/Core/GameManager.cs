using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    //Jugador y panel para las transiciones
    public CharacterController playerController;
    public CanvasGroup fadePanel;

    //Texto de objetivo normal
    public TextMeshProUGUI objectiveText;

    //Texto grande de nivel completado
    public TextMeshProUGUI completionText;
    public CanvasGroup completionCanvasGroup;

    //Audio para mensajes importantes
    public AudioSource uiAudioSource;
    public AudioClip levelCompleteClip;

    private static GameManager instance;

    //Indica si estamos reiniciando el nivel
    private bool restartingLevel = false;

    //Guardar la coroutine del mensaje por si hay que reiniciarla
    private Coroutine completionCoroutine;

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

    //Mostrar mensaje grande en el centro con animacion
    public void ShowCompletionMessage(string message)
    {
        if (completionCoroutine != null)
        {
            StopCoroutine(completionCoroutine);
        }

        completionCoroutine = StartCoroutine(ShowCompletionMessageRoutine(message));
    }

    IEnumerator ShowCompletionMessageRoutine(string message)
    {
        if (completionText == null || completionCanvasGroup == null)
        {
            yield break;
        }

        completionText.text = message;
        completionText.gameObject.SetActive(true);

        //Empezar invisible y algo pequeño
        completionCanvasGroup.alpha = 0f;
        completionText.rectTransform.localScale = Vector3.one * 0.7f;

        //Reproducir sonido si existe
        if (uiAudioSource != null && levelCompleteClip != null)
        {
            uiAudioSource.PlayOneShot(levelCompleteClip);
        }

        //Animacion de entrada
        float timer = 0f;
        float popDuration = 0.35f;

        while (timer < popDuration)
        {
            timer += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(timer / popDuration);

            completionCanvasGroup.alpha = t;
            completionText.rectTransform.localScale =
                Vector3.one * Mathf.Lerp(0.7f, 1.15f, t);

            yield return null;
        }

        //Pequeño ajuste para que se asiente
        timer = 0f;
        float settleDuration = 0.15f;

        while (timer < settleDuration)
        {
            timer += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(timer / settleDuration);

            completionText.rectTransform.localScale =
                Vector3.one * Mathf.Lerp(1.15f, 1f, t);

            yield return null;
        }

        completionCanvasGroup.alpha = 1f;
        completionText.rectTransform.localScale = Vector3.one;

        completionCoroutine = null;
    }

    //Ocultar el mensaje grande
    void HideCompletionMessage()
    {
        if (completionCoroutine != null)
        {
            StopCoroutine(completionCoroutine);
            completionCoroutine = null;
        }

        if (completionCanvasGroup != null)
        {
            completionCanvasGroup.alpha = 0f;
        }

        if (completionText != null)
        {
            completionText.text = "";
            completionText.rectTransform.localScale = Vector3.one;
        }
    }

    //Se ejecuta cuando termina de cargar una escena
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        //Ocultar el mensaje al entrar en cualquier escena nueva
        HideCompletionMessage();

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