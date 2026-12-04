using UnityEngine;

public class EnergyGenerator : MonoBehaviour
{
    //Indica si el generador tiene energia
    public bool hasEnergy = true;

    //Luces conectadas al generador
    public Light[] connectedLights;
    //Luz de emergencia
    public Light exitLight;

    private Renderer generatorRenderer;

    void Start()
    {
        generatorRenderer = GetComponent<Renderer>();
        UpdateColor();
        UpdateLights();
    }

    //Absorber energia del generador
    public void Interact(PlayerBattery battery)
    {
        //Si el generador esta vacio no se puede absorber energia
        if (!hasEnergy || battery == null)
        {
            return;
        }

        //Intentar guardar la energia en el robot
        if (battery.StoreEnergy())
        {
            hasEnergy = false;
            UpdateColor();
            UpdateLights();
        }
    }

    //Cambiar el color segun su estado
    void UpdateColor()
    {
        if (generatorRenderer != null)
        {
            if (hasEnergy)
                generatorRenderer.material.color = Color.yellow;
            else
                generatorRenderer.material.color = Color.gray;
        }
    }

    //Encender o apagar las luces conectadas
    void UpdateLights()
    {
        foreach (Light roomLight in connectedLights)
        {
            if (roomLight != null)
                roomLight.enabled = hasEnergy;
        }

        //Encender la luz de emergencia al cortar la energia
        if (exitLight != null)
        {
            exitLight.enabled = !hasEnergy;
        }
    }
}