using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIButtonAudioAutoSetup : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;

        ConfigurarBotoes();
    }

    private static void OnSceneLoaded(
        Scene scene, LoadSceneMode mode)
    {
        ConfigurarBotoes();
    }

    private static void ConfigurarBotoes()
    {
        Button[] botoes = Object.FindObjectsByType<Button>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (Button botao in botoes)
        {
            if (botao.GetComponent<UIButtonAudio>() == null)
            {
                botao.gameObject.AddComponent<UIButtonAudio>();
            }
        }
    }
}
