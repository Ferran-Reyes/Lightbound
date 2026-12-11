using UnityEngine;

public class LaserDoor : MonoBehaviour
{
    //Receptor que controla la puerta
    public LaserReceiver receiver;

    //Configuracion del movimiento de la puerta
    public float openHeight = 3f;
    public float moveSpeed = 2f;

    private Vector3 closedPosition;
    private Vector3 openPosition;

    void Start()
    {
        //Guardar las posiciones de apertura y cierre
        closedPosition = transform.position;
        openPosition = closedPosition + Vector3.up * openHeight;
    }

    void Update()
    {
        if (receiver == null)
        {
            return;
        }

        //Comprobar si el receptor esta recibiendo el laser
        Vector3 targetPosition;

        if (receiver.IsActive())
        {
            targetPosition = openPosition;
        }
        else
        {
            targetPosition = closedPosition;
        }

        //Mover suavemente la puerta hacia su posicion objetivo
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );
    }
}