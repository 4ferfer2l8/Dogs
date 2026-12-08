using UnityEngine;

[RequireComponent(typeof(Collider))]
public class GatilhoDoCavalo : MonoBehaviour
{
    [SerializeField] private PoolDeObjetos pool;
    [SerializeField] private Transform pontoDeSaida;
    [SerializeField] private Transform pontoDeChegada;
    [SerializeField] private float tempoDeRecarga = 5f;

    private float proximoDisparo;

    private void Reset() => GetComponent<Collider>().isTrigger = true;

    private void OnTriggerEnter(Collider other)
    {

        if (Time.time < proximoDisparo) return;
        if (other.GetComponentInParent<CarPlayerInput>() == null) return;

        proximoDisparo = Time.time + tempoDeRecarga;

        GameObject obj = pool.Pegar(pontoDeSaida.position, pontoDeSaida.rotation);
        obj.GetComponent<Cavalo>().Atravessar(pontoDeChegada.position, pool);
    }
}