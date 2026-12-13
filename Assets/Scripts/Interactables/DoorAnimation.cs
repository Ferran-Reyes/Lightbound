using UnityEngine;

public class DoorAnimation : MonoBehaviour
{
    //Referencias al modelo, animacion y collider
    public GameObject doorModel;
    public AnimationClip openingClip;
    public Collider blockingCollider;

    //Velocidad de apertura y cierre
    public float animationSpeed = 1f;

    private float animationTime = 0f;

    void Start()
    {
        //Iniciar la puerta completamente cerrada
        openingClip.SampleAnimation(doorModel, 0f);
        blockingCollider.enabled = true;
    }

    //Actualizar la animacion segun el estado de la puerta
    public void SetOpen(bool isOpen)
    {
        float targetTime = isOpen ? openingClip.length : 0f;

        //Avanzar o retroceder en la animacion
        animationTime = Mathf.MoveTowards(
            animationTime,
            targetTime,
            animationSpeed * Time.deltaTime
        );

        openingClip.SampleAnimation(doorModel, animationTime);

        //Permitir el paso cuando la puerta este abierta
        blockingCollider.enabled =
            !isOpen || animationTime < openingClip.length;
    }
}