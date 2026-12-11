using UnityEngine;

public class PlayerRotation : MonoBehaviour
{
    //Referencias y velocidad de giro
    public Transform playerCamera;
    public Animator animator;
    public float rotationSpeed = 10f;

    //Corregir la orientacion inicial del modelo
    public float rotationOffset = 0f;

    void LateUpdate()
    {
        if (playerCamera == null || Time.timeScale == 0f)
        {
            return;
        }

        //Girar el robot solamente cuando se mueve
        if (animator == null || !animator.GetBool("IsMoving"))
        {
            return;
        }

        //Obtener la direccion horizontal de la camara
        Vector3 direction = playerCamera.forward;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            targetRotation *= Quaternion.Euler(0, rotationOffset, 0);

            //Girar suavemente hacia la direccion objetivo
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}