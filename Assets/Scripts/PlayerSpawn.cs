using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{
    //Punto donde aparecera el jugador
    public Transform spawnPoint;

    //CharacterController del jugador
    public CharacterController playerController;

    void Start()
    {
        if (spawnPoint == null || playerController == null)
        {
            return;
        }

        //Desactivar temporalmente el controlador para mover al jugador
        playerController.enabled = false;

        //Colocar al jugador en el punto de aparicion
        playerController.transform.SetPositionAndRotation(
            spawnPoint.position,
            spawnPoint.rotation
        );

        playerController.enabled = true;
    }
}