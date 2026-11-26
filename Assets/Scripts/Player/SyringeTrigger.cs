using Unity.Netcode;
using UnityEngine;

public class SyringeTrigger : MonoBehaviour
{
    [SerializeField] Player player;

    private void OnTriggerEnter(Collider other)
    {
        if (!GameManager.Instance.IsServer) return;
        //Debug.Log("1");
        if (!player.isRevivable.Value) return;
        //Debug.Log("2");
        if (other.gameObject.layer == 6)
        {
            //Debug.Log("3");
            Item item = other.gameObject.transform.parent.GetComponent<Item>();
            if (item.itemName == "syringe" && item.isPickedUp)
            {
                //Debug.Log("4");
                player.ReviveClientRPC();
                ItemManager.Instance.DespawnItem(item);
            }
        }
    }
}
