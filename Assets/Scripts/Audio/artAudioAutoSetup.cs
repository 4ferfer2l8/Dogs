using System.Collections.Generic;
using System.Reflection;
using FMODUnity;
using UnityEngine;

public class KartAudioAutoSetup : MonoBehaviour
{
    [SerializeField] string motorEventPath = "event:/SFX/KART/SFX_Kart_Motor_Loop";
    [SerializeField] string speedParameter = "Speed";

    readonly HashSet<Rigidbody> setupKarts = new HashSet<Rigidbody>();
    readonly HashSet<Rigidbody> assignedKarts = new HashSet<Rigidbody>();
    readonly HashSet<Camera> setupCams = new HashSet<Camera>();
    int nextListener = 0;

    void Start() => InvokeRepeating(nameof(Scan), 0f, 0.5f);

    void Scan()
    {
        ScanKarts();
        ScanCameras();
    }

    void ScanKarts()
    {
        foreach (var cc in FindObjectsByType<CarController>(FindObjectsSortMode.None))
        {
            var rb = cc.GetComponent<Rigidbody>();
            if (rb == null) rb = cc.GetComponentInChildren<Rigidbody>();
            if (rb == null || setupKarts.Contains(rb)) continue;

            setupKarts.Add(rb);
            var m = rb.gameObject.AddComponent<KartMotorRuntime>();
            m.Init(motorEventPath, speedParameter, rb);
        }
    }

    void ScanCameras()
    {
        foreach (var cam in Camera.allCameras)
        {
            if (setupCams.Contains(cam)) continue;
            if (nextListener > 1) return;                 // só 2 jogadores
            if (cam.targetTexture != null) continue;      // ignora câmeras de render texture

            Rigidbody kart = ClosestFreeKart(cam.transform.position);
            if (kart == null) return;                     // kart ainda não nasceu, tenta de novo em 0,5 s

            setupCams.Add(cam);
            assignedKarts.Add(kart);

            var unityListener = cam.GetComponent<AudioListener>();
            if (unityListener) Destroy(unityListener);

            var l = cam.GetComponent<StudioListener>();
            if (l == null) l = cam.gameObject.AddComponent<StudioListener>();

            l.enabled = false;                            // desregistra o listener
            SetMember(l, nextListener, "listenerNumber", "ListenerNumber");
            SetMember(l, kart.gameObject, "attenuationObject", "AttenuationObject");
            l.enabled = true;                             // registra de novo com os valores certos

            nextListener++;
        }
    }

    Rigidbody ClosestFreeKart(Vector3 pos)
    {
        Rigidbody best = null;
        float bestD = float.MaxValue;
        foreach (var rb in setupKarts)
        {
            if (rb == null || assignedKarts.Contains(rb)) continue;
            float d = (rb.position - pos).sqrMagnitude;
            if (d < bestD) { bestD = d; best = rb; }
        }
        return best;
    }

    // Define campo ou propriedade por nome, sem depender da versão do FMOD for Unity
    static void SetMember(object target, object value, params string[] names)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var type = target.GetType();
        foreach (var n in names)
        {
            var f = type.GetField(n, flags);
            if (f != null) { f.SetValue(target, value); return; }
            var p = type.GetProperty(n, flags);
            if (p != null && p.CanWrite) { p.SetValue(target, value); return; }
        }
        Debug.LogWarning($"[KartAudio] Não achei {string.Join("/", names)} em {type.Name}. Veja o StudioListener.cs da sua versão.");
    }
}

public class KartMotorRuntime : MonoBehaviour
{
    FMOD.Studio.EventInstance motor;
    Rigidbody rb;
    string param;

    public void Init(string path, string speedParam, Rigidbody body)
    {
        rb = body;
        param = speedParam;
        motor = RuntimeManager.CreateInstance(path);
        RuntimeManager.AttachInstanceToGameObject(motor, gameObject, rb);
        motor.start();
    }

    void Update()
    {
        if (motor.isValid())
            motor.setParameterByName(param, rb.linearVelocity.magnitude);
    }

    void OnDestroy()
    {
        if (!motor.isValid()) return;
        motor.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        motor.release();
    }
}