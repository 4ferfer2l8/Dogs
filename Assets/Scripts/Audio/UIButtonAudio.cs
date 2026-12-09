using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using FMODUnity;

[RequireComponent(typeof(Button))]
public class UIButtonAudio : MonoBehaviour, IPointerEnterHandler
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(TocarSom);
    }

    public void TocarSom()
    {
        RuntimeManager.PlayOneShot(
            "event:/SFX/UI/UI_Crunch_Butao"
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!GetComponent<Button>().IsInteractable())
            return;

        RuntimeManager.PlayOneShot(
            "event:/SFX/KART/SFX_Kart_Buzina"
        );
    }
}
