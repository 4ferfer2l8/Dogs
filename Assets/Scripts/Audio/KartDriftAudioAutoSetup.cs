using UnityEngine;

public class KartDriftAudioAutoSetup : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        GameObject obj =
            new GameObject("KartDriftAudioAutoSetup");

        DontDestroyOnLoad(obj);

        obj.AddComponent<KartDriftAudioAutoSetup>();
    }

    private void Update()
    {
        CarController[] cars =
            FindObjectsByType<CarController>(
                FindObjectsSortMode.None
            );

        foreach (CarController car in cars)
        {
            if (car.GetComponent<KartDriftAudio>() == null)
            {
                car.gameObject.AddComponent<KartDriftAudio>();
            }
        }
    }
}