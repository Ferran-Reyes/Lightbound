using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    //Panel de ajustes y Audio Mixer
    public GameObject settingsPanel;
    //Panel anterior al menu de ajustes
    public GameObject previousPanel;
    public AudioMixer audioMixer;

    //Sliders de volumen
    public Slider masterVolumeSlider;
    public Slider sfxVolumeSlider;

    //Textos que muestran los porcentajes
    public TextMeshProUGUI masterValueText;
    public TextMeshProUGUI sfxValueText;

    void Start()
    {
        //Cargar los volumenes guardados
        float masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

        //Actualizar los sliders
        masterVolumeSlider.SetValueWithoutNotify(masterVolume);
        sfxVolumeSlider.SetValueWithoutNotify(sfxVolume);

        //Aplicar los volumenes guardados
        SetMasterVolume(masterVolume);
        SetSFXVolume(sfxVolume);

        //Detectar cambios en los sliders
        masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);

        settingsPanel.SetActive(false);
    }

    //Modificar el volumen general
    public void SetMasterVolume(float volume)
    {
        audioMixer.SetFloat("MasterVolume", VolumeToDecibels(volume));

        masterValueText.text = Mathf.RoundToInt(volume * 100) + "%";

        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    //Modificar el volumen de los efectos
    public void SetSFXVolume(float volume)
    {
        audioMixer.SetFloat("SFXVolume", VolumeToDecibels(volume));

        sfxValueText.text = Mathf.RoundToInt(volume * 100) + "%";

        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    //Convertir el valor del slider a decibelios
    private float VolumeToDecibels(float volume)
    {
        return Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f;
    }

    //Abrir el menu de ajustes
    public void OpenSettings()
    {
        //Ocultar el menu anterior
        if (previousPanel != null)
        {
            previousPanel.SetActive(false);
        }

        settingsPanel.SetActive(true);
    }

    //Cerrar los ajustes y guardar los cambios
    public void CloseSettings()
    {
        PlayerPrefs.Save();
        settingsPanel.SetActive(false);

        //Volver a mostrar el menu anterior
        if (previousPanel != null)
        {
            previousPanel.SetActive(true);
        }
    }
}