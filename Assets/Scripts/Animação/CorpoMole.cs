using UnityEngine;

public class CorpoMole : MonoBehaviour
{
    [System.Serializable]
    public class Osso
    {
        public Transform osso;
        public Vector3 eixoDoOsso = Vector3.up;
        public float comprimento = 0.3f;
        [Min(0.01f)] public float suavizacao = 0.15f; // maior = mais mole e mais lento
        [Range(0f, 90f)] public float anguloMaximo = 20f;

        [HideInInspector] public Quaternion rotLocalInicial;
        [HideInInspector] public Vector3 ponta, velocidade;
    }

    public Osso[] ossos; // pai primeiro, filho depois

    void Start()
    {
        foreach (var o in ossos)
        {
            o.rotLocalInicial = o.osso.localRotation;
            if (o.osso.childCount > 0)
                o.comprimento = Vector3.Distance(o.osso.position, o.osso.GetChild(0).position);
            o.ponta = PontaOriginal(o);
        }
    }

    Vector3 PontaOriginal(Osso o)
    {
        Quaternion rot = o.osso.parent.rotation * o.rotLocalInicial;
        return o.osso.position + rot * o.eixoDoOsso.normalized * o.comprimento;
    }
    void LateUpdate()
    {
        foreach (var o in ossos)
        {
            Quaternion rotOriginal = o.osso.parent.rotation * o.rotLocalInicial;
            Vector3 eixoOriginal = rotOriginal * o.eixoDoOsso.normalized;
            Vector3 alvo = o.osso.position + eixoOriginal * o.comprimento;

            o.ponta = Vector3.SmoothDamp(o.ponta, alvo, ref o.velocidade, o.suavizacao);

            Vector3 dir = (o.ponta - o.osso.position).normalized;

            if (Vector3.Angle(eixoOriginal, dir) > o.anguloMaximo)
            {
                dir = Vector3.RotateTowards(eixoOriginal, dir, o.anguloMaximo * Mathf.Deg2Rad, 0f);
                o.ponta = o.osso.position + dir * o.comprimento;
                o.velocidade = Vector3.zero; // para de empurrar contra o limite
            }

            o.osso.rotation = Quaternion.FromToRotation(eixoOriginal, dir) * rotOriginal;
        }
    }
}