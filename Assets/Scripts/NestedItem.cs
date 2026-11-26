using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public class NestedItem : NetworkBehaviour
{
    private void Start()
    {
        if (!IsServer)
        {
            Destroy(gameObject);
        }
    }

    public void Spawn()
    {

        Vector3 pos = gameObject.transform.position;
        Quaternion rot = gameObject.transform.rotation;

        Debug.LogWarning(pos);

        Item item = gameObject.GetComponent<Item>();
        
        ItemManager.Instance.AddItemToSpawnAfterMap(item.itemName, pos, rot);
        

        Destroy(gameObject);
    }

}
