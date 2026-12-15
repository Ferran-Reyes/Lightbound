using UnityEngine;
using System.Collections;

public class CameraSequence : MonoBehaviour
{
    //Configuracion de la cinematica
    public Transform cameraPoint;
    public float transitionDuration = 0.7f;
    public float focusDuration = 2.2f;

    private bool hasPlayed = false;
    private bool requestedOpen;
    private float activationTimer;

    private CameraFollow cameraFollow;
    private PlayerMovement playerMovement;
    private PlayerInteraction playerInteraction;

    private Vector3 originalPosition;
    private Quaternion originalRotation;

    private bool previousCanMove;
    private bool previousCanInteract;
    private bool previousCameraEnabled;

    private static CameraSequence activeSequence;

    public static bool IsPlaying
    {
        get { return activeSequence != null; }
    }

    public bool CanOpen(bool isPowered)
    {
        requestedOpen = isPowered;

        if (!isPowered)
        {
            activationTimer = 0f;
            return false;
        }

        //Si ya se ha reproducido, abrir normalmente
        if (hasPlayed || cameraPoint == null)
        {
            return true;
        }

        //Evitar cinematicas simultaneas
        if (IsPlaying)
        {
            return false;
        }

        //Evitar activaciones accidentales al girar los espejos
        activationTimer += Time.deltaTime;

        if (activationTimer < 0.3f)
        {
            return false;
        }

        cameraFollow = FindAnyObjectByType<CameraFollow>();

        if (cameraFollow == null)
        {
            return true;
        }

        activeSequence = this;
        StartCoroutine(PlaySequence());

        return false;
    }

    IEnumerator PlaySequence()
    {
        playerMovement = FindAnyObjectByType<PlayerMovement>();
        playerInteraction = FindAnyObjectByType<PlayerInteraction>();

        //Guardar la posicion original de la camara
        originalPosition = cameraFollow.transform.position;
        originalRotation = cameraFollow.transform.rotation;
        previousCameraEnabled = cameraFollow.enabled;

        //Bloquear temporalmente al jugador
        if (playerMovement != null)
        {
            previousCanMove = playerMovement.canMove;
            playerMovement.canMove = false;
        }

        if (playerInteraction != null)
        {
            previousCanInteract = playerInteraction.canInteract;
            playerInteraction.canInteract = false;
        }

        cameraFollow.enabled = false;

        //Mover la camara hacia la puerta
        yield return MoveCamera(
            cameraPoint.position,
            cameraPoint.rotation
        );

        //Permitir que se abra la puerta al llegar
        if (requestedOpen)
        {
            hasPlayed = true;

            yield return new WaitForSeconds(focusDuration);
        }

        //Volver a la posicion original
        yield return MoveCamera(
            originalPosition,
            originalRotation
        );

        EndSequence();
    }

    IEnumerator MoveCamera(Vector3 targetPosition,
                           Quaternion targetRotation)
    {
        Vector3 startPosition = cameraFollow.transform.position;
        Quaternion startRotation = cameraFollow.transform.rotation;

        float elapsedTime = 0f;

        while (elapsedTime < transitionDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.SmoothStep(
                0f, 1f, elapsedTime / transitionDuration
            );

            cameraFollow.transform.position = Vector3.Lerp(
                startPosition, targetPosition, progress
            );

            cameraFollow.transform.rotation = Quaternion.Slerp(
                startRotation, targetRotation, progress
            );

            yield return null;
        }

        cameraFollow.transform.SetPositionAndRotation(
            targetPosition, targetRotation
        );
    }

    void EndSequence()
    {
        if (activeSequence != this)
        {
            return;
        }

        //Recuperar el control de la camara y del jugador
        if (cameraFollow != null)
        {
            cameraFollow.transform.SetPositionAndRotation(
                originalPosition, originalRotation
            );

            cameraFollow.enabled = previousCameraEnabled;
        }

        if (playerMovement != null)
        {
            playerMovement.canMove = previousCanMove;
        }

        if (playerInteraction != null)
        {
            playerInteraction.canInteract = previousCanInteract;
        }

        activeSequence = null;
    }

    void OnDisable()
    {
        StopAllCoroutines();
        EndSequence();
    }
}