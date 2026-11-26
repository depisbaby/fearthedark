using JetBrains.Annotations;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class ExitTrigger : MonoBehaviour
{
    public List<Player> playersAtExit = new List<Player>();
    public List<Item> itemsAtExit = new List<Item>();

    int tick;

    private void FixedUpdate()
    {
        

        tick++;

        if (tick % 60 == 0)
        {
            
            CheckPlayers();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!GameManager.Instance.IsServer) return;

        if(other.gameObject.layer == 3)
        {
            Player player = other.gameObject.GetComponent<Player>();
            if (!playersAtExit.Contains(player))
            {
                playersAtExit.Add(player);
            }
        }

        if(other.gameObject.layer == 6) 
        { 
            Item item = other.gameObject.GetComponent<Item>();
            if(!itemsAtExit.Contains(item))
            {
                itemsAtExit.Add(item);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!GameManager.Instance.IsServer) return;

        if (other.gameObject.layer == 3)
        {
            Player player = other.gameObject.GetComponent<Player>();
            if (playersAtExit.Contains(player))
            {
                playersAtExit.Remove(player);
            }
        }

        if(other.gameObject.layer == 6)
        {
            Item item = other.gameObject.GetComponent<Item>();
            if (itemsAtExit.Contains(item))
            {
                itemsAtExit.Remove(item);
            }
        }
    }

    void CheckPlayers()
    {
        if (!GameManager.Instance.IsServer) return;

        bool readyToLeave = true;
        foreach(Player player in GameManager.Instance.players)
        {
            if (!playersAtExit.Contains(player))
            {
                readyToLeave = false;
            }
        }

        if (readyToLeave) {
            GameManager.Instance.ExitToMainMenu("You escaped the mansion.");
        }
    }
}
