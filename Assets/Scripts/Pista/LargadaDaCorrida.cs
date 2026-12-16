using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using FMODUnity;

public class LargadaDaCorrida : MonoBehaviour
{
    [SerializeField] private int segundos = 3;
    [SerializeField] private int jogadoresParaComecar = 2;

    [SerializeField] private bool aguardarLiberacao = false;

    private bool liberada = false;

    private readonly List<CarPlayerInput> pilotos = new();
    private bool contagemIniciada;

    public event System.Action<string> AoAtualizarContagem;

    public void RegistrarJogador(PlayerInput jogador)
    {
        var piloto = jogador.GetComponentInChildren<CarPlayerInput>();
        if (piloto == null) return;

        piloto.PodeDirigir = false;
        pilotos.Add(piloto);

        TentarIniciarContagem();
    }

    public void LiberarLargada()
    {
        liberada = true;
        TentarIniciarContagem();
    }

    private void TentarIniciarContagem()
    {
        if (contagemIniciada) return;
        if (pilotos.Count < jogadoresParaComecar) return;
        if (aguardarLiberacao && !liberada) return;

        contagemIniciada = true;
        StartCoroutine(Contagem());
    }

    private IEnumerator Contagem()
    {
        Debug.Log($"[Largada] contagem iniciada | timeScale: {Time.timeScale}");

        yield return null;

        for (int i = segundos; i > 0; i--)
        {
            AoAtualizarContagem?.Invoke(i.ToString());

            switch (i)
            {
                case 3:
                    RuntimeManager.PlayOneShot("event:/SFX/KART/Contagem3");
                    break;

                case 2:
                    RuntimeManager.PlayOneShot("event:/SFX/KART/Contagem2");
                    break;

                case 1:
                    RuntimeManager.PlayOneShot("event:/SFX/KART/Contagem1");
                    break;
            }

            yield return new WaitForSeconds(1f);
        }

        AoAtualizarContagem?.Invoke("VAI!");

        RuntimeManager.PlayOneShot("event:/SFX/KART/Largada");

        foreach (var piloto in pilotos)
            piloto.PodeDirigir = true;

        yield return new WaitForSeconds(1f);

        AoAtualizarContagem?.Invoke("");
    }
}