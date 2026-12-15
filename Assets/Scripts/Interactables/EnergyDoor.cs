using UnityEngine;

public class EnergyDoor : MonoBehaviour
{
    //Configuracion del movimiento de la puerta
    public Transform door;
    public float openHeight = 2.5f;
    public bool openSideways = false;
    public float moveSpeed = 2f;

    //Estado de energia de la puerta
    public bool isPowered = false;

    //Animacion opcional del nuevo modelo
    public DoorAnimation doorAnimation;
    public CameraSequence cameraSequence;

    private Vector3 closedPosition;
    private Vector3 openPosition;

    private Renderer panelRenderer;

    void Start()
    {
        if (door == null)
        {
            return;
        }

        //Guardar la posicion inicial de la puerta
        closedPosition = door.position;

        //Calcular la posicion abierta
        if (openSideways)
        {
            openPosition =
                closedPosition + Vector3.right * openHeight;
        }
        else
        {
            openPosition =
                closedPosition + Vector3.up * openHeight;
        }

        panelRenderer = GetComponent<Renderer>();

        UpdateColor();
    }

    void Update()
    {
        bool isOpen = isPowered;

        //Esperar a que la camara este colocada
        if (cameraSequence != null)
        {
            isOpen = cameraSequence.CanOpen(isPowered);
        }

        //Utilizar la animacion si la puerta dispone de ella
        if (doorAnimation != null)
        {
            doorAnimation.SetOpen(isOpen);
            return;
        }

        if (door == null)
        {
            return;
        }

        //Mover la puerta hacia la posicion correspondiente
        Vector3 targetPosition = isOpen ? openPosition : closedPosition;

        door.position = Vector3.MoveTowards(
            door.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );
    }

    //Transferir o recuperar la energia de la puerta
    public void Interact(PlayerBattery battery)
    {
        if (battery == null || door == null)
        {
            return;
        }

        if (!isPowered)
        {
            if (battery.UseEnergy())
            {
                isPowered = true;
            }
        }
        else
        {
            if (battery.StoreEnergy())
            {
                isPowered = false;
            }
        }

        UpdateColor();
    }

    //Actualizar el color del panel de control
    void UpdateColor()
    {
        if (panelRenderer != null)
        {
            panelRenderer.material.color =
                isPowered ? Color.green : Color.red;
        }
    }

    //Devolver el estado de energia de la puerta
    public bool IsPowered()
    {
        return isPowered;
    }
}