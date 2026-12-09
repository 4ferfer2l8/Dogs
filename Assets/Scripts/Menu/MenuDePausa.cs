using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuDePausa : MonoBehaviour
{
    [SerializeField] private GameObject painelPausa;
    [SerializeField] private GameObject painelConfiguracoes;
    [SerializeField] private string cenaDoMenu = "MainMenu";

    private bool pausado;

    private void Start()
    {
        painelPausa.SetActive(false);
        if (painelConfiguracoes != null) painelConfiguracoes.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (pausado) Continuar();
            else Pausar();
        }
    }

    private void Pausar()
    {
        pausado = true;
        Time.timeScale = 0f;
        painelPausa.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // Botão "Continuar"
    public void Continuar()
    {
        pausado = false;
        Time.timeScale = 1f;
        painelPausa.SetActive(false);
        if (painelConfiguracoes != null) painelConfiguracoes.SetActive(false);
    }

    // Botão "Configurações"
    public void AbrirConfiguracoes()
    {
        painelPausa.SetActive(false);
        if (painelConfiguracoes != null) painelConfiguracoes.SetActive(true);
    }

    // Botão "Voltar" dentro das configurações
    public void FecharConfiguracoes()
    {
        if (painelConfiguracoes != null) painelConfiguracoes.SetActive(false);
        painelPausa.SetActive(true);
    }

    // Botão "Voltar ao menu principal"
    public void VoltarAoMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(cenaDoMenu);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;   
    }

        public void Aplicar()
    {
        PlayerPrefs.Save();
        FecharConfiguracoes();
    }
}