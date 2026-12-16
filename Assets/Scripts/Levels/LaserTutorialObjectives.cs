using TMPro;
using UnityEngine;

public class LaserTutorialObjectives : MonoBehaviour
{
    //Referencias del tutorial
    public EnergyGenerator generator;
    public LaserEmitter firstEmitter;
    public LaserEmitter secondEmitter;
    public LaserMirror mirror;
    public LaserDoor laserDoor;
    public EnergyDoor exitDoor;

    public string objectiveTextName = "ObjectiveText";

    private TextMeshProUGUI objectiveText;
    private Quaternion initialMirrorRotation;
    private bool mirrorRotated = false;
    private float laserTimer = 0f;

    //Paso actual del tutorial
    private int currentStep = 0;

    void Start()
    {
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
    }

    void Update()
    {
        if (objectiveText == null)
        {
            return;
        }

        switch (currentStep)
        {
            case 0:

                objectiveText.text =
                    "Absorb energy from the generator";

                if (!generator.hasEnergy)
                {
                    currentStep = 1;
                }

                break;

            case 1:

                objectiveText.text =
                    "Use the energy to power the laser emitter";

                if (firstEmitter.isPowered)
                {
                    initialMirrorRotation = mirror.transform.localRotation;
                    currentStep = 2;
                }

                break;

            case 2:

                objectiveText.text =
                    "Rotate the mirror to redirect the laser";

                //Comprobar que el jugador ha girado el espejo
                if (Quaternion.Angle(initialMirrorRotation,
                    mirror.transform.localRotation) > 1f)
                {
                    mirrorRotated = true;
                }

                //Comprobar que el segundo laser llega al receptor
                if (mirrorRotated && IsSecondLaserConnected())
                {
                    laserTimer += Time.deltaTime;

                    if (laserTimer >= 0.3f)
                    {
                        currentStep = 3;
                    }
                }
                else
                {
                    laserTimer = 0f;
                }

                break;

            case 3:

                objectiveText.text =
                    "Recover energy from the emitter in the previous room";

                if (!firstEmitter.isPowered)
                {
                    currentStep = 4;
                }

                break;

            case 4:

                objectiveText.text =
                    "Use the recovered energy to open the exit door";

                if (exitDoor.IsPowered())
                {
                    currentStep = 5;
                }

                break;

            case 5:

                objectiveText.text = "Reach the exit";

                break;
        }
    }

    bool IsSecondLaserConnected()
    {
        //Comprobar los dos receptores de la puerta
        if (laserDoor.receiver != null)
        {
            if (laserDoor.receiver.HasEmitter(secondEmitter))
            {
                return true;
            }
        }

        if (laserDoor.secondReceiver != null)
        {
            if (laserDoor.secondReceiver.HasEmitter(secondEmitter))
            {
                return true;
            }
        }

        return false;
    }

    void OnDestroy()
    {
        if (objectiveText != null)
        {
            objectiveText.text = "";
        }
    }
}