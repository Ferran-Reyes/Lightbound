using UnityEngine;

public class LaserDoor : MonoBehaviour
{
    //Receptores que controlan la puerta
    public LaserReceiver receiver;
    public LaserReceiver secondReceiver;

    //Configuracion del movimiento original
    public float openHeight = 3f;
    public float moveSpeed = 2f;

    //Animacion y cinematica opcional
    public DoorAnimation doorAnimation;
    public CameraSequence cameraSequence;

    private Vector3 closedPosition;
    private Vector3 openPosition;

    void Start()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + Vector3.up * openHeight;
    }

    void Update()
    {
        if (receiver == null && secondReceiver == null)
        {
            return;
        }

        //Abrir si cualquiera de los receptores esta activo
        bool isOpen = (receiver != null && receiver.IsActive()) ||
                      (secondReceiver != null && secondReceiver.IsActive());

        //Esperar a que la camara este colocada
        if (cameraSequence != null)
        {
            isOpen = cameraSequence.CanOpen(isOpen);
        }

        //Reproducir la animacion de la puerta
        if (doorAnimation != null)
        {
            doorAnimation.SetOpen(isOpen);
            return;
        }

        Vector3 targetPosition =
            isOpen ? openPosition : closedPosition;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );
    }
}