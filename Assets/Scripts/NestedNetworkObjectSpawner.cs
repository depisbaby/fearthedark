using Unity.Netcode;
using UnityEngine;

public class NestedNetworkObjectSpawner : MonoBehaviour
{

    [SerializeField] GameObject spawnedGameObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!GameManager.Instance.IsServer)
        {
            Destroy(gameObject);
        }
    }


    public void Spawn()
    {
        GameObject go = Instantiate(spawnedGameObject);
        go.transform.position = transform.position;
        go.transform.rotation = transform.rotation;

        NetworkObject no = go.GetComponent<NetworkObject>();
        no.Spawn();

        Destroy(gameObject);
    }
}
