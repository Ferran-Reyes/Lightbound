using UnityEngine;

public class LevelBootstrap : MonoBehaviour
{
    //Prefab que contiene el jugador, camara e interfaz
    public GameObject gameManagerPrefab;

    void Awake()
    {
        //Si ya tenemos una sesion activa, no creamos otra
        if (FindAnyObjectByType<GameManager>() != null)
        {
            return;
        }

        //Crear la sesion si iniciamos directamente este nivel
        if (gameManagerPrefab != null)
        {
            Instantiate(gameManagerPrefab);
        }
    }
}