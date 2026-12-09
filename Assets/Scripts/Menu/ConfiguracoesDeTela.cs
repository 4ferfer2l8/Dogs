using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ConfiguracoesDeTela : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdownResolucao;
    [SerializeField] private TMP_Dropdown dropdownModo;

    private readonly List<Resolution> resolucoes = new();

    private void Start()
    {
        MontarResolucoes();
        MontarModos();
    }

    private void MontarResolucoes()
    {
        resolucoes.Clear();
        var opcoes = new List<string>();
        var vistas = new HashSet<string>();
        int atual = 0;

        foreach (var r in Screen.resolutions)
        {
            string texto = $"{r.width} x {r.height}";
            if (!vistas.Add(texto)) continue;   // ignora repetidas (taxas diferentes)

            resolucoes.Add(r);
            opcoes.Add(texto);

            if (r.width == Screen.width && r.height == Screen.height)
                atual = opcoes.Count - 1;
        }

        dropdownResolucao.ClearOptions();
        dropdownResolucao.AddOptions(opcoes);
        dropdownResolucao.value = atual;
        dropdownResolucao.RefreshShownValue();
    }

    private void MontarModos()
    {
        dropdownModo.ClearOptions();
        dropdownModo.AddOptions(new List<string> { "Tela cheia", "Janela" });
        dropdownModo.value = Screen.fullScreen ? 0 : 1;
        dropdownModo.RefreshShownValue();
    }

    public void DefinirResolucao(int indice)
    {
        if (indice < 0 || indice >= resolucoes.Count) return;

        Resolution r = resolucoes[indice];
        Screen.SetResolution(r.width, r.height, Screen.fullScreenMode);
        PlayerPrefs.SetInt("ResolucaoIndice", indice);
    }

    public void DefinirModo(int indice)
    {
        Screen.fullScreenMode = indice == 0
            ? FullScreenMode.FullScreenWindow
            : FullScreenMode.Windowed;

        PlayerPrefs.SetInt("ModoDeTela", indice);
    }

}