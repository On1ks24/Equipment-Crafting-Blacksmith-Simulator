using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Zamochek : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
        foreach (GameObject j in parts)
        {
            Destroy(j);
        }
        if (YG.YG2.envir.language == "ru")
        {
            SmeltingManager.Instance.GoConsole("Недостаточный уровень горна");
        }
        else if (YG.YG2.envir.language == "en")
        {
            SmeltingManager.Instance.GoConsole("Insufficient forge level");
        }
    }
}
