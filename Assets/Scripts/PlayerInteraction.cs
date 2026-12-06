using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public float interactionDistance = 1f;

    //Texto que aparece al acercarse a un objeto
    public TextMeshProUGUI interactionText;

    private PlayerBattery battery;

    void Start()
    {
        battery = GetComponent<PlayerBattery>();

        //Ocultar el texto al empezar
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }

    void Update()
    {
        //Buscar objetos interactivos cercanos
        Collider[] colliders = Physics.OverlapSphere(
            transform.position,
            interactionDistance
        );

        GameObject closestObject = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider collider in colliders)
        {
            if (!collider.CompareTag("Interactable"))
                continue;

            float distance = Vector3.Distance(
                transform.position,
                collider.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestObject = collider.gameObject;
            }
        }

        //Mostrar u ocultar el mensaje de interaccion
        if (interactionText != null)
        {
            bool canInteract = closestObject != null;

            interactionText.gameObject.SetActive(canInteract);

            if (canInteract)
                interactionText.text = "[E] INTERACT";
        }

        //Interactuar al pulsar E
        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame || closestObject == null)
        {
            return;
        }

        //Generador de energia
        EnergyGenerator generator = closestObject.GetComponent<EnergyGenerator>();

        if (generator != null)
        {
            generator.Interact(battery);
            return;
        }

        //Interruptor de maquina
        MachineSwitch machine = closestObject.GetComponent<MachineSwitch>();

        if (machine != null)
        {
            machine.Interact(battery);
            return;
        }

        //Puerta de energia
        EnergyDoor door = closestObject.GetComponent<EnergyDoor>();

        if (door != null)
        {
            door.Interact(battery);
            return;
        }

        //Plataforma de energia
        EnergyPlatform platform = closestObject.GetComponent<EnergyPlatform>();

        if (platform != null)
        {
            platform.Interact(battery);
            return;
        }
    }
}