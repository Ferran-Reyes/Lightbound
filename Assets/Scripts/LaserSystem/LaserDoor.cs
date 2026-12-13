using UnityEngine;

public class LaserDoor : MonoBehaviour
{
    //Receptores que controlan la puerta
    public LaserReceiver receiver;
    public LaserReceiver secondReceiver;

    //Configuracion del movimiento original
    public float openHeight = 3f;
    public float moveSpeed = 2f;

    //Animacion opcional del nuevo modelo
    public DoorAnimation doorAnimation;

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
        //Comprobar que tenemos al menos un receptor asignado
        if (receiver == null && secondReceiver == null)
        {
            return;
        }

        //Abrir la puerta si cualquiera de los receptores recibe el laser
        bool isOpen = (receiver != null && receiver.IsActive()) || (secondReceiver != null && secondReceiver.IsActive());

        //Utilizar la animacion del nuevo modelo
        if (doorAnimation != null)
        {
            doorAnimation.SetOpen(isOpen);
            return;
        }

        //Mantener el movimiento original para las otras puertas
        Vector3 targetPosition = isOpen ? openPosition : closedPosition;

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
    }
}