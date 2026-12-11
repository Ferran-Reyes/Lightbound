using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialObjectives : MonoBehaviour
{
    //Objetos necesarios para completar el tutorial
    public EnergyGenerator generator;
    public EnergyDoor doorControl;

    //Movimiento necesario para completar cada control
    public float requiredMovement = 1.5f;
    public float requiredMouseMovement = 75f;

    private GameManager gameManager;
    private Transform player;

    //Scripts que vamos a activar o bloquear durante el tutorial
    private PlayerMovement playerMovement;
    private PlayerInteraction playerInteraction;
    private CameraFollow cameraFollow;

    //Datos para comprobar el movimiento y la camara
    private Vector3 startPosition;
    private float mouseMovement = 0f;

    //Paso actual del tutorial
    private int tutorialStep = 0;

    void Start()
    {
        //Obtener el jugador y sus scripts desde GameManager
        gameManager = FindAnyObjectByType<GameManager>();

        if (gameManager == null || gameManager.playerController == null)
        {
            return;
        }

        player = gameManager.playerController.transform;

        playerMovement = player.GetComponent<PlayerMovement>();
        playerInteraction = player.GetComponent<PlayerInteraction>();
        cameraFollow = gameManager.GetComponentInChildren<CameraFollow>();

        startPosition = player.position;

        //Configurar los controles y mostrar la primera instruccion
        UpdateControls();
        UpdateObjective();
    }

    void Update()
    {
        if (player == null || Time.timeScale == 0f)
        {
            return;
        }

        //PASO 0: Aprender a mover al personaje
        if (tutorialStep == 0)
        {
            Vector3 movement = player.position - startPosition;

            //Ignorar el movimiento vertical
            movement.y = 0f;

            if (movement.magnitude >= requiredMovement)
            {
                NextStep();
            }
        }

        //PASO 1: Detectar que el jugador mueve la camara
        else if (tutorialStep == 1)
        {
            if (Mouse.current != null &&
                Mouse.current.rightButton.isPressed)
            {
                //Acumular el movimiento del raton
                mouseMovement += Mouse.current.delta.ReadValue().magnitude;

                //Avanzar cuando haya girado suficientemente la camara
                if (mouseMovement >= requiredMouseMovement)
                {
                    NextStep();
                }
            }
        }

        //PASO 2: Absorber energia del generador
        else if (tutorialStep == 2)
        {
            if (generator != null && !generator.hasEnergy)
            {
                NextStep();
            }
        }

        //PASO 3: Transferir energia para abrir la puerta
        else if (tutorialStep == 3)
        {
            if (doorControl != null && doorControl.IsPowered())
            {
                NextStep();
            }
        }
    }

    //Avanzar al siguiente paso del tutorial
    void NextStep()
    {
        tutorialStep++;

        //Actualizar los controles disponibles y el objetivo
        UpdateControls();
        UpdateObjective();
    }

    //Bloquear o desbloquear controles segun el paso actual
    void UpdateControls()
    {
        if (playerMovement != null)
        {
            //Bloquear movimiento solo durante el paso de camara
            playerMovement.canMove = tutorialStep != 1;
        }

        if (cameraFollow != null)
        {
            //Desbloquear la camara desde el segundo paso
            cameraFollow.canRotate = tutorialStep >= 1;
        }

        if (playerInteraction != null)
        {
            //Permitir interacciones despues de aprender los controles
            playerInteraction.canInteract = tutorialStep >= 2;
        }
    }

    //Mostrar la instruccion correspondiente en pantalla
    void UpdateObjective()
    {
        if (gameManager == null || gameManager.objectiveText == null)
        {
            return;
        }

        switch (tutorialStep)
        {
            case 0:
                gameManager.objectiveText.text = "Move with WASD";
                break;

            case 1:
                gameManager.objectiveText.text = "Hold Right Mouse Button and move the mouse";
                break;

            case 2:
                gameManager.objectiveText.text = "Find generator: press E";
                break;

            case 3:
                gameManager.objectiveText.text = "Power the door with E";
                break;

            case 4:
                gameManager.objectiveText.text = "Go through the exit";
                break;
        }
    }

    //Restaurar todos los controles al abandonar el tutorial
    void OnDestroy()
    {
        if (playerMovement != null)
        {
            playerMovement.canMove = true;
        }

        if (cameraFollow != null)
        {
            cameraFollow.canRotate = true;
        }

        if (playerInteraction != null)
        {
            playerInteraction.canInteract = true;
        }

        //Limpiar el objetivo del tutorial
        if (gameManager != null && gameManager.objectiveText != null)
        {
            gameManager.objectiveText.text = "";
        }
    }
}