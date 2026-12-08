using System.Collections.Generic;
using UnityEngine;

public class PoolDeObjetos : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private int tamanhoInicial = 3;

    private readonly Queue<GameObject> disponiveis = new();

    public int TotalCriado { get; private set; }
    public int Disponiveis => disponiveis.Count;
    public int EmUso => TotalCriado - disponiveis.Count;

    private void Awake()
    {
        for (int i = 0; i < tamanhoInicial; i++)
            CriarNovo();
    }

    private GameObject CriarNovo()
    {
        GameObject obj = Instantiate(prefab, transform);
        obj.SetActive(false);
        disponiveis.Enqueue(obj);
        TotalCriado++;
        Debug.Log($"[Pool] Novo objeto criado. Total: {TotalCriado}");
        return obj;
    }

    public GameObject Pegar(Vector3 posicao, Quaternion rotacao)
    {
        // Se o pool esvaziou, cresce sob demanda
        if (disponiveis.Count == 0) CriarNovo();

        GameObject obj = disponiveis.Dequeue();
        obj.transform.SetPositionAndRotation(posicao, rotacao);
        obj.SetActive(true);
        return obj;
    }

    public void Devolver(GameObject obj)
    {
        obj.SetActive(false);
        disponiveis.Enqueue(obj);
    }
}