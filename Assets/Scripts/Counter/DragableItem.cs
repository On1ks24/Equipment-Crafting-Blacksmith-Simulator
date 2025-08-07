using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Linq;
using System;

public class DragableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private Vector3 startPosition;
    public GameObject weaponPrefabInstance;
    private WeaponData weaponData;
    

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = FindAnyObjectByType<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Initialize(WeaponData weapon)
    {
        weaponData = weapon;
    }
    public System.Random random = new System.Random();
    public void OnBeginDrag(PointerEventData eventData)
    {
        int y = random.Next(7, 10);
        ClientManager.Instance.ASSound.PlayOneShot(ClientManager.Instance.sounds[y]);
        if (canvas == null)
        {
            return;
        }

        if (weaponData == null || weaponData.prefab == null)
        {
            return;
        }

        // Проверка, принят ли заказ
        if (!ClientManager.Instance.isOrderAccepted)
        {
            return;
        }

        canvasGroup.blocksRaycasts = false;
        startPosition = rectTransform.anchoredPosition;
        // Создаем экземпляр префаба оружия
        GameManager.Instance.CurrentSellWeapon = weaponData;
        weaponPrefabInstance = Instantiate(weaponData.prefab, ClientManager.Instance.coun);

        // Насильно перемещаем префаб на координаты (0, 0, 0)
        weaponPrefabInstance.transform.localPosition = Vector3.zero;
        if(GameManager.Instance.BigDetails.Contains(weaponData.Type))
        { 
            if(weaponData.Type== GameManager.Instance.BigDetails[0])
            {
                weaponPrefabInstance.transform.localScale = new Vector3(40, 40, 40);
            }
            else if (weaponData.Type == GameManager.Instance.BigDetails[1])
            {
                weaponPrefabInstance.transform.localScale = new Vector3(35, 35, 35);
            }
            else if (weaponData.Type == GameManager.Instance.BigDetails[4])
            {
                weaponPrefabInstance.transform.localScale = new Vector3(55, 55, 45);
            }
            else if (weaponData.Type == GameManager.Instance.BigDetails[3])
            {
                weaponPrefabInstance.transform.localScale = new Vector3(45, 45, 45);
            }
            else if ((weaponData.Type == GameManager.Instance.BigDetails[5]))
            {
                weaponPrefabInstance.transform.localScale = new Vector3(45, 45, 45);
            }
            else
            {
                weaponPrefabInstance.transform.localScale = new Vector3(50, 50, 50);
            }
        }
        else
        {
            weaponPrefabInstance.transform.localScale = new Vector3(70,70, 80);
        }
        weaponPrefabInstance.transform.rotation = Quaternion.Euler(0, 0, 270f);

        // Устанавливаем order in layer
        Renderer renderer = weaponPrefabInstance.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = 2;
        }
        else
        {
            SpriteRenderer spriteRenderer = weaponPrefabInstance.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.sortingOrder = 2;
            }

        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (weaponPrefabInstance != null)
        {
            // Преобразуем координаты мыши в локальные координаты канваса
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)canvas.transform,
                Input.mousePosition,
                canvas.worldCamera,
                out Vector2 localPoint);

            weaponPrefabInstance.transform.localPosition = localPoint;
        }
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        rectTransform.anchoredPosition = startPosition;
        // Проверяем, находится ли оружие над панелью
        if (eventData.pointerEnter != null && eventData.pointerEnter.CompareTag("DropPanel"))
        {
            int y = random.Next(10, 12);
            ClientManager.Instance.ASSound.PlayOneShot(ClientManager.Instance.sounds[y]);
            ClientManager.Instance.CurrentListWeaponsDragged[ClientManager.Instance.CurrentPage-1]= weaponData;
            if(weaponData!=null)
            {
                GameManager.Instance.WeaponInventory[weaponData] -= 1;
            }
            InventoryManager.Instance.i = 1;
            if (weaponPrefabInstance != null)
            {
                weaponPrefabInstance.transform.localPosition = new Vector3(-85, -308, 1);
                weaponPrefabInstance.tag = "blade";
            }
            ClientManager.Instance.o = 1;

        }
        else
        {
            Destroy(weaponPrefabInstance);
        }
    }
}