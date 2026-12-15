using TMPro;
using UnityEngine;

public class LaserTutorialObjectives : MonoBehaviour
{
    // Referencias del tutorial
    public EnergyGenerator generator;
    public LaserEmitter firstEmitter;
    public LaserEmitter secondEmitter;
    public LaserDoor laserDoor;
    public EnergyDoor exitDoor;

    // Nombre del texto de objetivos en la UI
    public string objectiveTextName = "ObjectiveText";

    private TextMeshProUGUI objectiveText;

    // Pasos del tutorial en orden fijo
    private enum TutorialStep
    {
        AbsorbGeneratorEnergy,
        PowerFirstEmitter,
        RotateMirror,
        RecoverPreviousEmitterEnergy,
        OpenExitDoor,
        ReachExit
    }

    private TutorialStep currentStep = TutorialStep.AbsorbGeneratorEnergy;

    void Start()
    {
        // Buscar el texto de objetivos dentro del GameManager
        GameManager gameManager = FindAnyObjectByType<GameManager>();

        if (gameManager != null)
        {
            TextMeshProUGUI[] texts = gameManager.GetComponentsInChildren<TextMeshProUGUI>(true);

            foreach (TextMeshProUGUI text in texts)
            {
                if (text.gameObject.name == objectiveTextName)
                {
                    objectiveText = text;
                    break;
                }
            }
        }

        UpdateObjectiveText();
    }

    void Update()
    {
        if (objectiveText == null)
        {
            return;
        }

        switch (currentStep)
        {
            case TutorialStep.AbsorbGeneratorEnergy:
                {
                    // Cuando el generador ya no tiene energía, significa que el jugador la absorbió
                    if (generator != null && !generator.hasEnergy)
                    {
                        currentStep = TutorialStep.PowerFirstEmitter;
                    }
                    break;
                }

            case TutorialStep.PowerFirstEmitter:
                {
                    // Cuando el primer emisor ya está alimentado, pasamos al espejo
                    if (firstEmitter != null && firstEmitter.isPowered)
                    {
                        currentStep = TutorialStep.RotateMirror;
                    }
                    break;
                }

            case TutorialStep.RotateMirror:
                {
                    // Cuando el segundo láser llega a la puerta, ya se ha resuelto lo del espejo
                    if (IsSecondLaserConnected())
                    {
                        currentStep = TutorialStep.RecoverPreviousEmitterEnergy;
                    }
                    break;
                }

            case TutorialStep.RecoverPreviousEmitterEnergy:
                {
                    // Cuando el primer emisor deja de estar alimentado,
                    // significa que el jugador recuperó esa energía
                    if (firstEmitter != null && !firstEmitter.isPowered)
                    {
                        currentStep = TutorialStep.OpenExitDoor;
                    }
                    break;
                }

            case TutorialStep.OpenExitDoor:
                {
                    // Cuando la puerta final recibe energía, ya toca salir
                    if (exitDoor != null && exitDoor.IsPowered())
                    {
                        currentStep = TutorialStep.ReachExit;
                    }
                    break;
                }

            case TutorialStep.ReachExit:
                {
                    // Último mensaje, ya no cambia
                    break;
                }
        }

        UpdateObjectiveText();
    }

    bool IsSecondLaserConnected()
    {
        if (laserDoor == null || secondEmitter == null)
        {
            return false;
        }

        // Primer receptor
        if (laserDoor.receiver != null)
        {
            if (laserDoor.receiver.HasEmitter(secondEmitter))
            {
                return true;
            }
        }

        // Segundo receptor
        if (laserDoor.secondReceiver != null)
        {
            if (laserDoor.secondReceiver.HasEmitter(secondEmitter))
            {
                return true;
            }
        }

        return false;
    }

    void UpdateObjectiveText()
    {
        if (objectiveText == null)
        {
            return;
        }

        switch (currentStep)
        {
            case TutorialStep.AbsorbGeneratorEnergy:
                {
                    objectiveText.text = "Absorb energy from the generator";
                    break;
                }

            case TutorialStep.PowerFirstEmitter:
                {
                    objectiveText.text = "Use the energy to power the laser emitter";
                    break;
                }

            case TutorialStep.RotateMirror:
                {
                    objectiveText.text = "Rotate the mirror to redirect the laser";
                    break;
                }

            case TutorialStep.RecoverPreviousEmitterEnergy:
                {
                    objectiveText.text = "Recover the energy from the previous emitter";
                    break;
                }

            case TutorialStep.OpenExitDoor:
                {
                    objectiveText.text = "Use the recovered energy to open the exit door";
                    break;
                }

            case TutorialStep.ReachExit:
                {
                    objectiveText.text = "Reach the exit";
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