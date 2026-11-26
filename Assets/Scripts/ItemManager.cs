using AtomicConsole;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Rendering;

public class ItemManager : NetworkBehaviour
{
    

    [SerializeField] private List<Item> itemLibrary = new List<Item>();
    [SerializeField] private List<Item> items = new List<Item>();

    private List<ItemToSpawn> itemsToSpawnAfterMap = new List<ItemToSpawn>();

    List<ItemSpawn> itemSpawns = new List<ItemSpawn>();
    List<string> necessaryItems = new List<string>();

    struct ItemToSpawn
    {
        public string name;
        public Vector3 position;
        public Quaternion rotation;
    } 

    public static ItemManager Instance;
    private void Awake()
    {
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    [AtomicCommand(name: "spawnitem", description: "")]
    public void SpawnItem(string name, float x, float y, float z, float rx, float ry, float rz)
    {
        if (!IsServer)
        {
            SpawnItemServerRpc(name, x, y, z);
            return;
        }

        foreach (Item item in itemLibrary)
        {
            if(item.itemName == name)
            {
                GameObject go = Instantiate(item.gameObject);
                NetworkObject no = go.GetComponent<NetworkObject>();
                no.Spawn();
                no.gameObject.transform.position = new Vector3(x, y, z);
                no.gameObject.transform.rotation = Quaternion.Euler(new Vector3(rx, ry, rz));
                Item newItem =go.GetComponent<Item>();
                items.Add(newItem);
            }
        }
    }

    [ServerRpc]
    public void SpawnItemServerRpc(string name, float x, float y, float z)
    {
        SpawnItem(name,x,y,z,0,0,0);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void PlayerPicksUpItemServerRpc(ulong clientId, ulong objectId)
    {
        NetworkObject no;
        NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(objectId, out no);

        
        if (no != null) {
            
            Item item = no.gameObject.GetComponent<Item>();
            if (item != null && !item.isPickedUp)
            {
                item.isPickedUp = true;
                no.ChangeOwnership(clientId);
                PlayerPicksUpItemClientRpc(clientId, objectId);
            }
        }
        else{
            Debug.LogError("NetworkObject null");
        }
    }

    [ClientRpc] void PlayerPicksUpItemClientRpc(ulong clientId, ulong objectId)
    {
        if (NetworkManager.Singleton.LocalClientId != clientId) return;

        NetworkObject no;
        NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(objectId, out no);

        if (no != null)
        {
            Item item = no.gameObject.GetComponent<Item>();
            if (item != null)
            {
                GameManager.Instance.localPlayer.LocalPickUp(item);
            }
        }

    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void PlayerDroppedItemServerRpc(ulong objectId)
    {
        NetworkObject no;
        NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(objectId, out no);

        if (no != null)
        {
            Item item = no.gameObject.GetComponent<Item>();
            item.isPickedUp = false;
            
        }
    }

    public void DespawnItem(Item item)
    {
        items.Remove(item);
        NetworkObject no = item.GetComponent<NetworkObject>();
        no.Despawn();
        //Destroy(no.gameObject);
    }

    public void SpawnItems()
    {
        Shuffle(itemSpawns);

        Debug.Log("Spawning " + itemsToSpawnAfterMap.Count + " items to the map.");
        foreach (var item in itemsToSpawnAfterMap)
        {
            SpawnItem(item.name, item.position.x, item.position.y, item.position.z, item.rotation.x, item.rotation.y, item.rotation.z);
        }

        SpawnNecessaryItems();
    }

    public void AddItemToSpawnAfterMap(string name, Vector3 position, Quaternion rotation)
    {
        ItemToSpawn after = new ItemToSpawn();
        after.name = name;
        after.position = position;
        after.rotation = rotation;
        itemsToSpawnAfterMap.Add(after);
    }

    public void AddItemSpawn(ItemSpawn itemSpawn)
    {
        itemSpawns.Add(itemSpawn);
    }

    public void AddNecessaryItemToSpawn(string itemName)
    {
        necessaryItems.Add(itemName);
    }

    void SpawnNecessaryItems()
    {

        foreach (string itemName in necessaryItems)
        {
            foreach (ItemSpawn itemSpawn in itemSpawns) {
                if (!itemSpawn.exhausted)
                {
                    itemSpawn.exhausted = true;
                    SpawnItem(itemName, itemSpawn.gameObject.transform.position.x, itemSpawn.gameObject.transform.position.y, itemSpawn.gameObject.transform.position.z, 0, Random.Range(0,360), 90);
                    break;
                }
            }
        }
    }

    public static void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);

            (list[i], list[randomIndex]) = (list[randomIndex], list[i]);
        }
    }

}
