using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelExitTrigger : MonoBehaviour
{
    //Duracion del fundido a negro
    public float fadeDuration = 1f;

    //Nombre del siguiente nivel
    public string nextScene = "Level_02";

    private bool isTriggered = false;
    private CanvasGroup fadePanel;

    void OnTriggerEnter(Collider other)
    {
        //Activar la transicion solo cuando entra el jugador
        if (other.CompareTag("Player") && !isTriggered)
        {
            isTriggered = true;

            //Obtener el FadePanel del GameManager que sigue activo
            GameManager gameManager = FindAnyObjectByType<GameManager>();

            if (gameManager != null)
            {
                fadePanel = gameManager.fadePanel;
            }

            StartCoroutine(LoadNextLevel());
        }
    }

    //Oscurecer la pantalla y cargar el siguiente nivel
    IEnumerator LoadNextLevel()
    {
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            if (fadePanel != null)
            {
                fadePanel.alpha = Mathf.Clamp01(timer / fadeDuration);
            }

            yield return null;
        }

        //Asegurar que la pantalla termine completamente negra
        if (fadePanel != null)
        {
            fadePanel.alpha = 1f;
        }

        SceneManager.LoadScene(nextScene);
    }
}