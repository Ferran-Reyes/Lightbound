using System.Collections.Generic;
using UnityEngine;

public class LaserEmitter : MonoBehaviour
{
    //Configuracion del laser
    public Transform firePoint;
    public float maxDistance = 50f;
    public int maxReflections = 10;
    public bool isPowered = false;
    //Luz indicadora del estado del emisor
    public Light emitterLight;

    private LineRenderer lineRenderer;

    //Receptor alcanzado actualmente
    private LaserReceiver currentReceiver;

    //Lista de puntos que forman el recorrido del laser
    private List<Vector3> laserPoints = new List<Vector3>();

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    void LateUpdate()
    {
        //Actualizar el laser solo si tiene energia
        lineRenderer.enabled = isPowered;

        //Encender o apagar la luz segun la energia del emisor
        if (emitterLight != null)
        {
            emitterLight.enabled = isPowered;
        }

        if (!isPowered)
        {
            UpdateReceiver(null);
            return;
        }

        UpdateLaser();
    }

    void UpdateLaser()
    {
        //Posicion, direccion y distancia inicial del laser
        Vector3 origin = firePoint.position;
        Vector3 direction = firePoint.forward;
        float remainingDistance = maxDistance;

        LaserReceiver detectedReceiver = null;

        laserPoints.Clear();
        laserPoints.Add(origin);

        //Calcular el recorrido del laser y sus posibles rebotes
        for (int i = 0; i <= maxReflections; i++)
        {
            if (GetLaserHit(origin, direction, remainingDistance,
                out RaycastHit hit))
            {
                laserPoints.Add(hit.point);
                remainingDistance -= hit.distance;

                //Comprobar si el laser alcanza un receptor
                detectedReceiver = hit.collider.GetComponentInParent<LaserReceiver>();

                if (detectedReceiver != null)
                {
                    break;
                }

                LaserMirror mirror = hit.collider.GetComponentInParent<LaserMirror>();

                //Detener el laser si no golpea un cristal
                //o alcanza el limite de rebotes
                if (mirror == null || i == maxReflections)
                {
                    break;
                }

                //Calcular la direccion del rebote
                direction = Vector3.Reflect(direction, hit.normal);

                //Evitar detectar inmediatamente el mismo cristal
                origin = hit.point + direction * 0.01f;
                remainingDistance -= 0.01f;

                if (remainingDistance <= 0f)
                {
                    break;
                }
            }
            else
            {
                //Completar la distancia restante
                laserPoints.Add(origin + direction * remainingDistance);
                break;
            }
        }

        //Actualizar el estado del receptor
        UpdateReceiver(detectedReceiver);

        //Dibujar el recorrido completo del laser
        lineRenderer.positionCount = laserPoints.Count;

        for (int i = 0; i < laserPoints.Count; i++)
        {
            lineRenderer.SetPosition(i, laserPoints[i]);
        }
    }

    //Buscar el impacto valido mas cercano
    bool GetLaserHit(Vector3 origin, Vector3 direction, float distance, out RaycastHit closestHit)
    {
        RaycastHit[] hits = Physics.RaycastAll(origin, direction, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        closestHit = new RaycastHit();
        float closestDistance = Mathf.Infinity;
        bool foundHit = false;

        foreach (RaycastHit hit in hits)
        {
            LaserMirror mirror = hit.collider.GetComponentInParent<LaserMirror>();

            //Ignorar los cristales paralelos al laser
            if (mirror != null)
            {
                float angle = Mathf.Abs(Vector3.Dot(direction, mirror.transform.forward));

                if (angle < 0.02f)
                {
                    continue;
                }
            }

            //Guardar el impacto valido mas cercano
            if (hit.distance < closestDistance)
            {
                closestDistance = hit.distance;
                closestHit = hit;
                foundHit = true;
            }
        }

        return foundHit;
    }

    //Activar el nuevo receptor y desactivar el anterior
    void UpdateReceiver(LaserReceiver newReceiver)
    {
        if (currentReceiver == newReceiver)
        {
            return;
        }

        if (currentReceiver != null)
        {
            currentReceiver.SetLaserActive(this, false);
        }

        currentReceiver = newReceiver;

        if (currentReceiver != null)
        {
            currentReceiver.SetLaserActive(this, true);
        }
    }

    //Desactivar el receptor si se desactiva el emisor
    void OnDisable()
    {
        UpdateReceiver(null);

        if (lineRenderer != null)
        {
            lineRenderer.enabled = false;
        }
    }

    //Transferir energia entre el robot y el emisor
    public void Interact(PlayerBattery battery)
    {
        if (!isPowered)
        {
            //Activar el emisor utilizando la energia del robot
            if (battery.UseEnergy())
            {
                isPowered = true;
            }
        }
        else
        {
            //Recuperar la energia almacenada en el emisor
            if (battery.StoreEnergy())
            {
                isPowered = false;
            }
        }
    }
}