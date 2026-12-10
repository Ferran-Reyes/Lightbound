using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    //Distancia de interaccion y texto de la interfaz
    public float interactionDistance = 1.5f;
    //Permite o bloquea las interacciones con E
    public bool canInteract = true;
    public TextMeshProUGUI interactionText;

    private PlayerBattery battery;

    //Datos del mensaje temporal de aviso
    private float feedbackTimer = 0f;
    private string feedbackMessage;
    private GameObject feedbackTarget;

    void Start()
    {
        battery = GetComponent<PlayerBattery>();

        if (interactionText != null)
        {
            interactionText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        //Bloquear las interacciones y ocultar su texto
        if (!canInteract)
        {
            if (interactionText != null)
            {
                interactionText.gameObject.SetActive(false);
            }

            return;
        }

        //Reducir el tiempo del aviso mientras este activo
        if (feedbackTimer > 0f)
        {
            feedbackTimer -= Time.deltaTime;
        }

        //Buscar objetos cercanos dentro de una esfera alrededor del jugador
        Collider[] colliders = Physics.OverlapSphere(
            transform.position,
            interactionDistance
        );

        GameObject closestObject = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider collider in colliders)
        {
            //Ignorar objetos que no sean interactivos
            if (!collider.CompareTag("Interactable"))
            {
                continue;
            }

            float distance = Vector3.Distance(
                transform.position,
                collider.transform.position
            );

            //Guardar el objeto interactivo mas cercano
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestObject = collider.gameObject;
            }
        }

        //Interactuar si pulsamos E y tenemos un objeto cerca
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame &&
            closestObject != null)
        {
            //Comprobar si existe algun problema para interactuar
            string warning = GetWarning(closestObject);

            if (warning != null)
            {
                //Mostrar el mensaje de error durante 1.5 segundos
                feedbackMessage = warning;
                feedbackTarget = closestObject;
                feedbackTimer = 1.5f;
            }
            else
            {
                //Obtener el tipo de objeto con el que interactuamos
                EnergyGenerator generator = closestObject.GetComponent<EnergyGenerator>();

                MachineSwitch machine = closestObject.GetComponent<MachineSwitch>();

                EnergyDoor door = closestObject.GetComponent<EnergyDoor>();

                EnergyPlatform platform = closestObject.GetComponentInParent<EnergyPlatform>();

                LaserMirror mirror = closestObject.GetComponentInParent<LaserMirror>();

                //Ejecutar la interaccion correspondiente
                if (generator != null)
                {
                    generator.Interact(battery);
                }
                else if (machine != null)
                {
                    machine.Interact(battery);
                }
                else if (door != null)
                {
                    door.Interact(battery);
                }
                else if (platform != null)
                {
                    platform.Interact(battery);
                }
                //Girar el cristal reflectante
                else if (mirror != null)
                {
                    mirror.Interact();
                }
            }
        }

        //Actualizar el texto que aparece en pantalla
        if (interactionText != null)
        {
            interactionText.gameObject.SetActive(closestObject != null);

            if (closestObject != null)
            {
                //Mostrar un aviso temporal o el mensaje normal
                if (feedbackTimer > 0f &&
                    feedbackTarget == closestObject)
                {
                    interactionText.text = feedbackMessage;
                }
                else
                {
                    interactionText.text =
                        GetInteractionMessage(closestObject);
                }
            }
        }
    }

    //Devolver el texto de interaccion segun el objeto y su estado
    string GetInteractionMessage(GameObject target)
    {
        EnergyGenerator generator =
            target.GetComponent<EnergyGenerator>();

        if (generator != null)
        {
            if (generator.hasEnergy)
            {
                return "[E] ABSORB ENERGY";
            }

            return "GENERATOR EMPTY";
        }

        EnergyDoor door = target.GetComponent<EnergyDoor>();

        if (door != null)
        {
            if (door.IsPowered())
            {
                return "[E] RECOVER ENERGY";
            }

            //Mensaje especial para la compuerta de salida
            if (target.name == "ExitShaftControl")
            {
                return "[E] OPEN EXIT SHAFT";
            }

            return "[E] OPEN DOOR";
        }

        EnergyPlatform platform = target.GetComponentInParent<EnergyPlatform>();


        if (platform != null)
        {
            if (platform.isPowered)
            {
                return "[E] RECOVER ENERGY";
            }

            //Distinguir el ascensor por el nombre del objeto
            if (target.name.Contains("Elevator"))
            {
                return "[E] ACTIVATE ELEVATOR";
            }

            return "[E] ACTIVATE PLATFORM";
        }

        MachineSwitch machine =
            target.GetComponent<MachineSwitch>();

        if (machine != null)
        {
            if (machine.IsActive())
            {
                return "[E] RECOVER ENERGY";
            }

            return "[E] ACTIVATE MACHINE";
        }

        //Mostrar la interaccion del cristal
        LaserMirror mirror = target.GetComponentInParent<LaserMirror>();

        if (mirror != null)
        {
            return "[E] ROTATE MIRROR";
        }

        return "[E] INTERACT";
    }

    //Comprobar si podemos interactuar
    //Devuelve un mensaje de error o null si todo esta bien
    string GetWarning(GameObject target)
    {
        EnergyGenerator generator =
            target.GetComponent<EnergyGenerator>();

        if (generator != null)
        {
            if (!generator.hasEnergy)
            {
                return "GENERATOR EMPTY";
            }

            if (battery.HasEnergy())
            {
                return "BATTERY FULL";
            }

            return null;
        }

        //Comprobar el estado de las maquinas que utilizan energia
        bool isPowered = false;
        bool usesEnergy = false;

        EnergyDoor door = target.GetComponent<EnergyDoor>();

        EnergyPlatform platform = target.GetComponentInParent<EnergyPlatform>();

        MachineSwitch machine = target.GetComponent<MachineSwitch>();

        if (door != null)
        {
            isPowered = door.IsPowered();
            usesEnergy = true;
        }
        else if (platform != null)
        {
            isPowered = platform.isPowered;
            usesEnergy = true;
        }
        else if (machine != null)
        {
            isPowered = machine.IsActive();
            usesEnergy = true;
        }

        //Si el objeto no utiliza energia, no necesita comprobaciones
        if (!usesEnergy)
        {
            return null;
        }

        //No podemos activar una maquina sin energia en la bateria
        if (!isPowered && !battery.HasEnergy())
        {
            return "NOT ENOUGH ENERGY";
        }

        //No podemos recuperar energia con la bateria llena
        if (isPowered && battery.HasEnergy())
        {
            return "BATTERY FULL";
        }

        //No hay ningun problema, permitimos la interaccion
        return null;
    }
}