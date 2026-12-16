using UnityEngine;
using UnityEngine.UI;

public class CameraControlSettings : MonoBehaviour
{
    public Toggle cameraControlToggle;

    void OnEnable()
    {
        //Cargar el modo de camara guardado
        cameraControlToggle.SetIsOnWithoutNotify(UseHoldRightMouseButton());
    }

    public void SetCameraControl(bool value)
    {
        //Guardar el modo de camara seleccionado
        PlayerPrefs.SetInt("RequireRightMouseButton", value ? 1 : 0);
        PlayerPrefs.Save();

        //Actualizar la camara durante la partida
        CameraFollow cameraFollow = FindAnyObjectByType<CameraFollow>();

        if (cameraFollow != null)
        {
            cameraFollow.requireRightMouseButton = value;
        }
    }

    public static bool UseHoldRightMouseButton()
    {
        //Por defecto no es necesario pulsar el boton derecho
        return PlayerPrefs.GetInt("RequireRightMouseButton", 0) == 1;
    }
}