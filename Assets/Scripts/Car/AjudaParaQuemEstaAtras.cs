using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class AjudaParaQuemEstaAtras : MonoBehaviour
{
    [SerializeField] private CaminhoDaPista caminho;
    [SerializeField] private float distanciaParaAjudaMaxima = 60f;
    [SerializeField] private float bonusMaximo = 0.18f;   // até +18% de velocidade

    private readonly List<ProgressoNaCorrida> participantes = new();

    public void RegistrarJogador(PlayerInput jogador)
    {
        var progresso = jogador.GetComponentInChildren<ProgressoNaCorrida>();
        if (progresso != null) participantes.Add(progresso);
    }

    private void Update()
    {
        if (caminho == null || participantes.Count < 2) return;

        // Quanto cada um já percorreu no total (voltas contam)
        float maiorProgresso = float.MinValue;
        var progressos = new float[participantes.Count];

        for (int i = 0; i < participantes.Count; i++)
        {
            var p = participantes[i];
            if (p == null) continue;

            progressos[i] = p.VoltasCompletas * 10000f
                          + caminho.ProgressoNoCaminho(p.transform.position);

            if (progressos[i] > maiorProgresso) maiorProgresso = progressos[i];
        }

        // Quem está atrás ganha bônus proporcional à diferença
        for (int i = 0; i < participantes.Count; i++)
        {
            var p = participantes[i];
            if (p == null) continue;

            float atraso = maiorProgresso - progressos[i];
            float fator = Mathf.Clamp01(atraso / distanciaParaAjudaMaxima);

            var car = p.GetComponentInParent<CarController>();
            if (car != null) car.BonusDeVelocidade = 1f + bonusMaximo * fator;
        }
    }
}