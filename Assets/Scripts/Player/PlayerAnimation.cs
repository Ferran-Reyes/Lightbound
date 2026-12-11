using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimation : MonoBehaviour
{
    //Referencias al Animator y al movimiento
    public Animator animator;
    public PlayerMovement playerMovement;

    //Tiempo de espera para la animacion especial
    public float idleTime = 10f;
    private float idleTimer = 0f;

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        bool isMoving = false;

        //Comprobar si el jugador puede moverse
        if (Keyboard.current != null &&
            playerMovement.canMove &&
            playerMovement.enabled)
        {
            isMoving = Keyboard.current.wKey.isPressed ||
                       Keyboard.current.aKey.isPressed ||
                       Keyboard.current.sKey.isPressed ||
                       Keyboard.current.dKey.isPressed;
        }

        animator.SetBool("IsMoving", isMoving);

        //Reiniciar el contador si el jugador se mueve
        if (isMoving)
        {
            idleTimer = 0f;
            animator.ResetTrigger("PlayIdleAction");
            return;
        }

        //Contar el tiempo solamente durante el estado Idle
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Idle") &&
            !animator.IsInTransition(0))
        {
            idleTimer += Time.deltaTime;

            //Reproducir la animacion especial
            if (idleTimer >= idleTime)
            {
                animator.SetTrigger("PlayIdleAction");
                idleTimer = 0f;
            }
        }
        else
        {
            idleTimer = 0f;
        }
    }

    //Reproducir la animacion de absorber energia
    public void PlayAbsorbEnergy()
    {
        idleTimer = 0f;

        animator.ResetTrigger("PlayIdleAction");
        animator.SetTrigger("PlayAbsorbEnergy");
    }
}