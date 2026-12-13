using UnityEngine;

public class ControlPanelVisual : MonoBehaviour
{
    //Indicadores del panel
    public Renderer redIndicator;
    public Renderer greenIndicator;

    //Materiales de los indicadores
    public Material redMaterial;
    public Material greenMaterial;
    public Material offMaterial;

    //Configuracion de la palanca
    public Transform lever;
    public Vector3 leverRotation = new Vector3(60f, 0f, 0f);
    public float rotationSpeed = 180f;

    private Quaternion inactiveRotation;
    private Quaternion activeRotation;

    //Referencias a las maquinas
    private EnergyDoor energyDoor;
    private EnergyPlatform energyPlatform;

    void Start()
    {
        energyDoor = GetComponentInParent<EnergyDoor>();
        energyPlatform = GetComponentInParent<EnergyPlatform>();

        //Guardar las rotaciones de la palanca
        if (lever != null)
        {
            inactiveRotation = lever.localRotation;
            activeRotation = inactiveRotation *
                Quaternion.Euler(leverRotation);
        }
    }

    void Update()
    {
        bool isPowered = false;

        //Comprobar el estado de energia de la maquina
        if (energyDoor != null)
        {
            isPowered = energyDoor.IsPowered();
        }
        else if (energyPlatform != null)
        {
            isPowered = energyPlatform.isPowered;
        }

        //Actualizar los indicadores
        redIndicator.sharedMaterial =
            isPowered ? offMaterial : redMaterial;

        greenIndicator.sharedMaterial =
            isPowered ? greenMaterial : offMaterial;

        //Mover la palanca segun el estado de energia
        if (lever != null)
        {
            Quaternion targetRotation =
                isPowered ? activeRotation : inactiveRotation;

            lever.localRotation = Quaternion.RotateTowards(
                lever.localRotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }
}