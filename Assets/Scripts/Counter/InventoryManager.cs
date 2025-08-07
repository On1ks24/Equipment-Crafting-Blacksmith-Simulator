using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public GameObject inventorySlotPrefab;
    public Transform gridLayoutGroup;

    public int i;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void Start()
    {
        i = 1;
    }

    void Update()
    {
        if(i==1)
        {
            foreach (Transform child in gridLayoutGroup)
            {
                Destroy(child.gameObject);
            }
            int startIndex = ClientManager.Instance.InventoryPage * 16;
            int endIndex = startIndex + 16;
            int ty = 0;
            foreach(int i2 in GameManager.Instance.WeaponInventory.Values)
            {
                ty += i2;
            }
            if(endIndex> ty)
            {
                endIndex= ty;
            }
            int currentIndex = 0;

            foreach (var weapon in GameManager.Instance.WeaponInventory)
            {
                for (int i = 0; i < weapon.Value; i++)
                {
                    if (currentIndex >= startIndex && currentIndex < endIndex)
                    {
                        AddWeaponToInventory(weapon.Key);
                    }
                    currentIndex++;
                }
            }
            i=0;
        }
    }

    void AddWeaponToInventory(WeaponData weapon)
    {
        GameObject slot = Instantiate(weapon.Icon, gridLayoutGroup);
        slot.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f); ;
        Image canvasGroup2 = slot.GetComponent<Image>();
        if(ClientManager.Instance.CurrentPage>0 && ClientManager.Instance.CurrentListWeaponsDragged[ClientManager.Instance.CurrentPage-1]==null)
        {
            canvasGroup2.raycastTarget = true;
        }
        else
        {
            canvasGroup2.raycastTarget = false;
        }
        DragableItem draggableWeapon = slot.AddComponent<DragableItem>();
        draggableWeapon.Initialize(weapon);
    }
}
