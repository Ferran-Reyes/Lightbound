using UnityEngine;

public class LaserMirror : MonoBehaviour
{
    //Grados que gira el cristal al interactuar
    public float rotationAngle = 45f;

    //Velocidad de rotacion del cristal
    public float rotationSpeed = 180f;

    private Quaternion targetRotation;

    void Start()
    {
        targetRotation = transform.rotation;
    }

    void Update()
    {
        //Girar suavemente hacia la rotacion objetivo
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    public void Interact()
    {
        //Cambiar la orientacion del cristal
        targetRotation *= Quaternion.Euler(0, rotationAngle, 0);
    }
}