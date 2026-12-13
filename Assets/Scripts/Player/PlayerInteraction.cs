using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerInteraction : MonoBehaviour
{
    //Distancia de interaccion y texto de la interfaz
    public float interactionDistance = 1.5f;

    //Permite o bloquea las interacciones con E
    public bool canInteract = true;
    public TextMeshProUGUI interactionText;

    //Efecto visual de transferencia de energia
    public EnergyTransferVFX energyTransferVFX;

    //Sonidos de transferencia de energia
    public AudioSource energyAudioSource;
    public AudioClip absorbEnergyClip;
    public AudioClip giveEnergyClip;

    private PlayerBattery battery;

    //Datos del mensaje temporal de aviso
    private float feedbackTimer = 0f;
    private string feedbackMessage;
    private GameObject feedbackTarget;

    //Evitar otras interacciones durante la transferencia
    private bool isAbsorbing = false;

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

        //Interactuar si pulsamos E y no estamos transfiriendo energia
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame &&
            closestObject != null &&
            !isAbsorbing)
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

                LaserEmitter emitter = closestObject.GetComponentInParent<LaserEmitter>();

                //Ejecutar la interaccion correspondiente
                //Las maquinas utilizan la animacion y los efectos de energia
                if (generator != null)
                {
                    StartCoroutine(TransferEnergy(closestObject,
                        () => generator.Interact(battery)));
                }
                else if (machine != null)
                {
                    StartCoroutine(TransferEnergy(closestObject,
                        () => machine.Interact(battery)));
                }
                else if (door != null)
                {
                    StartCoroutine(TransferEnergy(closestObject,
                        () => door.Interact(battery)));
                }
                else if (platform != null)
                {
                    StartCoroutine(TransferEnergy(closestObject,
                        () => platform.Interact(battery)));
                }
                //Girar el cristal reflectante sin transferir energia
                else if (mirror != null)
                {
                    mirror.Interact();
                }
                else if (emitter != null)
                {
                    StartCoroutine(TransferEnergy(closestObject,
                        () => emitter.Interact(battery)));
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

        //Mostrar el mensaje segun el estado del emisor
        LaserEmitter emitter = target.GetComponentInParent<LaserEmitter>();

        if (emitter != null)
        {
            if (emitter.isPowered)
            {
                return "[E] RECOVER ENERGY";
            }

            return "[E] ACTIVATE LASER";
        }

        return "[E] INTERACT";
    }

    //Comprobar si podemos interactuar
    //Devuelve un mensaje de error o null si todo esta bien
    string GetWarning(GameObject target)
    {
        EnergyGenerator generator = target.GetComponent<EnergyGenerator>();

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

        LaserEmitter emitter = target.GetComponentInParent<LaserEmitter>();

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
        else if (emitter != null)
        {
            isPowered = emitter.isPowered;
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

    //Transferir energia durante la animacion
    IEnumerator TransferEnergy(GameObject target, System.Action interaction)
    {
        //Bloquear otras interacciones
        isAbsorbing = true;

        //Comprobar si entregamos o recuperamos energia
        bool isGivingEnergy = battery.HasEnergy();

        PlayerAnimation playerAnimation =
            GetComponent<PlayerAnimation>();

        //Reproducir la animacion de los brazos
        if (playerAnimation != null)
        {
            playerAnimation.PlayAbsorbEnergy();
        }

        //Esperar antes de iniciar las particulas
        yield return new WaitForSeconds(0.15f);

        if (target != null)
        {
            //Obtener las posiciones del robot y de la maquina
            Vector3 playerPosition =
                transform.position + Vector3.up * 0.2f;

            Vector3 targetPosition = target.transform.position;

            //Obtener el punto de la maquina mas cercano al robot
            Collider targetCollider = target.GetComponent<Collider>();

            if (targetCollider != null)
            {
                targetPosition =
                    targetCollider.ClosestPoint(playerPosition);
            }

            //Cambiar la direccion de las particulas segun la interaccion
            if (energyTransferVFX != null)
            {
                if (isGivingEnergy)
                {
                    //Enviar energia desde el robot hacia la maquina
                    energyTransferVFX.PlayTransfer(
                        playerPosition, targetPosition);
                }
                else
                {
                    //Absorber energia desde la maquina hacia el robot
                    energyTransferVFX.PlayTransfer(
                        targetPosition, playerPosition);
                }
            }

            //Reproducir el sonido correspondiente a la transferencia
            if (energyAudioSource != null)
            {
                AudioClip clip = isGivingEnergy
                    ? giveEnergyClip : absorbEnergyClip;

                if (clip != null)
                {
                    energyAudioSource.PlayOneShot(clip);
                }
            }
        }

        //Esperar a que termine el flujo de energia
        yield return new WaitForSeconds(0.6f);

        //Ejecutar la interaccion cuando termina la transferencia
        if (target != null)
        {
            interaction.Invoke();
        }

        //Esperar a que termine la animacion
        yield return new WaitForSeconds(0.45f);

        //Volver a permitir las interacciones
        isAbsorbing = false;
    }
}