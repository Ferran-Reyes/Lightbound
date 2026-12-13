using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelExitTrigger : MonoBehaviour
{
    //Configuracion de la siguiente escena y la transicion
    public string nextScene;
    public float fadeDuration = 1f;

    //Configuracion del mensaje de nivel completado
    public bool showCompletionMessage = false;
    public string completionMessage = "LEVEL COMPLETED!";
    public float messageDelay = 1.2f;

    //Configuracion del final del juego
    public bool isFinalLevel = false;
    public string finalMessage = "GAME COMPLETED!";
    public float finalMessageDelay = 2f;

    //Evitar activar varias veces la transicion
    private bool isLoading = false;

    void OnTriggerEnter(Collider other)
    {
        //Comprobar que el jugador ha llegado a la salida
        if (other.CompareTag("Player") && !isLoading)
        {
            isLoading = true;

            //Bloquear al jugador al finalizar el juego
            if (isFinalLevel)
            {
                PlayerMovement movement =
                    other.GetComponent<PlayerMovement>();

                PlayerInteraction interaction =
                    other.GetComponent<PlayerInteraction>();

                if (movement != null)
                {
                    movement.canMove = false;
                }

                if (interaction != null)
                {
                    interaction.canInteract = false;
                }
            }

            StartCoroutine(ChangeScene());
        }
    }

    IEnumerator ChangeScene()
    {
        GameManager gameManager =
            FindAnyObjectByType<GameManager>();

        if (gameManager != null)
        {
            //Iniciar el fade inmediatamente en el ultimo nivel
            if (isFinalLevel && gameManager.fadePanel != null)
            {
                StartCoroutine(FadeOut(gameManager.fadePanel));
            }

            //Mostrar el mensaje de nivel completado
            if (showCompletionMessage)
            {
                gameManager.ShowCompletionMessage(
                    completionMessage);

                yield return new WaitForSecondsRealtime(
                    messageDelay);
            }

            //Mostrar un segundo mensaje si es el ultimo nivel
            if (isFinalLevel)
            {
                gameManager.ShowCompletionMessage(
                    finalMessage);

                yield return new WaitForSecondsRealtime(
                    finalMessageDelay);
            }

            //En los niveles normales, realizar el fade al final
            if (!isFinalLevel && gameManager.fadePanel != null)
            {
                yield return StartCoroutine(
                    FadeOut(gameManager.fadePanel));
            }

            //Comprobar que la transicion final ha terminado
            if (isFinalLevel && gameManager.fadePanel != null)
            {
                while (gameManager.fadePanel.alpha < 1f)
                {
                    yield return null;
                }
            }

            //Evitar duplicar el EventSystem al volver al menu
            if (nextScene == "MainMenu")
            {
                UnityEngine.EventSystems.EventSystem eventSystem =
                    gameManager.GetComponentInChildren<
                        UnityEngine.EventSystems.EventSystem>();

                if (eventSystem != null)
                {
                    eventSystem.gameObject.SetActive(false);
                }
            }
        }

        //Cargar la siguiente escena
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextScene);
    }

    //Oscurecer progresivamente la pantalla
    IEnumerator FadeOut(CanvasGroup fadePanel)
    {
        float timer = 0f;
        float startAlpha = fadePanel.alpha;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            fadePanel.alpha = Mathf.Lerp(
                startAlpha,
                1f,
                Mathf.Clamp01(timer / fadeDuration));

            yield return null;
        }

        fadePanel.alpha = 1f;
    }
}