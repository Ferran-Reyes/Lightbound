using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelExitTrigger : MonoBehaviour
{
    //Duracion del fundido a negro
    public float fadeDuration = 1f;

    //Nombre de la siguiente escena
    public string nextScene = "Level_02";

    //Indica si debemos mostrar el mensaje de nivel completado
    public bool showCompletionMessage = false;

    //Texto del mensaje
    public string completionMessage = "LEVEL COMPLETED!";

    //Tiempo para dejar ver el mensaje antes del fundido
    public float messageDelay = 0.8f;

    private bool isTriggered = false;
    private CanvasGroup fadePanel;

    void OnTriggerEnter(Collider other)
    {
        //Activar la transicion solo cuando entra el jugador
        if (other.CompareTag("Player") && !isTriggered)
        {
            isTriggered = true;
            StartCoroutine(LoadNextLevel());
        }
    }

    //Mostrar mensaje, hacer fundido y cargar el siguiente nivel
    IEnumerator LoadNextLevel()
    {
        GameManager gameManager = FindAnyObjectByType<GameManager>();

        if (gameManager != null)
        {
            fadePanel = gameManager.fadePanel;

            //Mostrar el mensaje solo en las salidas indicadas
            if (showCompletionMessage)
            {
                gameManager.ShowCompletionMessage(completionMessage);

                if (messageDelay > 0f)
                {
                    yield return new WaitForSecondsRealtime(messageDelay);
                }
            }
        }

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            //Oscurecer progresivamente la pantalla
            if (fadePanel != null)
            {
                fadePanel.alpha = Mathf.Clamp01(timer / fadeDuration);
            }

            yield return null;
        }

        //Asegurar que termina completamente negro
        if (fadePanel != null)
        {
            fadePanel.alpha = 1f;
        }

        //Cargar el siguiente nivel
        SceneManager.LoadScene(nextScene);
    }
}