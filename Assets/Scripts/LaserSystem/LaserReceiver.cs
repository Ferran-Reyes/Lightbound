using System.Collections.Generic;
using UnityEngine;

public class LaserReceiver : MonoBehaviour
{
    //Colores del receptor segun su estado
    public Color inactiveColor = Color.red;
    public Color activeColor = Color.green;

    //Referencias al modelo y sus materiales
    public Renderer receiverRenderer;
    public Material inactiveMaterial;
    public Material activeMaterial;

    //Emisores que estan enviando energia al receptor
    private HashSet<LaserEmitter> activeEmitters =
        new HashSet<LaserEmitter>();

    void Awake()
    {
        //Obtener el Renderer si no esta asignado
        if (receiverRenderer == null)
        {
            receiverRenderer = GetComponent<Renderer>();
        }

        UpdateColor();
    }

    //Detectar cuando un laser llega o deja de llegar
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

    public bool HasEmitter(LaserEmitter emitter)
    {
        return activeEmitters.Contains(emitter);
    }

    //Actualizar el aspecto del receptor
    void UpdateColor()
    {
        if (receiverRenderer == null)
        {
            return;
        }

        //Cambiar el material segun el estado del receptor
        if (inactiveMaterial != null && activeMaterial != null)
        {
            receiverRenderer.sharedMaterial =
                IsActive() ? activeMaterial : inactiveMaterial;
        }
        else
        {
            //Mantener el sistema anterior para los receptores antiguos
            receiverRenderer.material.color =
                IsActive() ? activeColor : inactiveColor;
        }
    }
}