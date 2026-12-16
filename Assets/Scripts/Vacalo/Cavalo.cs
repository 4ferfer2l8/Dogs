using UnityEngine;
using FMODUnity;

public class Cavalo : MonoBehaviour
{
    [SerializeField] private float velocidade = 8f;
    [SerializeField] private float forcaDoImpacto = 12f;

    [Header("Easter egg")]
    [SerializeField, Range(0f, 1f)]
    private float chanceDeVoar = 0.02f;

    [SerializeField] private float forcaDoVoo = 40f;

    [Header("Impacto")]
    [SerializeField] private float forcaParaTras = 8f;
    [SerializeField] private float perdaDeVelocidade = 0.3f;
    [SerializeField] private float giroDoImpacto = 5f;

    private Vector3 destino;
    private PoolDeObjetos pool;
    private Rigidbody rb;
    private bool voando;

    private const string SomImpacto =
        "event:/SFX/Cavalo/SFX_Cavalo_Impacto";

    private const string SomVoando =
        "event:/SFX/Cavalo/SFX_Cavalo_Voando";

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Atravessar(
        Vector3 pontoFinal,
        PoolDeObjetos poolDeOrigem)
    {
        destino = pontoFinal;
        pool = poolDeOrigem;
        voando = false;

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    private void Update()
    {
        if (voando) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            destino,
            velocidade * Time.deltaTime
        );

        if (Vector3.Distance(
            transform.position, destino) < 0.5f)
        {
            Guardar();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        var kartRb = other.GetComponentInParent<Rigidbody>();

        Debug.Log(
            $"[Cavalo] colidiu com: {other.name} | rigidbody: {kartRb?.name}"
        );

        if (kartRb == null) return;

        if (!voando && Random.value < chanceDeVoar)
        {
            Voar();
            return;
        }

        // AUDIO: colisao normal
        RuntimeManager.PlayOneShot(
            SomImpacto,
            transform.position
        );

        kartRb.linearVelocity *= perdaDeVelocidade;

        Vector3 direcaoDoEmpurrao =
            -kartRb.linearVelocity.normalized;

        kartRb.AddForce(
            direcaoDoEmpurrao * forcaParaTras,
            ForceMode.VelocityChange
        );

        kartRb.AddTorque(
            Vector3.up * Random.Range(
                -giroDoImpacto, giroDoImpacto),
            ForceMode.VelocityChange
        );
    }

    private void Voar()
    {
        voando = true;

        // AUDIO: lançamento e relincho
        RuntimeManager.PlayOneShotAttached(
            SomVoando,
            gameObject
        );

        if (rb != null)
        {
            rb.isKinematic = false;

            rb.AddForce(
                Vector3.up * forcaDoVoo,
                ForceMode.VelocityChange
            );

            rb.AddTorque(
                Random.insideUnitSphere * forcaDoVoo,
                ForceMode.VelocityChange
            );
        }

        Invoke(nameof(Guardar), 5f);
    }

    private void Guardar()
    {
        CancelInvoke();

        if (pool != null)
            pool.Devolver(gameObject);
        else
            gameObject.SetActive(false);
    }
}