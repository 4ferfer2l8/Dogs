using UnityEngine;

public class CarregarConfiguracoes : MonoBehaviour
{
    private void Awake()
    {
        int modo = PlayerPrefs.GetInt("ModoDeTela", 0);
        Screen.fullScreenMode = modo == 0
            ? FullScreenMode.FullScreenWindow
            : FullScreenMode.Windowed;

        // Resolução: só aplica se houver uma salva
        if (PlayerPrefs.HasKey("ResolucaoIndice"))
        {
            int indice = PlayerPrefs.GetInt("ResolucaoIndice");
            var resolucoes = Screen.resolutions;
            if (indice >= 0 && indice < resolucoes.Length)
            {
                var r = resolucoes[indice];
                Screen.SetResolution(r.width, r.height, Screen.fullScreenMode);
            }
        }
    }
}