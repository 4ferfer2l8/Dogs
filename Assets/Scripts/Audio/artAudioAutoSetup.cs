using System.Reflection;
using FMODUnity;
using UnityEngine;
using UnityEngine.InputSystem;

public class KartAudioAutoSetup : MonoBehaviour
{
    const string MotorEventPath = "event:/SFX/KART/SFX_Kart_Motor_Loop";
    const string SpeedParameter = "Speed";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        var go = new GameObject("KartAudioAutoSetup");
        DontDestroyOnLoad(go);
        go.AddComponent<KartAudioAutoSetup>();
    }

    void Start() => InvokeRepeating(nameof(Scan), 0f, 0.5f);

    void Scan()
    {
        foreach (var player in FindObjectsByType<PlayerInput>(FindObjectsSortMode.None))
        {
            var car = player.GetComponentInChildren<CarController>();
            if (car == null) continue;

            var rb = car.GetComponentInParent<Rigidbody>();
            if (rb == null) rb = player.GetComponentInChildren<Rigidbody>();
            if (rb == null) continue;

            if (rb.GetComponent<KartMotorRuntime>() == null)
                rb.gameObject.AddComponent<KartMotorRuntime>().Init(MotorEventPath, SpeedParameter, rb);

            SetupListener(player, rb);
        }
    }

    static void SetupListener(PlayerInput player, Rigidbody kart)
    {
        Camera cam = player.camera != null ? player.camera : player.GetComponentInChildren<Camera>(true);
        if (cam == null || cam.GetComponent<ListenerConfigured>() != null) return;

        foreach (var al in cam.GetComponents<AudioListener>()) Destroy(al);

        var l = cam.GetComponent<StudioListener>();
        if (l == null) l = cam.gameObject.AddComponent<StudioListener>();

        l.enabled = false;
        SetMember(l, player.playerIndex, "listenerNumber", "ListenerNumber");
        SetMember(l, kart.gameObject, "attenuationObject", "AttenuationObject");
        l.enabled = true;

        cam.gameObject.AddComponent<ListenerConfigured>();
    }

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
        Debug.LogWarning($"[KartAudio] Não achei {string.Join("/", names)} em {type.Name}.");
    }
}

public class ListenerConfigured : MonoBehaviour { }

public class KartMotorRuntime : MonoBehaviour
{
    FMOD.Studio.EventInstance motor;
    Rigidbody rb;
    CarPlayerInput piloto;
    string param;
    float volume;
    bool ativo;

    const float velocidadeLigar = 0.6f;
    const float velocidadeDesligar = 0.2f;
    const float tempoSubir = 0.15f;
    const float tempoDescer = 0.4f;

    public void Init(string path, string speedParam, Rigidbody body)
    {
        rb = body;
        param = speedParam;

        piloto = GetComponentInParent<CarPlayerInput>();
        if (piloto == null) piloto = GetComponentInChildren<CarPlayerInput>();

        motor = RuntimeManager.CreateInstance(path);
        RuntimeManager.AttachInstanceToGameObject(motor, gameObject, rb);
        motor.setVolume(0f);
        motor.start();
    }

    void Update()
    {
        if (!motor.isValid()) return;

        float speed = Vector3.ProjectOnPlane(rb.linearVelocity, transform.up).magnitude;
        motor.setParameterByName(param, speed);

        // antes da largada (PodeDirigir falso) o motor fica mudo
        bool liberado = piloto == null || piloto.PodeDirigir;

        if (!liberado) ativo = false;
        else if (!ativo && speed > velocidadeLigar) ativo = true;
        else if (ativo && speed < velocidadeDesligar) ativo = false;

        float alvo = ativo ? 1f : 0f;
        float passo = Time.unscaledDeltaTime / (ativo ? tempoSubir : tempoDescer);
        volume = Mathf.MoveTowards(volume, alvo, passo);
        motor.setVolume(volume);
    }

    void OnDestroy()
    {
        if (!motor.isValid()) return;
        motor.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        motor.release();
    }
}