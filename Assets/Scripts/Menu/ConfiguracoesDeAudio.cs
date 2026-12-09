using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class ConfiguracoesDeAudio : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider sliderGeral;
    [SerializeField] private Slider sliderSfx;

    private void Start()
    {
        sliderGeral.value = PlayerPrefs.GetFloat("VolumeGeral", 0.8f);
        sliderSfx.value = PlayerPrefs.GetFloat("VolumeSFX", 0.8f);

        DefinirVolumeGeral(sliderGeral.value);
        DefinirVolumeSfx(sliderSfx.value);
    }

    public void DefinirVolumeGeral(float valor) => Aplicar("VolumeGeral", valor);
    public void DefinirVolumeSfx(float valor) => Aplicar("VolumeSFX", valor);

    private void Aplicar(string parametro, float valor)
    {
        float db = valor <= 0.0001f ? -80f : Mathf.Log10(valor) * 20f;
        mixer.SetFloat(parametro, db);
        PlayerPrefs.SetFloat(parametro, valor);
    }
}