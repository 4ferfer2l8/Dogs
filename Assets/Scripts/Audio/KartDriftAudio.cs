using UnityEngine;
using FMODUnity;
using FMOD.Studio;

[RequireComponent(typeof(CarController))]
[DisallowMultipleComponent]
public class KartDriftAudio : MonoBehaviour
{
    private CarController car;
    private EventInstance driftInstance;

    private bool driftPlaying;

    private const string DriftEvent =
        "event:/SFX/KART/SFX_Kart_Drift";

    private void Awake()
    {
        car = GetComponent<CarController>();
    }

    private void Update()
    {
        if (car.IsDrifting)
        {
            if (!driftPlaying)
                StartDrift();

            if (driftInstance.isValid())
            {
                driftInstance.set3DAttributes(
                    RuntimeUtils.To3DAttributes(gameObject)
                );
            }
        }
        else if (driftPlaying)
        {
            StopDrift();
        }
    }

    private void StartDrift()
    {
        driftInstance =
            RuntimeManager.CreateInstance(DriftEvent);

        if (!driftInstance.isValid())
            return;

        driftInstance.set3DAttributes(
            RuntimeUtils.To3DAttributes(gameObject)
        );

        driftInstance.setPitch(
            Random.Range(0.97f, 1.03f)
        );

        driftInstance.start();

        driftPlaying = true;
    }

    private void StopDrift()
    {
        if (driftInstance.isValid())
        {
            driftInstance.stop(
                FMOD.Studio.STOP_MODE.ALLOWFADEOUT
            );

            driftInstance.release();
            driftInstance.clearHandle();
        }

        driftPlaying = false;
    }

    private void OnDisable()
    {
        StopDrift();
    }
}