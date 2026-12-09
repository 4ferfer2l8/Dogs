using System.Collections;
using FMODUnity;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class ConfiguracoesDeAudio : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider sliderGeral;
    [SerializeField] private Slider sliderSfx;

    private FMOD.Studio.VCA vcaGeral;
    private FMOD.Studio.VCA vcaSfx;
    private bool vcasProntos;

    private IEnumerator Start()
    {
        sliderGeral.value = PlayerPrefs.GetFloat("VolumeGeral", 0.8f);
        sliderSfx.value = PlayerPrefs.GetFloat("VolumeSFX", 0.8f);

        // espera os bancos do FMOD carregarem
        while (!RuntimeManager.HaveAllBanksLoaded) yield return null;

        try
        {
            vcaGeral = RuntimeManager.GetVCA("vca:/Geral");
            vcaSfx = RuntimeManager.GetVCA("vca:/SFX");
            vcasProntos = true;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("[Audio] VCA não encontrado: " + e.Message);
        }

        DefinirVolumeGeral(sliderGeral.value);
        DefinirVolumeSfx(sliderSfx.value);
    }

    public void DefinirVolumeGeral(float valor)
    {
        Aplicar("VolumeGeral", valor);
        if (vcasProntos) vcaGeral.setVolume(valor);
    }

    public void DefinirVolumeSfx(float valor)
    {
        Aplicar("VolumeSFX", valor);
        if (vcasProntos) vcaSfx.setVolume(valor);
    }

    private void Aplicar(string parametro, float valor)
    {
        float db = valor <= 0.0001f ? -80f : Mathf.Log10(valor) * 20f;
        mixer.SetFloat(parametro, db);
        PlayerPrefs.SetFloat(parametro, valor);
    }
}