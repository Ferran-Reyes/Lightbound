using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRotation : MonoBehaviour
{
    //Referencias
    public Transform playerCamera;
    public Animator animator;
    public Transform head;
    public Transform antenna;

    //Velocidades de rotacion
    public float rotationSpeed = 10f;
    public float headRotationSpeed = 15f;
    public float rotationOffset = 0f;

    private Quaternion initialHeadRotation;
    private Quaternion initialAntennaRotation;
    private Vector3 initialAntennaPosition;

    private float headAngle = 0f;

    void Start()
    {
        if (head != null)
        {
            initialHeadRotation = head.localRotation;
        }

        if (antenna != null)
        {
            initialAntennaRotation = antenna.localRotation;
            initialAntennaPosition = antenna.localPosition;
        }
    }

    void LateUpdate()
    {
        if (playerCamera == null || Time.timeScale == 0f || CameraSequence.IsPlaying)
        {
            return;
        }

        RotateBody();
        RotateHead();
    }

    void RotateBody()
    {
        if (Keyboard.current == null || animator == null || !animator.GetBool("IsMoving"))
        {
            return;
        }

        //Obtener la direccion de movimiento
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.wKey.isPressed)
        {
            vertical += 1f;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            vertical -= 1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            horizontal += 1f;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            horizontal -= 1f;
        }

        //Movimiento relativo a la camara
        Vector3 forward = playerCamera.forward;
        Vector3 right = playerCamera.right;

        forward.y = 0f;
        right.y = 0f;

        Vector3 direction = forward.normalized * vertical + right.normalized * horizontal;

        //Girar el cuerpo hacia donde se desplaza
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction.normalized) * Quaternion.Euler(0f, rotationOffset, 0f);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    void RotateHead()
    {
        if (head == null)
        {
            return;
        }

        //Respetar las animaciones especiales del robot
        if (animator != null)
        {
            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

            if (state.IsName("IdleAction") || state.IsName("AbsorbEnergy"))
            {
                return;
            }
        }

        //Direccion horizontal de la camara
        Vector3 lookDirection = playerCamera.forward;
        lookDirection.y = 0f;

        if (lookDirection.sqrMagnitude < 0.01f)
        {
            return;
        }

        float targetAngle = Vector3.SignedAngle(transform.forward, lookDirection.normalized, Vector3.up);

        headAngle = Mathf.LerpAngle(headAngle, targetAngle, headRotationSpeed * Time.deltaTime);

        //Girar la cabeza independientemente del cuerpo
        Vector3 localAxis = head.parent.InverseTransformDirection(Vector3.up);

        Quaternion headRotation = Quaternion.AngleAxis(headAngle, localAxis);

        head.localRotation = headRotation * initialHeadRotation;

        //Mover la antena junto con la cabeza
        if (antenna != null && antenna.parent == head.parent)
        {
            antenna.localRotation = headRotation * initialAntennaRotation;

            antenna.localPosition = head.localPosition + headRotation * (initialAntennaPosition - head.localPosition);
        }
    }
}