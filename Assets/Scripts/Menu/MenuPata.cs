using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuPata : MonoBehaviour
{
    [SerializeField] private Selectable[] botoes;   
    [SerializeField] private RectTransform[] pontosDaPata; // mesma ordem dos botões
    [SerializeField] private RectTransform pata;
    [SerializeField] private float velocidade = 20f;

    private int atual;

    private void OnEnable()
    {
        atual = 0;
        if (pata != null && pontosDaPata.Length > 0)
            pata.position = pontosDaPata[0].position;

        StartCoroutine(SelecionarDepois(0));
    }

    private IEnumerator SelecionarDepois(int i)
    {
        yield return null; // espera 1 frame
        Selecionar(i);
    }

    private void Update()
    {
        if (EventSystem.current == null || botoes.Length == 0) return;

        GameObject sel = EventSystem.current.currentSelectedGameObject;

        if (sel == null || !sel.activeInHierarchy) // perdeu a seleção ou está num objeto desativado
        {
            EventSystem.current.SetSelectedGameObject(botoes[atual].gameObject);
        }
        else
        {
            int i = System.Array.FindIndex(botoes, b => b.gameObject == sel);
            if (i >= 0) atual = i;
        }

        if (pata != null && atual < pontosDaPata.Length)
        {
            pata.position = Vector3.Lerp(
                pata.position,
                pontosDaPata[atual].position,
                Time.unscaledDeltaTime * velocidade);
        }
    }

    // Chame no Pointer Enter do Event Trigger de cada botão (índice 0, 1, 2, 3)
    public void Selecionar(int i)
    {
        if (i < 0 || i >= botoes.Length) return;
        atual = i;
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(botoes[i].gameObject);
    }
}