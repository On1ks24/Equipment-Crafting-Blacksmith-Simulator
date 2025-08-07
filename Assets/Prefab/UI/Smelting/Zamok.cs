using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Zamok : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        foreach (MaterialData y in GameManager.Instance.Materials)
        {
            SmeltingManager.Instance.Currentminus[y.Name] = 0;
        }
        foreach (Ore y in GameManager.Instance.Ores)
        {
            SmeltingManager.Instance.Currentminus[y.Name] = 0;
        }
        GameObject clickedObject = gameObject;
        Image NameText = clickedObject.transform.Find("Ico/Image").GetComponent<Image>();
        foreach (MaterialData m in GameManager.Instance.Materials)
        {
            Image ic = m.prefab.GetComponent<Image>();
            if (ic.sprite == NameText.sprite)
            {
                SmeltingManager.Instance.CurrentDataItem = m;
            }
        }
        foreach (Blade o in GameManager.Instance.Blades)
        {
            Image ic = o.Icon.GetComponent<Image>();
            if (ic.sprite == NameText.sprite)
            {
                SmeltingManager.Instance.CurrentDataItem = o;
            }
        }
        SmeltingManager.Instance.FiltersButton(SmeltingManager.Instance.CurrentDataItem);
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
        SmeltingManager.Instance.ASSound.PlayOneShot(SmeltingManager.Instance.sounds[5]);
    }
}
