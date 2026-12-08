using UnityEngine;

public class Cavalo : MonoBehaviour
{
    [SerializeField] private float velocidade = 8f;
    [SerializeField] private float forcaDoImpacto = 12f;

    [Header("Easter egg")]
    [SerializeField, Range(0f, 1f)] private float chanceDeVoar = 0.02f;
    [SerializeField] private float forcaDoVoo = 40f;

    [Header("Impacto")]
    [SerializeField] private float forcaParaTras = 8f;
    [SerializeField] private float perdaDeVelocidade = 0.3f;  // fica com 30% da velocidade
    [SerializeField] private float giroDoImpacto = 5f;

    private Vector3 destino;
    private PoolDeObjetos pool;
    private Rigidbody rb;
    private bool voando;

    private void Awake() => rb = GetComponent<Rigidbody>();

    public void Atravessar(Vector3 pontoFinal, PoolDeObjetos poolDeOrigem)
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
        if (voando) return;   // já foi pros ares, a física cuida

        transform.position = Vector3.MoveTowards(
            transform.position, destino, velocidade * Time.deltaTime);

        if (Vector3.Distance(transform.position, destino) < 0.5f)
            Guardar();
    }

    private void OnTriggerEnter(Collider other)
    {
        var kartRb = other.GetComponentInParent<Rigidbody>();
        Debug.Log($"[Cavalo] colidiu com: {other.name} | rigidbody: {kartRb?.name}");
        if (kartRb == null) return;

        if (!voando && Random.value < chanceDeVoar)
        {
            Voar();
            return;
        }

        kartRb.linearVelocity *= perdaDeVelocidade;

        Vector3 direcaoDoEmpurrao = -kartRb.linearVelocity.normalized;
        kartRb.AddForce(direcaoDoEmpurrao * forcaParaTras, ForceMode.VelocityChange);

        kartRb.AddTorque(Vector3.up * Random.Range(-giroDoImpacto, giroDoImpacto),
                        ForceMode.VelocityChange);
    }

    private void Voar()
    {
        voando = true;

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.AddForce(Vector3.up * forcaDoVoo, ForceMode.VelocityChange);
            rb.AddTorque(Random.insideUnitSphere * forcaDoVoo, ForceMode.VelocityChange);
        }

        Invoke(nameof(Guardar), 5f);   // volta pro pool depois do espetáculo
    }

    private void Guardar()
    {
        CancelInvoke();
        if (pool != null) pool.Devolver(gameObject);
        else gameObject.SetActive(false);
    }
}