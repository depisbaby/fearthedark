using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public static HUD Instance;
    private void Awake()
    {
        Instance = this;
    }

    public Image blindFold;
    public TMPro.TMP_Text innerThought;

    public GameObject normalCrosshair;
    public GameObject interactCrosshair;


    struct InnerThought
    {
        public string message;
        public float displayTime;
    }

    public void SetBlind(bool blind)
    {
        blindFold.gameObject.SetActive(blind);
    }

    private void Update()
    {
        
    }

    public async void ShowInnerThought(string message, float duration)
    {
        innerThought.text = "";
        for (int i = 0; i < message.Length; i++)
        {
            innerThought.text = innerThought.text + message[i];
            await Task.Delay(UnityEngine.Random.Range(50, 100));
        }

        await Task.Delay((int)(1000.0f * duration));
        
        while(innerThought.text != "")
        {
            innerThought.text = innerThought.text.Substring(0, innerThought.text.Length - 1);
            await Task.Delay(UnityEngine.Random.Range(10, 50));
        }
    }

    public void SetCrossHair(int id)
    {
        if(id == 0){
            normalCrosshair.SetActive(true);
            interactCrosshair.SetActive(false);
        }

        if (id == 1) {
            normalCrosshair.SetActive(false);
            interactCrosshair.SetActive(true);
        }
    }
}
