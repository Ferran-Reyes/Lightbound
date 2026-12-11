using UnityEngine;
using System.Collections;

public class EnergyTransferVFX : MonoBehaviour
{
    //Configuracion de las particulas
    public ParticleSystem energyParticles;
    public int particleCount = 15;
    public float travelTime = 0.35f;
    public float spread = 0.25f;

    //Configuracion de las oleadas de energia
    public int burstCount = 5;
    public float burstInterval = 0.06f;

    //Configuracion de las particulas laterales
    public float sideChance = 0.4f;
    public float sideSpread = 0.6f;

    //Iniciar el efecto de transferencia
    public void PlayTransfer(Vector3 origin, Vector3 destination)
    {
        StopAllCoroutines();

        energyParticles.Stop(true,
            ParticleSystemStopBehavior.StopEmittingAndClear);

        energyParticles.Play();

        StartCoroutine(TransferParticles(origin, destination));
    }

    IEnumerator TransferParticles(Vector3 origin, Vector3 destination)
    {
        //Calcular la direccion lateral del flujo de energia
        Vector3 direction = (destination - origin).normalized;

        Vector3 sideDirection =
            Vector3.Cross(Vector3.up, direction).normalized;

        //Emitir varias oleadas de particulas
        for (int burst = 0; burst < burstCount; burst++)
        {
            for (int i = 0; i < particleCount; i++)
            {
                //Variar la posicion inicial de cada particula
                Vector3 startPosition =
                    origin + Random.insideUnitSphere * spread;

                float lifetime = Random.Range(
                    travelTime * 0.8f, travelTime);

                //Destino inicial de la particula
                Vector3 targetPosition = destination;

                //Desviar algunas particulas hacia los laterales
                if (Random.value < sideChance)
                {
                    float side = Random.Range(0.3f, sideSpread);

                    if (Random.value < 0.5f)
                    {
                        side = -side;
                    }

                    targetPosition += sideDirection * side;
                }

                ParticleSystem.EmitParams particle =
                    new ParticleSystem.EmitParams();

                particle.position = startPosition;
                particle.startLifetime = lifetime;
                particle.startSize = Random.Range(0.12f, 0.23f);

                //Calcular la velocidad para llegar al destino
                particle.velocity =
                    (targetPosition - startPosition) / lifetime;

                energyParticles.Emit(particle, 1);
            }

            //Esperar antes de emitir la siguiente oleada
            if (burst < burstCount - 1)
            {
                yield return new WaitForSeconds(burstInterval);
            }
        }
    }
}