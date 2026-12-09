using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class KartDriftAudio : MonoBehaviour
{
    private CarController car;
    private EventInstance driftInstance;
    private bool tocando;

    private void Awake()
    {
        car = GetComponent<CarController>();
    }

    private void Update()
    {
        if (car == null) return;

        if (car.IsDrifting && !tocando)
        {
            driftInstance = RuntimeManager.CreateInstance(
                "event:/SFX/KART/SFX_Kart_Freio"
            );

            driftInstance.set3DAttributes(
                RuntimeUtils.To3DAttributes(gameObject)
            );

            driftInstance.start();
            tocando = true;
        }

        if (tocando)
        {
            driftInstance.set3DAttributes(
                RuntimeUtils.To3DAttributes(gameObject)
            );
        }

        if (!car.IsDrifting && tocando)
        {
            PararSom();
        }
    }

    private void PararSom()
    {
        if (driftInstance.isValid())
        {
            driftInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            driftInstance.release();
            driftInstance.clearHandle();
        }

        tocando = false;
    }

    private void OnDisable()
    {
        PararSom();
    }
}
