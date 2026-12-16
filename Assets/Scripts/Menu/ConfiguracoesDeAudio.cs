using System.Collections;
using FMODUnity;
using FMOD.Studio;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;

public class ConfiguracoesDeAudio : MonoBehaviour
{
    [Header("Unity Audio Mixer (Opcional)")]
    [SerializeField] private AudioMixer mixer;

    [Header("Sliders")]
    [SerializeField] private Slider sliderGeral;
    [SerializeField] private Slider sliderSfx;
    [SerializeField] private Slider sliderMusica;

    [Header("Textos de porcentagem")]
    [SerializeField] private TMP_Text textoGeral;
    [SerializeField] private TMP_Text textoSfx;
    [SerializeField] private TMP_Text textoMusica;

    private Bus busGeral;
    private Bus busSfx;
    private Bus busMusica;

    private bool pronto;

    private IEnumerator Start()
    {
        sliderGeral.SetValueWithoutNotify(
            PlayerPrefs.GetFloat("VolumeGeral", 0.8f));

        sliderSfx.SetValueWithoutNotify(
            PlayerPrefs.GetFloat("VolumeSFX", 0.8f));

        sliderMusica.SetValueWithoutNotify(
            PlayerPrefs.GetFloat("VolumeMusica", 0.8f));

        AtualizarTexto(textoGeral, sliderGeral.value);
        AtualizarTexto(textoSfx, sliderSfx.value);
        AtualizarTexto(textoMusica, sliderMusica.value);

        while (!RuntimeManager.HaveAllBanksLoaded)
            yield return null;

        busGeral = RuntimeManager.GetBus("bus:/");
        busSfx = RuntimeManager.GetBus("bus:/SFX");
        busMusica = RuntimeManager.GetBus("bus:/MUS");

        pronto = true;

        DefinirVolumeGeral(sliderGeral.value);
        DefinirVolumeSfx(sliderSfx.value);
        DefinirVolumeMusica(sliderMusica.value);

        sliderGeral.onValueChanged.AddListener(DefinirVolumeGeral);
        sliderSfx.onValueChanged.AddListener(DefinirVolumeSfx);
        sliderMusica.onValueChanged.AddListener(DefinirVolumeMusica);
    }

    public void DefinirVolumeGeral(float valor)
    {
        Aplicar("VolumeGeral", valor);
        AtualizarTexto(textoGeral, valor);

        if (pronto)
            busGeral.setVolume(valor);
    }

    public void DefinirVolumeSfx(float valor)
    {
        Aplicar("VolumeSFX", valor);
        AtualizarTexto(textoSfx, valor);

        if (pronto)
            busSfx.setVolume(valor);
    }

    public void DefinirVolumeMusica(float valor)
    {
        Aplicar("VolumeMusica", valor);
        AtualizarTexto(textoMusica, valor);

        if (pronto)
            busMusica.setVolume(valor);
    }

    private void AtualizarTexto(TMP_Text texto, float valor)
    {
        if (texto != null)
            texto.text = Mathf.RoundToInt(valor * 100) + "%";
    }

    private void Aplicar(string parametro, float valor)
    {
        float db = valor <= 0.0001f
            ? -80f
            : Mathf.Log10(valor) * 20f;

        if (mixer != null)
            mixer.SetFloat(parametro, db);

        PlayerPrefs.SetFloat(parametro, valor);
        PlayerPrefs.Save();
    }
}
