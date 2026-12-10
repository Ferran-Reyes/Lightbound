using System.Collections.Generic;
using UnityEngine;

public class LaserReceiver : MonoBehaviour
{
    //Colores segun el estado del receptor
    public Color inactiveColor = Color.red;
    public Color activeColor = Color.green;

    private Renderer receiverRenderer;

    //Emisores que estan alcanzando el receptor
    //HashSet para permitir que un mismo receptor pueda recibir láseres de varios emisores sin que se registren duplicados
    private HashSet<LaserEmitter> activeEmitters = new HashSet<LaserEmitter>();

    void Awake()
    {
        receiverRenderer = GetComponent<Renderer>();
        UpdateColor();
    }

    //Registrar o eliminar un laser del receptor
    public void SetLaserActive(LaserEmitter emitter, bool active)
    {
        if (active)
        {
            activeEmitters.Add(emitter);
        }
        else
        {
            activeEmitters.Remove(emitter);
        }

        UpdateColor();
    }

    //Comprobar si el receptor esta recibiendo algun laser
    public bool IsActive()
    {
        return activeEmitters.Count > 0;
    }

    void UpdateColor()
    {
        if (receiverRenderer != null)
        {
            receiverRenderer.material.color = IsActive() ? activeColor : inactiveColor;
        }
    }
}