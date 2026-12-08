using UnityEngine;

public class PataPulsar : MonoBehaviour
{
    [SerializeField] float velocidade = 4f;
    [SerializeField] float intensidade = 0.1f; // 0.1 = varia 10%

    Vector3 escalaInicial;

    void Awake() => escalaInicial = transform.localScale;

    void Update()
    {
        float s = 1f + Mathf.Sin(Time.unscaledTime * velocidade) * intensidade;
        transform.localScale = escalaInicial * s;
    }
}