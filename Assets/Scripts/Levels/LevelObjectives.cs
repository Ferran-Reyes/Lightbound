using UnityEngine;

public class LevelObjectives : MonoBehaviour
{
    //Objetivo general que se mostrara durante el nivel
    public string levelObjective = "Reach the exit shaft";

    private GameManager gameManager;

    void Start()
    {
        //Buscar el GameManager que contiene nuestra interfaz
        gameManager = FindAnyObjectByType<GameManager>();

        if (gameManager == null || gameManager.objectiveText == null)
        {
            return;
        }

        //Mostrar el objetivo general del nivel
        gameManager.objectiveText.text = "OBJECTIVE: " + levelObjective;
    }

    //Limpiar el objetivo al abandonar este nivel
    void OnDestroy()
    {
        if (gameManager != null && gameManager.objectiveText != null)
        {
            gameManager.objectiveText.text = "";
        }
    }
}