using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor.EventSystems;

using UnityEngine.EventSystems;

public class Navigation : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Player player;
    int nav = 0;
    public void OnPointerDown(PointerEventData pointereventData)
    {
        if (gameObject.name == "Nav left"){
            nav = 1;
        }
        if (gameObject.name == "Nav right"){
            nav = 2;
        }
        if (gameObject.name == "Nav jump"){
            player.jump();
        }
        
          
    }
    public void OnPointerUp(PointerEventData pointereventData)
    {
        if (gameObject.name == "Nav left" || gameObject.name == "Nav right"){
            nav = 0;
            player.stop();
        }
     
    } 
    void Update()
    {
        if (nav == 1){
            player.runleft();
        } else if (nav == 2){
            player.runright();
        }
        
    }
}
