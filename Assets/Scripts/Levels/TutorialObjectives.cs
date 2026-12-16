using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialObjectives : MonoBehaviour
{
    //Referencias del tutorial
    public EnergyGenerator generator;
    public EnergyDoor doorControl;

    //Movimiento necesario para completar cada paso
    public float requiredMovement = 1f;
    public float requiredMouseMovement = 30f;

    public string objectiveTextName = "ObjectiveText";

    private TextMeshProUGUI objectiveText;
    private Transform player;
    private PlayerInteraction playerInteraction;

    private Vector3 startPosition;
    private float mouseMovement = 0f;
    private int tutorialStep = 0;

    void Start()
    {
        //Buscar las referencias del jugador
        PlayerMovement playerMovement =
            FindAnyObjectByType<PlayerMovement>();

        if (playerMovement != null)
        {
            player = playerMovement.transform;
            playerInteraction = player.GetComponent<PlayerInteraction>();
            startPosition = player.position;
        }

        //Buscar el texto de objetivos
        GameManager gameManager = FindAnyObjectByType<GameManager>();

        if (gameManager != null)
        {
            TextMeshProUGUI[] texts =
                gameManager.GetComponentsInChildren<TextMeshProUGUI>(true);

            foreach (TextMeshProUGUI text in texts)
            {
                if (text.gameObject.name == objectiveTextName)
                {
                    objectiveText = text;
                    break;
                }
            }
        }

        UpdateControls();
        UpdateObjective();
    }

    void Update()
    {
        if (player == null || objectiveText == null || Time.timeScale == 0f)
        {
            return;
        }

        switch (tutorialStep)
        {
            case 0:
                {
                    //Comprobar el movimiento del jugador
                    if (Vector3.Distance(startPosition, player.position)
                        >= requiredMovement)
                    {
                        NextStep();
                    }

                    break;
                }

            case 1:
                {
                    //Comprobar el movimiento de la camara
                    if (Mouse.current != null)
                    {
                        bool requireRightMouseButton =
                            CameraControlSettings.UseHoldRightMouseButton();

                        if (!requireRightMouseButton ||
                            Mouse.current.rightButton.isPressed)
                        {
                            mouseMovement +=
                                Mouse.current.delta.ReadValue().magnitude;
                        }

                        if (mouseMovement >= requiredMouseMovement)
                        {
                            NextStep();
                        }
                    }

                    break;
                }

            case 2:
                {
                    //Comprobar si ha absorbido la energia
                    if (!generator.hasEnergy)
                    {
                        NextStep();
                    }

                    break;
                }

            case 3:
                {
                    //Comprobar si ha activado la puerta
                    if (doorControl.IsPowered())
                    {
                        NextStep();
                    }

                    break;
                }
        }

        UpdateObjective();
    }

    void NextStep()
    {
        tutorialStep++;

        UpdateControls();
        UpdateObjective();
    }

    void UpdateControls()
    {
        //El movimiento y la camara siempre estan disponibles
        //La interaccion se desbloquea en el tercer paso
        if (playerInteraction != null)
        {
            playerInteraction.canInteract = tutorialStep >= 2;
        }
    }

    void UpdateObjective()
    {
        if (objectiveText == null)
        {
            return;
        }

        switch (tutorialStep)
        {
            case 0:
                {
                    objectiveText.text = "Move with WASD";
                    break;
                }

            case 1:
                {
                    //Mostrar el mensaje segun el modo de camara
                    if (CameraControlSettings.UseHoldRightMouseButton())
                    {
                        objectiveText.text = "Hold RMB and move mouse";
                    }
                    else
                    {
                        objectiveText.text = "Move mouse to rotate camera";
                    }

                    break;
                }

            case 2:
                {
                    objectiveText.text = "Find generator: press E";
                    break;
                }

            case 3:
                {
                    objectiveText.text = "Power the door with E";
                    break;
                }

            case 4:
                {
                    objectiveText.text = "Go through the exit";
                    break;
                }
        }
    }

    void OnDestroy()
    {
        if (objectiveText != null)
        {
            objectiveText.text = "";
        }
    }
}