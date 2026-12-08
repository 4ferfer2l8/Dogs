using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuInicial : MonoBehaviour
{
    [SerializeField] private string cenaDaCorrida = "Corrida";
    [SerializeField] private string cenaDoTutorial = "Tutorial";
    [SerializeField] private GameObject painelInicial;
    [SerializeField] private GameObject painelMenu;
    [SerializeField] private Button botaoInicial; // botão gigante do PainelInicial

    private void Start()
    {
        StartCoroutine(Selecionar(botaoInicial.gameObject));
    }

    public void AbrirMenu()
    {
        painelInicial.SetActive(false);
        painelMenu.SetActive(true); // o MenuPata seleciona o 1º botão sozinho
    }

    private IEnumerator Selecionar(GameObject alvo)
    {
        yield return null; // espera 1 frame
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(alvo);
    }

    public void Jogar() => StartCoroutine(CarregarCena(cenaDaCorrida));
    public void Tutorial() => StartCoroutine(CarregarCena(cenaDoTutorial));

    public void Sair()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator CarregarCena(string nome)
    {
        AsyncOperation operacao = SceneManager.LoadSceneAsync(nome);
        while (!operacao.isDone)
            yield return null;
    }
}