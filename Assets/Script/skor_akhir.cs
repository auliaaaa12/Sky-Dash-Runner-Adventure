using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class skor_akhir : MonoBehaviour
{
    public TMP_Text skor_T, rangking_T;

    public soalmanager soalManager;

    void Start()
    {
        if (soalManager != null)
            soalManager = FindObjectOfType<soalmanager>();
        skor_T.text = soalManager.skor.ToString();  
        if (soalManager.skor >= 80)
        {
            rangking_T.text = "Excellent";
        }
        else if (soalManager.skor >= 60)
        {
            rangking_T.text = "Good job";
        }
        else if (soalManager.skor >= 40)
        {
            rangking_T.text = "Try again";
        }
        else
        {
            rangking_T.text = "You bad";
        }
    }
}
