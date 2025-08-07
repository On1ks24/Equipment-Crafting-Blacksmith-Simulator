using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using YG;

public class AssemblingManager : MonoBehaviour
{
    public static AssemblingManager Instance;
    public GameObject inventorySlotPrefab;
    public Transform weaponGridLayoutGroup; // Grid для оружия
    public Transform detailGridLayoutGroup; // Grid для деталей
    public Transform spawnPoint; // Точка, где будет появляться префаб клинка
    public GameObject nado;
    public Transform detailSpawnPoint; // Точка, куда можно перетащить деталь
    public Canvas canvas; // Ссылка на канвас
    public TypeWeapon TwoSword;
    public TypeWeapon Knife;
    public TypeWeapon Spear;
    public TypeWeapon Sword;

    public Blade selectedBlade; // Выбранный клинок
    private Detail selectedDetail; // Выбранная деталь
    private GameObject draggedDetail; // Перетаскиваемая деталь
    private bool isDragging; // Флаг для отслеживания состояния перетаскивания
    public GameObject sborka;
    public GameObject plavka;
    public int i;
    public Vector2 check;
    public Text minusderevo;
    public Text minusIron;

    public Text Wood;
    public Text Iron;
    public Ore Wood1;
    public MaterialData Iron1;

    public AudioClip[] sounds;
    public AudioSource ASSound;

    public int InventoryPage = 0;
    public Button Up;
    public Button Down;
    public GameObject Ramka;


    public Image strelup;
    public Image streldown;

    public Image BLL;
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
        detailGridLayoutGroup.gameObject.SetActive(false);
        nado.SetActive(false);
    }

    void Update()
    {    
        if (GameManager.Instance.OreInventory[Wood1] > 99)
        {
            Wood.text = "99+";
        }
        else
        {
            Wood.text = GameManager.Instance.OreInventory[Wood1].ToString();
        }
        if (GameManager.Instance.MaterialInventory[Iron1] > 99)
        {
            Iron.text = "99+";
        }
        else
        {
            Iron.text = GameManager.Instance.MaterialInventory[Iron1].ToString();
        }
        if (selectedBlade!=null)
        {
            int w = 0;
            GameObject[] details = GameObject.FindGameObjectsWithTag("detail");
            for (int s = 0; s < selectedBlade.Weapon.Type.Details.Count; s++)
            {
                if (selectedBlade.Weapon.Type.Details[s].ore == null)
                {
                    if (GameManager.Instance.MaterialInventory[selectedBlade.Weapon.Type.Details[s].material] >= selectedBlade.Weapon.Type.Details[s].AmountMateial)
                    {
                        w++;
                    }
                }
                else
                {
                    if (GameManager.Instance.OreInventory[selectedBlade.Weapon.Type.Details[s].ore] >= selectedBlade.Weapon.Type.Details[s].AmountMateial)
                    {
                        w++;
                    }
                }
            }
            int der = 0;
            int ir = 0;
            for (int s = 0; s < selectedBlade.Weapon.Type.Details.Count; s++)
            {
                if (selectedBlade.Weapon.Type.Details[s].ore == null)
                {
                    ir += selectedBlade.Weapon.Type.Details[s].AmountMateial;
                }
                else
                {
                    der += selectedBlade.Weapon.Type.Details[s].AmountMateial;
                }
            }
            if(der > 0)
            {
                minusderevo.text = "-" + der.ToString();
            }
            if(ir> 0) 
            {
                minusIron.text = "-" + ir.ToString();
            }
            if (GameManager.Instance.OreInventory[Wood1] < der || GameManager.Instance.MaterialInventory[Iron1] < ir)
            {
                BLL.gameObject.SetActive(true);
            }
            else if(details.Length == selectedBlade.Weapon.Type.Details.Count && w == selectedBlade.Weapon.Type.Details.Count)
            {
                BLL.gameObject.SetActive(false);
            }
            else
            {
                BLL.gameObject.SetActive(true);
            }
            if (GameManager.Instance.OreInventory[Wood1]<der)
            {
                Wood.color = Color.red;
            }
            else
            {
                Wood.color = Color.white;
            }
            if (GameManager.Instance.MaterialInventory[Iron1] < ir)
            {
                Iron.color = Color.red;
            }
            else
            {
                Iron.color = Color.white;
            }
        }
        else
        {
            BLL.gameObject.SetActive(true);
            minusIron.text = "";
            minusderevo.text = "";
        }
        if (InventoryPage == 0)
        {
            strelup.color = new Color(53f / 255f, 53f / 255f, 53f / 255f, 1f);
            Up.interactable = false;
        }
        else
        {
            strelup.color = new Color(156f / 255f, 156f / 255f, 156f / 255f, 1f);
            Up.interactable = true;
        }
        int d = 0;
        foreach(int t in GameManager.Instance.BladeInventory.Values)
        {
            d += t;
        }
        if(InventoryPage*4==d && d!=0)
        {
            InventoryPage--;
            i = 1;
        }
        if (InventoryPage == (d - 1) / 4)
        {
            streldown.color = new Color(53f / 255f, 53f / 255f, 53f / 255f, 1f);
            Down.interactable = false;
        }
        else
        {
            streldown.color = new Color(156f / 255f, 156f / 255f, 156f / 255f, 1f);
            Down.interactable = true;
        }
        if (i == 1)
        {

            foreach (Transform child in weaponGridLayoutGroup)
            {
                Destroy(child.gameObject);
            }
            int ty = 0;
            foreach(int i2 in GameManager.Instance.BladeInventory.Values)
            {
                ty += i2;
            }
            int startIndex = InventoryPage * 4;
            int endIndex = startIndex + 4;
            if (endIndex > ty)
            {
                endIndex = ty;
            }
            int currentIndex = 0;
            foreach (var blade in GameManager.Instance.BladeInventory)
            {
                for (int i = 0; i < blade.Value; i++)
                {
                    if (currentIndex >= startIndex && currentIndex < endIndex)
                    {
                        AddWeaponToInventory(blade.Key);
                    }
                    currentIndex++;
                }
            }
            i = 0;
        }

        if (isDragging && draggedDetail != null)
        {

            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            draggedDetail.transform.position = mousePosition;
            // Проверяем, находится ли деталь в правильной позиции
            if (IsDetailInCorrectPosition(draggedDetail.transform.localPosition, check))
            {
                draggedDetail.transform.localPosition = check;
                ASSound.PlayOneShot(sounds[5]);
                if(selectedBlade.Weapon.Type==TwoSword || selectedBlade.Weapon.Type == Knife || selectedBlade.Weapon.Type == Sword || selectedBlade.Weapon.Type == Spear)
                {
                    SpriteRenderer spriteRenderer = draggedDetail.GetComponent<SpriteRenderer>();
                    spriteRenderer.sortingOrder = 4;
                }
                else
                {
                    SpriteRenderer spriteRenderer = draggedDetail.GetComponent<SpriteRenderer>();
                    spriteRenderer.sortingOrder = 3;
                }
                isDragging = false; // Останавливаем перетаскивание
                RemoveDetailFromGrid(selectedDetail);
                draggedDetail = null;
            }
            else if (Input.GetMouseButtonUp(0))
            {
                Destroy(draggedDetail);
                isDragging = false;
            }
        }
    }
    public void DownInv()
    {
        ASSound.PlayOneShot(sounds[7]);
        InventoryPage += 1;
        i = 1;
    }
    public void UpInv()
    {
        ASSound.PlayOneShot(sounds[7]);
        InventoryPage -= 1;
        i = 1;
    }
    void RemoveDetailFromGrid(Detail detail)
    {
        // Находим и уничтожаем дочерний объект в GridLayoutGroup
        foreach (Transform child in detailGridLayoutGroup)
        {
            InventorySlot slot = child.GetComponent<InventorySlot>();
            if (slot != null && slot.Detail == detail)
            {
                Destroy(child.gameObject);
                break;
            }
        }
    }
    void AddWeaponToInventory(Blade blade)
    {
        GameObject slot = Instantiate(inventorySlotPrefab, weaponGridLayoutGroup);
        // Спавним префаб оружия внутри ячейки
        GameObject weaponIconInstance = Instantiate(blade.Icon, slot.transform);
        RectTransform rectTransform = weaponIconInstance.GetComponent<RectTransform>();
        if(blade.Weapon.Type!=Knife)
        {
            rectTransform.anchoredPosition = new Vector3(0, 0, 0);
        }
        else
        {
            rectTransform.anchoredPosition = new Vector3(-35.3f, -35f, 0);
        }
        weaponIconInstance.transform.localScale = new Vector3(1.875f,1.875f,1.875f);
        Image imageComponent = weaponIconInstance.GetComponent<Image>();
        imageComponent.raycastTarget = false;
        // Добавляем компонент для обработки кликов
        InventorySlot inventorySlot = slot.AddComponent<InventorySlot>();
        inventorySlot.Blade = blade;
        inventorySlot.OnClick += OnSlotClick;
    }

    void OnSlotClick(GameObject slot)
    {
        Ramka.SetActive(false);
        // Сохраняем выбранный клинок
        selectedBlade = slot.GetComponent<InventorySlot>().Blade;

        // Спавним префаб выбранного клинка
        SpawnSelectedBlade();
    }

    public System.Random random = new System.Random();

    void SpawnSelectedBlade()
    {
        if (selectedBlade != null)
        {
            int y = random.Next(1, 3);
            ASSound.PlayOneShot(sounds[y]);
            GameObject bladeInstance;
            Canvas canvas = FindFirstObjectByType<Canvas>();
            // Спавним префаб выбранного клинка
            if (selectedBlade.Weapon.Type == TwoSword)
            {
                // Создаем новый объект и делаем его дочерним элементом Canvas
                Vector3 vector3 = new Vector3(spawnPoint.position.x + 1, spawnPoint.position.y, spawnPoint.position.z);
                bladeInstance = Instantiate(selectedBlade.prefab, vector3, spawnPoint.rotation, canvas.transform);
            }
            else
            {
                bladeInstance = Instantiate(selectedBlade.prefab, spawnPoint.position, spawnPoint.rotation, canvas.transform);
            }
            // Устанавливаем order in layer
            Renderer bladeRenderer = bladeInstance.GetComponent<Renderer>();
            if (bladeRenderer != null)
            {
                bladeRenderer.sortingOrder = 3;
            }
            if (selectedBlade.Weapon.Type == GameManager.Instance.BigDetails[1])
            {
                bladeRenderer.sortingOrder = 4;
            }

        // Устанавливаем rotation по оси Z
        bladeInstance.transform.rotation = Quaternion.Euler(0, 0, selectedBlade.degrees);
            if (selectedBlade.Weapon.Type==Spear)
            {
                bladeInstance.transform.localScale = new Vector3(50f, 50f, 50f);
            }
            else
            {
                bladeInstance.transform.localScale = new Vector3(75f, 75f, 75f);
            }
            bladeInstance.tag = "blade";
            // Отображаем панель с деталями
            ShowDetailsPanel();
        }
    }
    public GameObject Panelka;
    void ShowDetailsPanel()
    {
        Panelka.SetActive(true);
        detailGridLayoutGroup.gameObject.SetActive(true);
        nado.SetActive(true);
        foreach (Transform child in detailGridLayoutGroup)
        {
            Destroy(child.gameObject);
        }

        foreach (var detail in selectedBlade.Weapon.Type.Details)
        {
            AddDetailToInventory(detail);
        }
    }

    void AddDetailToInventory(Detail detail)
    {
        GameObject slot = Instantiate(inventorySlotPrefab, detailGridLayoutGroup);
        // Спавним префаб детали внутри ячейки
        GameObject detailIconInstance = Instantiate(detail.Icon, slot.transform);
        detailIconInstance.transform.localPosition = Vector3.zero;
        detailIconInstance.transform.localScale = Vector3.one;

        // Добавляем компонент для обработки кликов
        InventorySlot inventorySlot = slot.AddComponent<InventorySlot>();
        inventorySlot.Detail = detail;
        inventorySlot.OnClick += OnDetailSlotClick;
    }

    public void OnDetailSlotClick(GameObject slot)
    {
        int y = random.Next(3, 5);
        ASSound.PlayOneShot(sounds[y]);
        selectedDetail = slot.GetComponent<InventorySlot>().Detail;
        // Спавним префаб детали внутри канваса при зажатии ЛКМ
        draggedDetail = Instantiate(selectedDetail.prefab, canvas.transform);
        draggedDetail.tag = "detail";
        if (selectedBlade == GameManager.Instance.Blades[12])
        {
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            check = new Vector2(0, -103);


        }
        else if (selectedBlade == GameManager.Instance.Blades[25])
        {
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            check = new Vector2(-20.5f, -85);


        }
        else if (selectedBlade == GameManager.Instance.Blades[26])
        {
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            check = new Vector2(-50, -80);


        }
        else if (selectedBlade == GameManager.Instance.Blades[29])
        {
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            check = new Vector2(-13, -85);

        }
        else if (selectedBlade == GameManager.Instance.Blades[30])
        {
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            check = new Vector2(0, -80);

        }
        else if (selectedBlade == GameManager.Instance.Blades[31])
        {
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            check = new Vector2(-22, -71);

        }
        else if (selectedBlade == GameManager.Instance.Blades[49])
        {
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            check = new Vector2(-46, -33);

        }
        else if (selectedBlade == GameManager.Instance.Blades[50])
        {
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            check = new Vector2(-29, -37);

        }
        else if (selectedBlade == GameManager.Instance.Blades[51])
        {
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            check = new Vector2(-29, -35.5f);

        }
        else if (selectedBlade == GameManager.Instance.Blades[52])
        {
            draggedDetail.transform.localScale = new Vector3(60, 60, 60);
            check = new Vector2(-140, -39);

        }
        else if (selectedBlade == GameManager.Instance.Blades[53])
        {
            draggedDetail.transform.localScale = new Vector3(60, 60, 60);
            check = new Vector2(-121, -63);

        }
        else if (selectedBlade == GameManager.Instance.Blades[54])
        {
            draggedDetail.transform.localScale = new Vector3(60, 60, 60);
            check = new Vector2(-180, -21);

        }
        else if (selectedBlade == GameManager.Instance.Blades[55])
        {
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            check = new Vector2(-45, -27);

        }
        else if (selectedBlade == GameManager.Instance.Blades[1])
        {
            SpriteRenderer spriteRenderer11 = draggedDetail.GetComponent<SpriteRenderer>();
            SpriteRenderer spriteRenderer22 = selectedBlade.Weapon.Type.Details[0].prefab.GetComponent<SpriteRenderer>();
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            if (spriteRenderer11.sprite == spriteRenderer22.sprite)
            {
                check = new Vector2(-15, -85);
            }
            else
            {
                check = new Vector2(80, -85);
            }

        }
        else if (selectedBlade == GameManager.Instance.Blades[3])
        {
            SpriteRenderer spriteRenderer11 = draggedDetail.GetComponent<SpriteRenderer>();
            SpriteRenderer spriteRenderer22 = selectedBlade.Weapon.Type.Details[0].prefab.GetComponent<SpriteRenderer>();
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            if (spriteRenderer11.sprite == spriteRenderer22.sprite)
            {
                check = new Vector2(-4, -85);
            }
            else
            {
                check = new Vector2(91, -85);
            }

        }
        else if (selectedBlade == GameManager.Instance.Blades[5])
        {
            SpriteRenderer spriteRenderer11 = draggedDetail.GetComponent<SpriteRenderer>();
            SpriteRenderer spriteRenderer22 = selectedBlade.Weapon.Type.Details[0].prefab.GetComponent<SpriteRenderer>();
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            if (spriteRenderer11.sprite == spriteRenderer22.sprite)
            {
                check = new Vector2(-34, -89);
            }
            else
            {
                check = new Vector2(61, -89);
            }

        }
        else if (selectedBlade == GameManager.Instance.Blades[6])
        {
            SpriteRenderer spriteRenderer11 = draggedDetail.GetComponent<SpriteRenderer>();
            SpriteRenderer spriteRenderer22 = selectedBlade.Weapon.Type.Details[0].prefab.GetComponent<SpriteRenderer>();
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            if (spriteRenderer11.sprite == spriteRenderer22.sprite)
            {
                check = new Vector2(-43, -85);
            }
            else
            {
                check = new Vector2(51, -85);
            }

        }
        else if (selectedBlade == GameManager.Instance.Blades[7])
        {
            SpriteRenderer spriteRenderer11 = draggedDetail.GetComponent<SpriteRenderer>();
            SpriteRenderer spriteRenderer22 = selectedBlade.Weapon.Type.Details[0].prefab.GetComponent<SpriteRenderer>();
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            if (spriteRenderer11.sprite == spriteRenderer22.sprite)
            {
                check = new Vector2(-25, -86);
            }
            else
            {
                check = new Vector2(70, -86);
            }

        }
        else if (selectedBlade.Weapon.Type==Knife)
        {
            draggedDetail.transform.localScale = new Vector3(50, 50, 50);
            check = selectedDetail.posi;

        }
        else if (selectedBlade == GameManager.Instance.Blades[16])
        {
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            check = new Vector2(-34, -86);

        }
        else if (selectedBlade == GameManager.Instance.Blades[17])
        {
            draggedDetail.transform.localScale = new Vector3(60, 60, 60);
            check = new Vector2(-96, -86);

        }
        else if (selectedBlade == GameManager.Instance.Blades[18])
        {
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            check = new Vector2(-33, -88);

        }
        else if (selectedBlade == GameManager.Instance.Blades[20])
        {
            draggedDetail.transform.localScale = new Vector3(60, 60, 60);
            check = new Vector2(-93, -87);

        }
        else if (selectedBlade == GameManager.Instance.Blades[23])
        {
            draggedDetail.transform.localScale = new Vector3(60, 60, 60);
            check = new Vector2(-92, -85);

        }
        else
        {
            draggedDetail.transform.localScale = new Vector3(75, 75, 75);
            check = selectedDetail.posi;

        }
        draggedDetail.transform.rotation = Quaternion.Euler(0, 0, selectedDetail.degree);
        SpriteRenderer spriteRenderer44 = draggedDetail.GetComponent<SpriteRenderer>();
        spriteRenderer44.sortingOrder = 2;
        // Устанавливаем order in layer
        isDragging = true;
    }

    bool IsDetailInCorrectPosition(Vector2 position, Vector2 position1)
    {
        // Проверяем, находится ли деталь в правильной позиции
        return Vector2.Distance(position, position1) < 10f;
    }
    public void OnDetailSlotRelease()
    {
        if (draggedDetail != null && !isDragging)
        {
            // Уничтожаем деталь, если она не в правильной позиции
            if (!IsDetailInCorrectPosition(draggedDetail.transform.position, check))
            {
                Destroy(draggedDetail);
            }
        }
    }
    public void exit()
    {
        Panelka.SetActive(false);
        SmeltingManager.Instance.GoToSborkaBull = false;
        SmeltingManager.Instance.chain.SetInteger("dima", 0);
        SmeltingManager.Instance.Canvas.sortingOrder = 1;
        foreach (Transform child in weaponGridLayoutGroup)
        {
            Destroy(child.gameObject);
        }
        foreach (Transform child in detailGridLayoutGroup)
        {
            Destroy(child.gameObject);
        }
        if (selectedBlade != null)
        {
            Destroy(GameObject.FindGameObjectWithTag("blade"));
        }
        GameObject[] detailObjects = GameObject.FindGameObjectsWithTag("detail");
        foreach (GameObject detailObject in detailObjects)
        {
            Destroy(detailObject);
        }
        nado.SetActive(false);
        plavka.SetActive(false);
        sborka.SetActive(false);
        ASSound.PlayOneShot(sounds[0]);
    }
    
    public void Access()
    {
        GameObject[] details = GameObject.FindGameObjectsWithTag("detail");
        int w = 0;
        if(selectedBlade!=null)
        {
            for (int s = 0; s < selectedBlade.Weapon.Type.Details.Count; s++)
            {
                if(selectedBlade.Weapon.Type.Details[s].ore==null)
                {
                    if (GameManager.Instance.MaterialInventory[selectedBlade.Weapon.Type.Details[s].material] >= selectedBlade.Weapon.Type.Details[s].AmountMateial)
                    {
                        w++;
                    }
                }
                else
                {
                    if (GameManager.Instance.OreInventory[selectedBlade.Weapon.Type.Details[s].ore] >= selectedBlade.Weapon.Type.Details[s].AmountMateial)
                    {
                        w++;
                    }
                }
            }
            if (details.Length == selectedBlade.Weapon.Type.Details.Count)
            {
                if (w == selectedBlade.Weapon.Type.Details.Count)
                {
                    ASSound.PlayOneShot(sounds[6]);
                    Destroy(GameObject.FindGameObjectWithTag("blade"));
                    foreach (GameObject detail in details)
                    {
                        Destroy(detail);
                    }
                    GameManager.Instance.WeaponInventory[selectedBlade.Weapon] += 1;
                    YG2.saves.schet += 1;
                    GameManager.Instance.BladeInventory[selectedBlade] -= 1;
                    i = 1;
                    YG2.saves.energy -= 1;
                    nado.SetActive(false);
                    InventoryManager.Instance.i = 1;
                    for (int s = 0; s < selectedBlade.Weapon.Type.Details.Count; s++)
                    {
                        if (selectedBlade.Weapon.Type.Details[s].ore == null)
                        {
                            GameManager.Instance.MaterialInventory[selectedBlade.Weapon.Type.Details[s].material] -= selectedBlade.Weapon.Type.Details[s].AmountMateial;
                            SmeltingManager.Instance.nado = 1;
                        }
                        else
                        {
                            GameManager.Instance.OreInventory[selectedBlade.Weapon.Type.Details[s].ore] -= selectedBlade.Weapon.Type.Details[s].AmountMateial;
                            SmeltingManager.Instance.nado = 1;
                        }
                    }
                    selectedBlade = null;
                    Ramka.SetActive(true);
                    Panelka.SetActive(false);
                }
                else
                {
                    GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
                    foreach (GameObject j in parts)
                    {
                        Destroy(j);
                    }
                    if (YG2.envir.language == "ru")
                    {
                        SmeltingManager.Instance.GoConsole("Не хватает ресурсов");
                    }
                    else if (YG2.envir.language == "en")
                    {
                        SmeltingManager.Instance.GoConsole("Not enough resources");
                    }
                }
            }
            else
            {
                GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
                foreach (GameObject j in parts)
                {
                    Destroy(j);
                }
                if (YG2.envir.language == "ru")
                {
                    SmeltingManager.Instance.GoConsole("Соберите оружие");
                }
                else if (YG2.envir.language == "en")
                {
                    SmeltingManager.Instance.GoConsole("Assemble the weapon");
                }
            }
        }
        else
        {
            GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
            foreach (GameObject j in parts)
            {
                Destroy(j);
            }
            if (YG2.envir.language == "ru")
            {
                SmeltingManager.Instance.GoConsole("Соберите оружие");
            }
            else if (YG2.envir.language == "en")
            {
                SmeltingManager.Instance.GoConsole("Assemble the weapon");
            }
        }
    }
    public void Restart()
    {
        Panelka.SetActive(false);
        ASSound.PlayOneShot(sounds[8]);
        Ramka.SetActive(true);
        Destroy(GameObject.FindGameObjectWithTag("blade"));
        GameObject[] details = GameObject.FindGameObjectsWithTag("detail");
        foreach (GameObject detail in details)
        {
            Destroy(detail);
        }
        i = 1;
        nado.SetActive(false);
        selectedBlade = null;
    }
}

public class InventorySlot : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
{
    public event System.Action<GameObject> OnClick;
    public Blade Blade;
    public Detail Detail;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (Blade != null)
        {
            OnClick?.Invoke(gameObject);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (Detail != null)
        {
            // Спавн детали только при удержании левой кнопки мыши
            AssemblingManager.Instance.OnDetailSlotClick(gameObject);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (Detail != null)
        {
            // Обработка отпускания левой кнопки мыши
            AssemblingManager.Instance.OnDetailSlotRelease();
        }
    }


}
