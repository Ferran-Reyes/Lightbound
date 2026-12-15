using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SensitivitySettings : MonoBehaviour
{
    public Slider sensitivitySlider;
    public TextMeshProUGUI sensitivityValueText;

    void OnEnable()
    {
        //Cargar la sensibilidad guardada
        float sensitivity = PlayerPrefs.GetFloat(
            "MouseSensitivity", 0.2f
        );

        sensitivitySlider.SetValueWithoutNotify(sensitivity);

        //Mostrar el valor guardado
        UpdateValueText(sensitivitySlider.value);
    }

    public void SetSensitivity(float value)
    {
        //Guardar la nueva sensibilidad
        PlayerPrefs.SetFloat("MouseSensitivity", value);

        //Actualizar la sensibilidad de la camara
        CameraFollow cameraFollow = FindAnyObjectByType<CameraFollow>();

        if (cameraFollow != null)
        {
            cameraFollow.rotationSpeed = value;
        }

        //Actualizar el texto del slider
        UpdateValueText(value);
    }

    void UpdateValueText(float value)
    {
        //Mostrar la sensibilidad con dos decimales
        sensitivityValueText.text = value.ToString("F2");
    }

    void OnDisable()
    {
        PlayerPrefs.Save();
    }
}