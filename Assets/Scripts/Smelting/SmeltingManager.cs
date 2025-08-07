using Microsoft.Win32.SafeHandles;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Xml.Linq;

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

using Quaternion = UnityEngine.Quaternion;



public class SmeltingManager : MonoBehaviour
{
    public GameObject uved;
    public GameObject smelting;
    public AudioClip[] sounds;
    public AudioSource ASSound;
    public Canvas Canvas;
    public static SmeltingManager Instance;
    public int udar = 15;
    public DataItem CurrentFilter;
    // Руды и материалы
    public GameObject gridItemPrefab;
    public GameObject gridItemPrefabOre;
    public GameObject NotAvaible;
    public Transform gridContainerForMaterial;
    public Transform gridContainerForOre;

    public Animator chain;
    // Фильтры и оружия(слитки)
    public Button Short;
    public Button Long;
    public Transform GridForFilters;
    public Transform GridForOther;
    public Transform GridForSmelting; // Новый контейнер для переплавок
    public GameObject Filter;
    public GameObject Other;
    public GameObject Yellow;
    public GameObject Red;
    public TypeWeapon Axe;
    public TypeWeapon TwoAxe;
    public TypeWeapon Sword;
    public TypeWeapon TwoSword;

    private TypeWeapon currentWeaponType;
    public int maxConcurrentSmelts = 1; // Ограничение на количество одновременных переплавок
    private int currentSmelts = 0;

    // ТЕМПЕРАТУРА
    public float CurrentTemperature;
    public float CurrentTemperatureUP = 50f;
    public float MaxTemp = 1000f;

    //ПЛАВКА
    public GameObject newElement; // Новый элемент, который будет активироваться
    public GameObject prefabToSpawn; // Префаб, который будет спавниться внутри нового элемента
    public Slider slider;
    public Text progressText;
    private MaterialData CurrentMaterial;
    private Blade CurrentBlade;
    int count;

    //КОВКА
    public GameObject kovka322;
    public GameObject sborka322;
    public GameObject SborkaMetka;
    public float clickCooldown = 0.2f;
    private float lastClickTime = 0f;
    public Text Gotovo;
    public Text Udarte;
    public int CurrentUdar;
    
    public DataItem CurrentDataItem=null;

    public SpriteRenderer CurrentMeha1;
    public SpriteRenderer CurrentMeha2;
    public SpriteRenderer Gornnn;

    public Dictionary<string, int> Currentminus;
    public GameObject blackblock;

    public GameObject Console;
    public RectTransform viewport;
    public void Awake()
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
    public GameObject spark;
    void Start()
    {
        Currentminus=new Dictionary<string, int>();
        Short.gameObject.SetActive(false);
        Long.gameObject.SetActive(false);
        Filters();
        FiltersButton(GameManager.Instance.Materials[6]);
        Short.onClick.AddListener(OnShortClicked);
        Long.onClick.AddListener(OnLongClicked);
        if (!YG.YG2.envir.isDesktop)
        {
            spark.SetActive(false);
        }
    }
    public int nado = 0;
    private void Update()
    {
        if (slider.value == 1 && !hasPlayedSoundForA1)
        {
            ASSound.PlayOneShot(SmeltingManager.Instance.sounds[4]);
            hasPlayedSoundForA1 = true;
            hasPlayedSoundForA0 = false; // Сбрасываем флаг для другого условия
        }
        else if (slider.value == 0 && !hasPlayedSoundForA0)
        {
            hasPlayedSoundForA0 = true;
            hasPlayedSoundForA1 = false; // Сбрасываем флаг для другого условия
        }
        
        if (CurrentDataItem == null)
        {
            foreach (MaterialData y in GameManager.Instance.Materials)
            {
                Currentminus[y.Name] = 0;
            }
            foreach (Ore y in GameManager.Instance.Ores)
            {
                Currentminus[y.Name] = 0;
            }
        }
        else
        {
            if (CurrentDataItem is MaterialData material)
            {
                if(material.isAvaible)
                {
                    Currentminus["Дерево"] = 1;
                    if (material.ore == null)
                    {
                        if (material == GameManager.Instance.Materials[4] || material == GameManager.Instance.Materials[5])
                        {
                            Currentminus[material.material1.Name] = 2;
                        }
                        else
                        {
                            Currentminus[material.material1.Name] = 1;
                            Currentminus[material.material2.Name] = 1;
                        }
                    }
                    else
                    {
                        Currentminus[material.ore.Name] = 2;
                    }
                }
            }
            else if (CurrentDataItem is Blade bl)
            {
                if(bl.Material.isAvaible)
                {
                    Currentminus["Уголь"] = 1;
                    Currentminus[bl.Material.Name] = bl.Amount;
                }
            }
        }
        if(nado==1)
        {
            UpdateOre();
            nado = 0;
        }
        int r = 0;
        foreach (Blade k in GameManager.Instance.BladeInventory.Keys)
        {
            r += GameManager.Instance.BladeInventory[k];
        }
        if(r>0)
        {
            SborkaMetka.SetActive(true);
        }
        else
        {
            SborkaMetka.SetActive(false);
        }
    }

    public void UpdateOre()
    {
        foreach (Transform child in gridContainerForMaterial.transform)
        {
            Destroy(child.gameObject);
        }

        foreach (Transform child in gridContainerForOre.transform)
        {
            Destroy(child.gameObject);
        }
        DisplayItems(GameManager.Instance.OreInventory);
        DisplayItems(GameManager.Instance.MaterialInventory);
    }
    public void DisplayItems<T>(Dictionary<T, int> items) where T : ScriptableObject
    {
        foreach (var item in items)
        {
            if (item.Key is Ore ore)
            {
                if (ore.Name == "Дерево" || ore.Name == "Уголь")
                {
                    GameObject gridItem = Instantiate(gridItemPrefab, gridContainerForMaterial);
                    Image iconImage = gridItem.transform.Find("Image").GetComponent<Image>();
                    Text countText = gridItem.transform.Find("Text").GetComponent<Text>();
                    Text countText2 = gridItem.transform.Find("TextCountForMake").GetComponent<Text>();
                    if (Currentminus[ore.Name]!=0)
                    {
                        countText2.text="-"+Currentminus[ore.Name].ToString();
                    }
                    iconImage.sprite = ore.prefab.GetComponent<Image>().sprite;
                    if(item.Value>99)
                    {
                        countText.text = "99+";
                    }
                    else
                    {
                        countText.text = item.Value.ToString();
                    }
                }
                else
                {
                    if (ore.isAvaible)
                    {
                        GameObject gridItem = Instantiate(gridItemPrefabOre, gridContainerForOre);
                        Image iconImage = gridItem.transform.Find("Image").GetComponent<Image>();
                        Text countText = gridItem.transform.Find("Text").GetComponent<Text>();
                        Text countText2 = gridItem.transform.Find("TextCountForMake").GetComponent<Text>();
                        if (Currentminus[ore.Name] != 0)
                        {
                            countText2.text = "-" + Currentminus[ore.Name].ToString();
                        }
                        iconImage.sprite = ore.prefab.GetComponent<Image>().sprite;
                        if (item.Value > 99)
                        {
                            countText.text = "99+";
                        }
                        else
                        {
                            countText.text = item.Value.ToString();
                        }
                    }
                    else
                    {
                        Instantiate(NotAvaible, gridContainerForOre);
                    }
                }
            }
            else if (item.Key is MaterialData material)
            {
                if (material.isAvaible)
                {
                    GameObject gridItem = Instantiate(gridItemPrefab, gridContainerForMaterial);
                    Image iconImage = gridItem.transform.Find("Image").GetComponent<Image>();
                    Text countText = gridItem.transform.Find("Text").GetComponent<Text>();
                    Text countText2 = gridItem.transform.Find("TextCountForMake").GetComponent<Text>();
                    if (Currentminus[material.Name] != 0)
                    {
                        countText2.text = "-" + Currentminus[material.Name].ToString();
                    }
                    iconImage.sprite = material.prefab.GetComponent<Image>().sprite;
                    if (item.Value > 99)
                    {
                        countText.text = "99+";
                    }
                    else
                    {
                        countText.text = item.Value.ToString();
                    }
                }
                else
                {
                    Instantiate(NotAvaible, gridContainerForMaterial);
                }
            }
        }
    }
    
    void Filters()
    {
        foreach (var item in GameManager.Instance.Filters)
        {
            if (item is MaterialData material)
            {
                GameObject gridItem = Instantiate(Filter, GridForFilters);
                Button FilterButton = gridItem.transform.Find("Button").GetComponent<Button>();
                Image Image = gridItem.transform.Find("Image").GetComponent<Image>();
                Image.sprite = material.prefab.GetComponent<Image>().sprite;
                FilterButton.onClick.AddListener(() => FiltersButton(item));
                FilterButton.onClick.AddListener(() => FilterSound());
            }
            else if (item is Blade weapon)
            {
                if (weapon.Weapon.Type != TwoAxe && weapon.Weapon.Type != TwoSword)
                {
                    GameObject gridItem = Instantiate(Filter, GridForFilters);
                    Button FilterButton = gridItem.transform.Find("Button").GetComponent<Button>();
                    Image Image = gridItem.transform.Find("Image").GetComponent<Image>();
                    Image.sprite = weapon.Weapon.Icon.GetComponent<Image>().sprite;
                    FilterButton.onClick.AddListener(() => FiltersButton(item));
                    FilterButton.onClick.AddListener(() => FilterSound());
                }
            }
        }
    }
    public void FilterSound()
    {
        ASSound.PlayOneShot(sounds[0]);
    }
    public void FiltersButton(DataItem item)
    {
        Image[] fil = new Image[6];
        int l = 0;
        foreach (Transform childTransform in GridForFilters.transform)
        {
            Transform blTransform = childTransform.Find("bl");
            if (blTransform != null)
            {
                Image g = blTransform.GetComponent<Image>();
                if (g != null && l < fil.Length)
                {
                    fil[l] = g;
                    l++;
                }
                else
                {
                    Debug.LogWarning("Component is not an Image or fil array is out of bounds.");
                }
            }
            else
            {
                Debug.LogWarning("Child does not have a transform named 'bl'.");
            }
        }

        if (item is MaterialData o)
        {
            fil[0].gameObject.SetActive(false);
            fil[1].gameObject.SetActive(true);
            fil[2].gameObject.SetActive(true);
            fil[3].gameObject.SetActive(true);
            fil[4].gameObject.SetActive(true);
            fil[5].gameObject.SetActive(true);
        }
        else if (item is Blade p)
        {
            if (p.Weapon.Type == Sword)
            {
                fil[0].gameObject.SetActive(true);
                fil[1].gameObject.SetActive(false);
                fil[2].gameObject.SetActive(true);
                fil[3].gameObject.SetActive(true);
                fil[4].gameObject.SetActive(true);
                fil[5].gameObject.SetActive(true);
            }
            else if (p.Weapon.Type == Axe)
            {
                fil[0].gameObject.SetActive(true);
                fil[1].gameObject.SetActive(true);
                fil[2].gameObject.SetActive(false);
                fil[3].gameObject.SetActive(true);
                fil[4].gameObject.SetActive(true);
                fil[5].gameObject.SetActive(true);
            }
            else if (p.Weapon.Type == GameManager.Instance.Weapons[35].Type)
            {
                fil[0].gameObject.SetActive(true);
                fil[1].gameObject.SetActive(true);
                fil[2].gameObject.SetActive(true);
                fil[3].gameObject.SetActive(false);
                fil[4].gameObject.SetActive(true);
                fil[5].gameObject.SetActive(true);
            }
            else if (p.Weapon.Type == GameManager.Instance.BigDetails[3])
            {
                fil[0].gameObject.SetActive(true);
                fil[1].gameObject.SetActive(true);
                fil[2].gameObject.SetActive(true);
                fil[3].gameObject.SetActive(true);
                fil[4].gameObject.SetActive(false);
                fil[5].gameObject.SetActive(true);
            }
            else if (p.Weapon.Type == GameManager.Instance.BigDetails[1])
            {
                fil[0].gameObject.SetActive(true);
                fil[1].gameObject.SetActive(true);
                fil[2].gameObject.SetActive(true);
                fil[3].gameObject.SetActive(true);
                fil[4].gameObject.SetActive(true);
                fil[5].gameObject.SetActive(false);
            }
        }
        CurrentFilter = item;
        foreach (Transform child in GridForOther.transform)
        {
            Destroy(child.gameObject);
        }
        if (item is Blade weapon)
        {
            currentWeaponType = weapon.Weapon.Type;
            ShowShortLongButtons(true);
            DisplayWeapons(weapon.Weapon.Type == Sword ? Sword : (weapon.Weapon.Type == Axe ? Axe : weapon.Weapon.Type));

        }
        else if (item is MaterialData material)
        {
            viewport.offsetMin = new UnityEngine.Vector2(viewport.offsetMin.x, 0f);
            ShowShortLongButtons(false);
            foreach (MaterialData materialData in GameManager.Instance.Materials)
            {
                if(materialData.isAvaible)
                {
                    GameObject gridItem = Instantiate(Other, GridForOther);
                    Image Chern = gridItem.transform.Find("Chern").GetComponent<Image>();
                    Image plav = gridItem.transform.Find("Plavit").GetComponent<Image>();
                    if (CurrentDataItem is MaterialData md)
                    {
                        if (materialData.Name == md.Name)
                        {
                            Chern.gameObject.SetActive(false);
                            plav.gameObject.SetActive(true);
                        }
                        else
                        {
                            Chern.gameObject.SetActive(true);
                            plav.gameObject.SetActive(false);
                        }
                    }
                    Image FilterButtonIcoImage = gridItem.transform.Find("Ico/Image").GetComponent<Image>();
                    Text NameText = gridItem.transform.Find("Name/Name_txt").GetComponent<Text>();
                    Image FilterButtonSize = gridItem.transform.Find("Size").GetComponent<Image>();
                    Text SizeText = gridItem.transform.Find("Size/Text").GetComponent<Text>();
                    Button PlavitButton = gridItem.transform.Find("Plavit/Button").GetComponent<Button>();
                    Image PlavitOsnova = gridItem.transform.Find("Plavit/Image").GetComponent<Image>();
                    Image PlavitFill = gridItem.transform.Find("Plavit/Image1").GetComponent<Image>();
                    Image PlavitBit = gridItem.transform.Find("Plavit/Image2").GetComponent<Image>();
                    FilterButtonIcoImage.sprite = materialData.prefab.GetComponent<Image>().sprite;
                    //FilterButtonIcoImage.rectTransform.sizeDelta = new UnityEngine.Vector3(90, 90, 0);
                    //FilterButtonIcoImage.transform.localPosition = new UnityEngine.Vector3(0, 0, 0);
                    RectTransform rectTransform = FilterButtonIcoImage.GetComponent<RectTransform>();
                    rectTransform.sizeDelta = new UnityEngine.Vector2(122, 98);
                    rectTransform.anchoredPosition = new UnityEngine.Vector3(0, 0, 0);
                    
                    if (YG.YG2.envir.language == "ru")
                    {
                        NameText.text = materialData.Name.ToString();
                    }
                    else if (YG.YG2.envir.language == "en")
                    {
                        NameText.text = materialData.Name_en.ToString();
                    }
                    FilterButtonSize.gameObject.SetActive(false);
                    SizeText.gameObject.SetActive(false);

                    if (materialData.ore!=null)
                    {
                        if (GameManager.Instance.OreInventory[materialData.ore] < 2 || GameManager.Instance.OreInventory[GameManager.Instance.Ores[0]] < 1)
                        {
                            Image zamok = gridItem.transform.Find("Plavit/zamok").GetComponent<Image>();
                            Button zamok1 = gridItem.transform.Find("Plavit/zamok").GetComponent<Button>();
                            GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
                            foreach (GameObject j in parts)
                            {
                                Destroy(j);
                            }
                            if (YG.YG2.envir.language == "ru")
                            {
                                zamok1.onClick.AddListener(() => GoConsole("Не хватает ресурсов"));
                            }
                            else if (YG.YG2.envir.language == "en")
                            {
                                zamok1.onClick.AddListener(() => GoConsole("Not enough resources"));
                            }
                            zamok.gameObject.SetActive(true);
                            PlavitOsnova.gameObject.SetActive(false);

                        }
                        else
                        {
                            Image zamok = gridItem.transform.Find("Plavit/zamok").GetComponent<Image>();
                            Button zamok1 = gridItem.transform.Find("Plavit/zamok").GetComponent<Button>();
                            GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
                            foreach (GameObject j in parts)
                            {
                                Destroy(j);
                            }
                            if (YG.YG2.envir.language == "ru")
                            {
                                zamok1.onClick.AddListener(() => GoConsole("Не хватает ресурсов"));
                            }
                            else if (YG.YG2.envir.language == "en")
                            {
                                zamok1.onClick.AddListener(() => GoConsole("Not enough resources"));
                            }
                            zamok.gameObject.SetActive(false);
                            PlavitOsnova.gameObject.SetActive(true);
                            PlavitButton.onClick.AddListener(() => StartSmelting(gridItem));
                        }
                    }
                    else
                    {
                        if (materialData == GameManager.Instance.Materials[4] || materialData == GameManager.Instance.Materials[5])
                        {
                            if (GameManager.Instance.MaterialInventory[materialData.material1] < 2 || GameManager.Instance.OreInventory[GameManager.Instance.Ores[0]] < 1)
                            {
                                Image zamok = gridItem.transform.Find("Plavit/zamok").GetComponent<Image>();
                                Button zamok1 = gridItem.transform.Find("Plavit/zamok").GetComponent<Button>();
                                GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
                                foreach (GameObject j in parts)
                                {
                                    Destroy(j);
                                }
                                if (YG.YG2.envir.language == "ru")
                                {
                                    zamok1.onClick.AddListener(() => GoConsole("Не хватает ресурсов"));
                                }
                                else if (YG.YG2.envir.language == "en")
                                {
                                    zamok1.onClick.AddListener(() => GoConsole("Not enough resources"));
                                }
                                zamok.gameObject.SetActive(true);
                                PlavitOsnova.gameObject.SetActive(false);
                            }
                            else
                            {
                                Image zamok = gridItem.transform.Find("Plavit/zamok").GetComponent<Image>();
                                Button zamok1 = gridItem.transform.Find("Plavit/zamok").GetComponent<Button>();
                                GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
                                foreach (GameObject j in parts)
                                {
                                    Destroy(j);
                                }
                                if (YG.YG2.envir.language == "ru")
                                {
                                    zamok1.onClick.AddListener(() => GoConsole("Не хватает ресурсов"));
                                }
                                else if (YG.YG2.envir.language == "en")
                                {
                                    zamok1.onClick.AddListener(() => GoConsole("Not enough resources"));
                                }
                                zamok.gameObject.SetActive(false);
                                PlavitOsnova.gameObject.SetActive(true);
                                PlavitButton.onClick.AddListener(() => StartSmelting(gridItem));
                            }
                        }
                        else
                        {
                            if (GameManager.Instance.MaterialInventory[materialData.material1] == 0 || GameManager.Instance.MaterialInventory[materialData.material2] == 0 || GameManager.Instance.OreInventory[GameManager.Instance.Ores[0]] < 1)
                            {
                                Image zamok = gridItem.transform.Find("Plavit/zamok").GetComponent<Image>();
                                Button zamok1 = gridItem.transform.Find("Plavit/zamok").GetComponent<Button>();
                                GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
                                foreach (GameObject j in parts)
                                {
                                    Destroy(j);
                                }
                                if (YG.YG2.envir.language == "ru")
                                {
                                    zamok1.onClick.AddListener(() => GoConsole("Не хватает ресурсов"));
                                }
                                else if (YG.YG2.envir.language == "en")
                                {
                                    zamok1.onClick.AddListener(() => GoConsole("Not enough resources"));
                                }
                                zamok.gameObject.SetActive(true);
                                PlavitOsnova.gameObject.SetActive(false);
                            }
                            else
                            {
                                Image zamok = gridItem.transform.Find("Plavit/zamok").GetComponent<Image>();
                                Button zamok1 = gridItem.transform.Find("Plavit/zamok").GetComponent<Button>();
                                GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
                                foreach (GameObject j in parts)
                                {
                                    Destroy(j);
                                }
                                if (YG.YG2.envir.language == "ru")
                                {
                                    zamok1.onClick.AddListener(() => GoConsole("Не хватает ресурсов"));
                                }
                                else if (YG.YG2.envir.language == "en")
                                {
                                    zamok1.onClick.AddListener(() => GoConsole("Not enough resources"));
                                }
                                zamok.gameObject.SetActive(false);
                                PlavitOsnova.gameObject.SetActive(true);
                                PlavitButton.onClick.AddListener(() => StartSmelting(gridItem));
                            }
                        }
                    }
                }
                else
                {
                    GameObject gridItem = Instantiate(Red, GridForOther);
                    Image Chern = gridItem.transform.Find("Chern").GetComponent<Image>();
                    Image FilterButtonIcoImage = gridItem.transform.Find("Ico/Image").GetComponent<Image>();
                    FilterButtonIcoImage.sprite = materialData.prefab.GetComponent<Image>().sprite;
                    
                }
            }
        }
    }
    public void GoConsole(string txt)
    {
        GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
        foreach (GameObject j in parts)
        {
            Destroy(j);
        }
        GameObject rrr = Instantiate(Console, Canvas.transform);
        Text tr= rrr.GetComponent<Text>();
        tr.text = txt;
    }
    void ShowShortLongButtons(bool show)
    {
        Short.gameObject.SetActive(show);
        Long.gameObject.SetActive(show);
    }
    public Image shorting;
    public Image longing;
    void OnShortClicked()
    {
        ASSound.PlayOneShot(sounds[0]);
        longing.gameObject.SetActive(true);
        shorting.gameObject.SetActive(false);
        DisplayWeapons(currentWeaponType == Sword ? Sword : Axe);
    }

    void OnLongClicked()
    {
        ASSound.PlayOneShot(sounds[0]);
        DisplayWeapons(currentWeaponType == Sword ? TwoSword : TwoAxe);
        longing.gameObject.SetActive(false);
        shorting.gameObject.SetActive(true);
    }

    void DisplayWeapons(TypeWeapon weaponType)
    {
        if (weaponType == Sword || weaponType == Axe)
        {
            viewport.offsetMin = new UnityEngine.Vector2(viewport.offsetMin.x, 48.3f);
            longing.gameObject.SetActive(true);
            shorting.gameObject.SetActive(false);
        }
        else if(weaponType == TwoAxe || weaponType == TwoSword)
        {
            viewport.offsetMin = new UnityEngine.Vector2(viewport.offsetMin.x, 48.3f);
            longing.gameObject.SetActive(false);
            shorting.gameObject.SetActive(true);
        }
        else
        {
            viewport.offsetMin = new UnityEngine.Vector2(viewport.offsetMin.x, 0f);
        }
        foreach (Transform child in GridForOther.transform)
        {
            Destroy(child.gameObject);
        }
        foreach (Blade wp in GameManager.Instance.Blades1)
        {
            if (wp.Weapon.Type == weaponType && wp.Material.isAvaible)
            {
                GameObject gridItem = Instantiate(Other, GridForOther);
                Image Chern = gridItem.transform.Find("Chern").GetComponent<Image>();
                Image plav = gridItem.transform.Find("Plavit").GetComponent<Image>();
                if (CurrentDataItem is Blade d)
                {
                    if (wp == d)
                    {
                        Chern.gameObject.SetActive(false);
                        plav.gameObject.SetActive(true);
                    }
                    else
                    {
                        Chern.gameObject.SetActive(true);
                        plav.gameObject.SetActive(false);
                    }
                }
                Image FilterButtonIcoImage = gridItem.transform.Find("Ico/Image").GetComponent<Image>();
                Text NameText = gridItem.transform.Find("Name/Name_txt").GetComponent<Text>();
                Image FilterButtonSize = gridItem.transform.Find("Size").GetComponent<Image>();
                Text SizeText = gridItem.transform.Find("Size/Text").GetComponent<Text>();
                if (weaponType == TwoAxe || weaponType == TwoSword)
                {
                    if (YG.YG2.envir.language == "ru")
                    {
                        SizeText.text = "Длинное";
                    }
                    else if (YG.YG2.envir.language == "en")
                    {
                        SizeText.text = "Long";
                    }
                }
                else
                {
                    if (YG.YG2.envir.language == "ru")
                    {
                        SizeText.text = "Короткое";
                    }
                    else if (YG.YG2.envir.language == "en")
                    {
                        SizeText.text = "Short";
                    }
                }
                Image FilterButtonPlavit = gridItem.transform.Find("Plavit").GetComponent<Image>();
                Button PlavitButton = gridItem.transform.Find("Plavit/Button").GetComponent<Button>();
                Image PlavitOsnova = gridItem.transform.Find("Plavit/Image").GetComponent<Image>();
                Image PlavitFill = gridItem.transform.Find("Plavit/Image1").GetComponent<Image>();
                Image PlavitBit = gridItem.transform.Find("Plavit/Image2").GetComponent<Image>();
                FilterButtonIcoImage.sprite = wp.Icon.GetComponent<Image>().sprite;
                if (YG.YG2.envir.language == "ru")
                {
                    NameText.text = wp.Name.ToString();
                }
                else if (YG.YG2.envir.language == "en")
                {
                    NameText.text = wp.Name_en.ToString();
                }
                if (weaponType != Axe && weaponType != TwoAxe && weaponType != Sword && weaponType != TwoSword)
                {
                    FilterButtonSize.gameObject.SetActive(false);
                    SizeText.gameObject.SetActive(false);
                    Short.gameObject.SetActive(false);
                    Long.gameObject.SetActive(false);
                }
                else
                {
                    Short.gameObject.SetActive(true);
                    Long.gameObject.SetActive(true);
                }
                // Добавляем слушатель для кнопки Plavit
                if (GameManager.Instance.MaterialInventory[wp.Material]<wp.Amount || GameManager.Instance.OreInventory[GameManager.Instance.Ores[1]] < 1)
                {
                    Image zamok = gridItem.transform.Find("Plavit/zamok").GetComponent<Image>();
                    Button zamok1 = gridItem.transform.Find("Plavit/zamok").GetComponent<Button>();
                    GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
                    foreach (GameObject j in parts)
                    {
                        Destroy(j);
                    }
                    if (YG.YG2.envir.language == "ru")
                    {
                        zamok1.onClick.AddListener(() => GoConsole("Не хватает ресурсов"));
                    }
                    else if (YG.YG2.envir.language == "en")
                    {
                        zamok1.onClick.AddListener(() => GoConsole("Not enough resources"));
                    }
                    zamok.gameObject.SetActive(true);
                    PlavitOsnova.gameObject.SetActive(false) ;
                    
                }
                else
                {
                    Image zamok = gridItem.transform.Find("Plavit/zamok").GetComponent<Image>();
                    Button zamok1 = gridItem.transform.Find("Plavit/zamok").GetComponent<Button>();
                    GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
                    foreach (GameObject j in parts)
                    {
                        Destroy(j);
                    }
                    if (YG.YG2.envir.language == "ru")
                    {
                        zamok1.onClick.AddListener(() => GoConsole("Не хватает ресурсов"));
                    }
                    else if (YG.YG2.envir.language == "en")
                    {
                        zamok1.onClick.AddListener(() => GoConsole("Not enough resources"));
                    }
                    zamok.gameObject.SetActive(false);
                    PlavitOsnova.gameObject.SetActive(true);
                    PlavitButton.onClick.AddListener(() => StartSmelting(gridItem));
                }
            }
            else if(!wp.Material.isAvaible && wp.Weapon.Type == weaponType)
            {
                GameObject gridItem = Instantiate(Red, GridForOther);
                Image Chern = gridItem.transform.Find("Chern").GetComponent<Image>();
                Image FilterButtonIcoImage = gridItem.transform.Find("Ico/Image").GetComponent<Image>();
                FilterButtonIcoImage.sprite = wp.Icon.GetComponent<Image>().sprite;
                
            }
        }
    }

    void StartSmelting(GameObject gridItem)
    {
        if (currentSmelts < maxConcurrentSmelts)
        {
            ASSound.PlayOneShot(sounds[6]);
            int u = 0;
            Image FilterButtonIcoImage = gridItem.transform.Find("Ico/Image").GetComponent<Image>();
            foreach (MaterialData s in GameManager.Instance.Materials)
            {
                if (s.prefab.transform.GetComponent<Image>().sprite == FilterButtonIcoImage.sprite)
                {
                    u = 1;
                    if (s.ore == null)
                    {
                        if (s == GameManager.Instance.Materials[4] || s == GameManager.Instance.Materials[5])
                        {
                            if (GameManager.Instance.MaterialInventory[s.material1] >= 2 && GameManager.Instance.OreInventory[GameManager.Instance.Ores[0]] >= 1)
                            {
                                GameManager.Instance.OreInventory[GameManager.Instance.Ores[0]] -= 1;
                                GameManager.Instance.MaterialInventory[s.material1] -= 1;
                                GameManager.Instance.MaterialInventory[s.material2] -= 1;
                                SmeltingManager.Instance.nado = 1;
                                currentSmelts++;
                                GameObject smeltingItem = Instantiate(gridItem, GridForSmelting);
                                Image FilterButtonIcoImage4 = gridItem.transform.Find("Ico/Image").GetComponent<Image>();
                                FilterButtonIcoImage4.preserveAspect = true;
                                Image smeltingFillImage = smeltingItem.transform.Find("Plavit/Image1").GetComponent<Image>();
                                Image smeltingBitImage = smeltingItem.transform.Find("Plavit/Image2").GetComponent<Image>();
                                Image smeltingOsnovaImage = smeltingItem.transform.Find("Plavit/Image").GetComponent<Image>();
                                Image smeltingOsnovaImage1 = smeltingItem.transform.Find("Plavit/Image21").GetComponent<Image>();
                                Image smeltingOsnovaImage2 = smeltingItem.transform.Find("Plavit/zamok").GetComponent<Image>();
                                Button zamok1 = gridItem.transform.Find("Plavit/zamok").GetComponent<Button>();
                                GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
                                foreach (GameObject j in parts)
                                {
                                    Destroy(j);
                                }
                                if (YG.YG2.envir.language == "ru")
                                {
                                    zamok1.onClick.AddListener(() => GoConsole("Не хватает ресурсов"));
                                }
                                else if (YG.YG2.envir.language == "en")
                                {
                                    zamok1.onClick.AddListener(() => GoConsole("Not enough resources"));
                                }
                                RemoveElementOnClickUI myScript = smeltingItem.GetComponent<RemoveElementOnClickUI>();
                                DestroyImmediate(myScript);
                                smeltingFillImage.fillAmount = 0;
                                smeltingOsnovaImage.gameObject.SetActive(false);
                                smeltingOsnovaImage2.gameObject.SetActive(false);
                                smeltingBitImage.gameObject.SetActive(false);
                                smeltingOsnovaImage1.gameObject.SetActive(true);
                                smeltingFillImage.gameObject.SetActive(true);
                                RectTransform rectTransform = smeltingItem.GetComponent<RectTransform>();
                                rectTransform.localScale = new UnityEngine.Vector3(1.04f, 1.04f, 1f);
                                StartCoroutine(FillImageOverTime(smeltingFillImage, smeltingBitImage, smeltingOsnovaImage1, smeltingItem));
                                FiltersButton(CurrentFilter);
                            }
                        }
                        else
                        {
                            if (GameManager.Instance.MaterialInventory[s.material1] >= 1 && GameManager.Instance.MaterialInventory[s.material2] >= 1 && GameManager.Instance.OreInventory[GameManager.Instance.Ores[0]] >= 1)
                            {
                                GameManager.Instance.OreInventory[GameManager.Instance.Ores[0]] -= 1;
                                GameManager.Instance.MaterialInventory[s.material1] -= 1;
                                GameManager.Instance.MaterialInventory[s.material2] -= 1;
                                SmeltingManager.Instance.nado = 1;
                                currentSmelts++;
                                GameObject smeltingItem = Instantiate(gridItem, GridForSmelting);
                                Image FilterButtonIcoImage4 = gridItem.transform.Find("Ico/Image").GetComponent<Image>();
                                FilterButtonIcoImage4.preserveAspect = true;
                                Image smeltingFillImage = smeltingItem.transform.Find("Plavit/Image1").GetComponent<Image>();
                                Image smeltingBitImage = smeltingItem.transform.Find("Plavit/Image2").GetComponent<Image>();
                                Image smeltingOsnovaImage = smeltingItem.transform.Find("Plavit/Image").GetComponent<Image>();
                                Image smeltingOsnovaImage1 = smeltingItem.transform.Find("Plavit/Image21").GetComponent<Image>();
                                Image smeltingOsnovaImage2 = smeltingItem.transform.Find("Plavit/zamok").GetComponent<Image>();
                                Button zamok1 = gridItem.transform.Find("Plavit/zamok").GetComponent<Button>();
                                GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
                                foreach (GameObject j in parts)
                                {
                                    Destroy(j);
                                }
                                if (YG.YG2.envir.language == "ru")
                                {
                                    zamok1.onClick.AddListener(() => GoConsole("Не хватает ресурсов"));
                                }
                                else if (YG.YG2.envir.language == "en")
                                {
                                    zamok1.onClick.AddListener(() => GoConsole("Not enough resources"));
                                }
                                RemoveElementOnClickUI myScript = smeltingItem.GetComponent<RemoveElementOnClickUI>();
                                DestroyImmediate(myScript);
                                smeltingFillImage.fillAmount = 0;
                                smeltingOsnovaImage.gameObject.SetActive(false);
                                smeltingOsnovaImage2.gameObject.SetActive(false);
                                smeltingBitImage.gameObject.SetActive(false);
                                smeltingOsnovaImage1.gameObject.SetActive(true);
                                smeltingFillImage.gameObject.SetActive(true);
                                RectTransform rectTransform = smeltingItem.GetComponent<RectTransform>();
                                rectTransform.localScale = new UnityEngine.Vector3(1.04f, 1.04f, 1f);
                                StartCoroutine(FillImageOverTime(smeltingFillImage, smeltingBitImage, smeltingOsnovaImage1, smeltingItem));
                                FiltersButton(CurrentFilter);
                            }
                        }
                    }
                    else
                    {
                        if (GameManager.Instance.OreInventory[s.ore]>=2 && GameManager.Instance.OreInventory[GameManager.Instance.Ores[0]] >= 1)
                        {
                            GameManager.Instance.OreInventory[GameManager.Instance.Ores[0]] -= 1;
                            SmeltingManager.Instance.nado = 1;
                            GameManager.Instance.OreInventory[s.ore] -= 2;
                            SmeltingManager.Instance.nado = 1;
                            currentSmelts++;
                            GameObject smeltingItem = Instantiate(gridItem, GridForSmelting);
                            Image FilterButtonIcoImage4 = gridItem.transform.Find("Ico/Image").GetComponent<Image>();
                            FilterButtonIcoImage4.preserveAspect = true;
                            Image smeltingFillImage = smeltingItem.transform.Find("Plavit/Image1").GetComponent<Image>();
                            Image smeltingBitImage = smeltingItem.transform.Find("Plavit/Image2").GetComponent<Image>();
                            Image smeltingOsnovaImage = smeltingItem.transform.Find("Plavit/Image").GetComponent<Image>();
                            Image smeltingOsnovaImage1 = smeltingItem.transform.Find("Plavit/Image21").GetComponent<Image>();
                            Image smeltingOsnovaImage2 = smeltingItem.transform.Find("Plavit/zamok").GetComponent<Image>();
                            Button zamok1 = gridItem.transform.Find("Plavit/zamok").GetComponent<Button>();
                            GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
                            foreach (GameObject j in parts)
                            {
                                Destroy(j);
                            }
                            if (YG.YG2.envir.language == "ru")
                            {
                                zamok1.onClick.AddListener(() => GoConsole("Не хватает ресурсов"));
                            }
                            else if (YG.YG2.envir.language == "en")
                            {
                                zamok1.onClick.AddListener(() => GoConsole("Not enough resources"));
                            }
                            RemoveElementOnClickUI myScript = smeltingItem.GetComponent<RemoveElementOnClickUI>();
                            DestroyImmediate(myScript);
                            smeltingFillImage.fillAmount = 0;
                            smeltingFillImage.gameObject.SetActive(true);
                            smeltingOsnovaImage.gameObject.SetActive(false);
                            smeltingOsnovaImage2.gameObject.SetActive(false);
                            smeltingBitImage.gameObject.SetActive(false);
                            smeltingOsnovaImage1.gameObject.SetActive(true);
                            RectTransform rectTransform = smeltingItem.GetComponent<RectTransform>();
                            rectTransform.localScale = new UnityEngine.Vector3(1.04f, 1.04f, 1f);
                            StartCoroutine(FillImageOverTime(smeltingFillImage, smeltingBitImage, smeltingOsnovaImage1, smeltingItem));
                            FiltersButton(CurrentFilter);
                        }
                    }
                }
            }
            if (u == 0)
            {
                foreach (Blade s in GameManager.Instance.Blades)
                {
                    if (s.Icon.transform.GetComponent<Image>().sprite == FilterButtonIcoImage.sprite)
                    {
                        if(GameManager.Instance.MaterialInventory[s.Material]>= s.Amount && GameManager.Instance.OreInventory[GameManager.Instance.Ores[1]] >= 1)
                        {
                            GameManager.Instance.OreInventory[GameManager.Instance.Ores[1]] -= 1;
                            GameManager.Instance.MaterialInventory[s.Material] -= s.Amount;
                            SmeltingManager.Instance.nado = 1;
                            currentSmelts++;
                            GameObject smeltingItem = Instantiate(gridItem, GridForSmelting);
                            Image FilterButtonIcoImage4 = gridItem.transform.Find("Ico/Image").GetComponent<Image>();
                            FilterButtonIcoImage4.preserveAspect = true;
                            Image smeltingFillImage = smeltingItem.transform.Find("Plavit/Image1").GetComponent<Image>();
                            Image smeltingBitImage = smeltingItem.transform.Find("Plavit/Image2").GetComponent<Image>();
                            Image smeltingOsnovaImage = smeltingItem.transform.Find("Plavit/Image").GetComponent<Image>();
                            Image smeltingOsnovaImage1 = smeltingItem.transform.Find("Plavit/Image21").GetComponent<Image>();
                            Image smeltingOsnovaImage2 = smeltingItem.transform.Find("Plavit/zamok").GetComponent<Image>();
                            Button zamok1 = smeltingItem.transform.Find("Plavit/zamok").GetComponent<Button>();
                            GameObject[] parts = GameObject.FindGameObjectsWithTag("Anim");
                            foreach (GameObject j in parts)
                            {
                                Destroy(j);
                            }
                            if (YG.YG2.envir.language == "ru")
                            {
                                zamok1.onClick.AddListener(() => GoConsole("Не хватает ресурсов"));
                            }
                            else if (YG.YG2.envir.language == "en")
                            {
                                zamok1.onClick.AddListener(() => GoConsole("Not enough resources"));
                            }
                            RemoveElementOnClickUI myScript = smeltingItem.GetComponent<RemoveElementOnClickUI>();
                            DestroyImmediate(myScript);
                            smeltingFillImage.fillAmount = 0;
                            smeltingFillImage.gameObject.SetActive(true);
                            smeltingOsnovaImage.gameObject.SetActive(false);
                            smeltingOsnovaImage2.gameObject.SetActive(false);
                            smeltingBitImage.gameObject.SetActive(false);
                            smeltingOsnovaImage1.gameObject.SetActive(true);
                            RectTransform rectTransform = smeltingItem.GetComponent<RectTransform>();
                            rectTransform.localScale = new UnityEngine.Vector3(1.04f, 1.04f, 1f);
                            StartCoroutine(FillImageOverTime(smeltingFillImage, smeltingBitImage, smeltingOsnovaImage1, smeltingItem));
                            FiltersButton(CurrentFilter);
                        }
                    }
                }
            }
           
        }
    }

    IEnumerator FillImageOverTime(Image fillImage, Image bitImage, Image osnovaImage, GameObject gridItem)
    {
        float fillAmount = 0;
        while (fillAmount < 1)
        {
            fillAmount += Time.deltaTime * (CurrentTemperature / (MaxTemp+2500f));
            fillImage.fillAmount = fillAmount;
            yield return null;
        }

        bitImage.gameObject.SetActive(true);
        osnovaImage.gameObject.SetActive(false);
        fillImage.gameObject.SetActive(false);

        // Вызываем метод завершения плавки
        OnSmeltingComplete(gridItem);
    }
    void OnSmeltingComplete(GameObject gridItem)
    {
        // Находим кнопку в gridItem и переназначаем ее событие
        Button plavitButton = gridItem.transform.Find("Plavit/Button").GetComponent<Button>();
        plavitButton.onClick.RemoveAllListeners();
        plavitButton.onClick.AddListener(() => ActivateNewElement(gridItem));
    }
    void ActivateNewElement(GameObject gridItem)
    {
        
        CurrentUdar = udar;
        if (YG.YG2.envir.language == "ru")
        {
            Udarte.text = "Ударьте " + udar + " раз";
        }
        else if (YG.YG2.envir.language == "en")
        {
            Udarte.text = "Hit it " + udar + " times";
        }
        Gotovo.gameObject.SetActive(false);
        Canvas.sortingOrder = 2;
        CurrentBlade = null;
        CurrentMaterial = null;
        // Активируем новый элемент
        newElement.SetActive(true);
        chain.SetInteger("dima", 1);
        kovka322.SetActive(true);

        // Находим элемент Kovka внутри нового элемента
        Transform kovka = newElement.transform.Find("Kovka");
        // Спавним префаб внутри Kovka
        GameObject spawnedPrefab = Instantiate(prefabToSpawn, kovka);

        Image barImage = spawnedPrefab.transform.Find("BAR").GetComponent<Image>();
        Image barFullImage = spawnedPrefab.transform.Find("BAR_FULL").GetComponent<Image>();
        Image BLADE = spawnedPrefab.transform.Find("Image").GetComponent<Image>();
        Image FilterButtonIcoImage = gridItem.transform.Find("Ico/Image").GetComponent<Image>();
        BLADE.gameObject.SetActive(false );
        int u = 0;
        foreach (MaterialData s in GameManager.Instance.Materials)
        {
            if (s.prefab.transform.GetComponent<Image>().sprite == FilterButtonIcoImage.sprite)
            {
                progressText.gameObject.SetActive(true);
                u = 1;
                CurrentMaterial = s;
                count = GameManager.Instance.MaterialInventory[CurrentMaterial];
            }
        }
        if (u == 0)
        {
            foreach (Blade s in GameManager.Instance.Blades)
            {
                if (s.Icon.transform.GetComponent<Image>().sprite == FilterButtonIcoImage.sprite)
                {
                    progressText.gameObject.SetActive(true);
                    barImage.sprite = s.Lava;
                    barFullImage.sprite = s.Lava;
                    CurrentBlade = s;
                    if(s.Weapon.Type==Knife)
                    {
                        BLADE.gameObject.transform.rotation= Quaternion.Euler(0, 0, 180);
                    }
                }
            }
        }
        // Устанавливаем начальное значение слайдера и текстового элемента
        slider.value = 0;
        progressText.text = "0%";

        // Добавляем обработчик изменения значения слайдера
        slider.onValueChanged.AddListener((value) => OnSliderValueChanged(value, barFullImage, progressText, gridItem, BLADE, spawnedPrefab));
    }

    private void OnSliderValueChanged(float value, Image barFullImage, Text progressText, GameObject gridItem, Image blade, GameObject spawnedPrefab)
    {
        // Проверяем, чтобы значение слайдера могло только увеличиваться
        if (value > barFullImage.fillAmount)
        {
            StartCoroutine(FillProgress(value, barFullImage, progressText, gridItem, blade, spawnedPrefab));
        }
        else
        {
            slider.value = barFullImage.fillAmount;
        }
    }
    private bool hasPlayedSoundForA1 = false;
    private bool hasPlayedSoundForA0 = false;
    private IEnumerator FillProgress(float value, Image barFullImage, Text progressText,GameObject grid, Image blade, GameObject spawnedPrefab)
    {
        float fillAmount = barFullImage.fillAmount;

        while (Mathf.Abs(fillAmount - value) > 0.01f)
        {
            fillAmount = Mathf.MoveTowards(fillAmount, value, 0.75f * Time.deltaTime);
            barFullImage.fillAmount = fillAmount;
            progressText.text = Mathf.RoundToInt(fillAmount * 100) + "%";
            yield return null;
        }

        // Убедимся, что значение точное
        barFullImage.fillAmount = value;
        progressText.text = Mathf.RoundToInt(value * 100) + "%";
        if(barFullImage.fillAmount ==1)
        {
            if(CurrentMaterial!=null)
            {
                chain.SetInteger("dima",2);
                StartCoroutine(Nikita(spawnedPrefab));
            }
            else
            {
                Udarte.gameObject.SetActive(true);
                progressText.gameObject.SetActive(false);
                blade.gameObject.SetActive(true);
                blade.sprite = CurrentBlade.prefab.GetComponent<SpriteRenderer>().sprite;
                blade.type = Image.Type.Filled;
                blade.fillMethod = Image.FillMethod.Radial360;
                blade.fillAmount = 1f;
                blade.preserveAspect = true;
                Color col = blade.color;
                col.a = 0f;
                blade.color = col;
                Button button = blade.gameObject.GetComponent<Button>();
                if (button == null)
                {
                    button = blade.gameObject.AddComponent<Button>();
                }
                button.onClick.AddListener(() => ReduceBladeTransparency(blade, barFullImage, spawnedPrefab, button));
            }
            Destroy(grid.gameObject);
            
        }
    }
    public Transform u1;
    public Transform u2;
    public TypeWeapon Knife;
    System.Random random = new System.Random();
    public void ReduceBladeTransparency(Image bladeImage, Image barFullImage, GameObject spawnedPrefab, Button button)
    {
        int Y = random.Next(1,3);
        ASSound.PlayOneShot(sounds[Y]);
        Instantiate(u1, u2);
        if (Time.time - lastClickTime < clickCooldown)
        {
            // Cooldown period has not passed, exit the function
            return;
        }

        // Update the last click time
        lastClickTime = Time.time;

        Color color = bladeImage.color;
        color.a += 0.9f / udar;
        bladeImage.color = color;
        CurrentUdar -= 1;
        if (CurrentUdar > 1)
        {
            if (YG.YG2.envir.language == "ru")
            {
                Udarte.text = "Ударьте " + CurrentUdar + " раз";
            }
            else if (YG.YG2.envir.language == "en")
            {
                Udarte.text = "Hit it " + CurrentUdar + " times";
            }
        }
        else
        {
            if (YG.YG2.envir.language == "ru")
            {
                Udarte.text = "Последний удар!";
            }
            else if (YG.YG2.envir.language == "en")
            {
                Udarte.text = "The last time!";
            }
        }
        //if (color.a >= 0.9f)
        if(CurrentUdar==0)
        {
            button.interactable = false;
            GameObject[] parts = GameObject.FindGameObjectsWithTag("particle");
            foreach (GameObject j in parts)
            {
                Destroy(j);
            }
            chain.SetInteger("dima", 2);
            StartCoroutine(dima(spawnedPrefab, barFullImage));
            
        }
    }
    public bool GoToSborkaBull = false;
    public GameObject Panelka;
    public void GoSborka()
    {
        Panelka.SetActive(false);
        GoToSborkaBull = true;
        ASSound.PlayOneShot(sounds[5]);
        Canvas.sortingOrder = 2;
        newElement.SetActive(true); sborka322.SetActive(true);
        AssemblingManager.Instance.Ramka.SetActive(true);
        chain.SetInteger("dima", 3);
        AssemblingManager.Instance.i = 1;
    }
    public IEnumerator dima(GameObject spawnedPrefab, Image full) 
    {
        Gotovo.gameObject.SetActive(true);
        Udarte.gameObject.SetActive(false);
        full.gameObject.SetActive(false);
        currentSmelts--;
        yield return new WaitForSeconds(1.15f);
        Destroy(spawnedPrefab);
        chain.SetInteger("dima", 0);
        kovka322.SetActive(false);
        slider.onValueChanged.RemoveAllListeners();
        GameManager.Instance.BladeInventory[CurrentBlade] += 1;
        GameObject op = Instantiate(uved, smelting.transform);
        //op.tag = "Anim";
        ASSound.PlayOneShot(sounds[7]);
        Image jk = op.transform.Find("Image").GetComponent<Image>();
        Text jk1 = op.transform.Find("Name_txt").GetComponent<Text>();
        Image jk2 = op.transform.Find("Size").GetComponent<Image>();
        Text jk3 = op.transform.Find("Size/Text").GetComponent<Text>();
        if(CurrentBlade.Weapon.Type==Sword ||  CurrentBlade.Weapon.Type == Axe)
        {
            jk2.gameObject.SetActive(true);
            if (YG.YG2.envir.language == "ru")
            {
                jk3.text = "Короткое";
            }
            else if (YG.YG2.envir.language == "en")
            {
                jk3.text = "Short";
            }
        }
        else if(CurrentBlade.Weapon.Type == TwoSword || CurrentBlade.Weapon.Type == TwoAxe)
        {
            jk2.gameObject.SetActive(true);
            if (YG.YG2.envir.language == "ru")
            {
                jk3.text = "Длинное";
            }
            else if (YG.YG2.envir.language == "en")
            {
                jk3.text = "Long";
            }
        }
        else
        {
            jk2.gameObject.SetActive(false);
        }
        jk.sprite = CurrentBlade.Icon.GetComponent<Image>().sprite;
        
        if (YG.YG2.envir.language == "ru")
        {
            jk1.text = CurrentBlade.Name;
        }
        else if (YG.YG2.envir.language == "en")
        {
            jk1.text = CurrentBlade.Name_en;
        }
        Canvas.sortingOrder = 1;
        FiltersButton(CurrentFilter);
        newElement.transform.localPosition = new UnityEngine.Vector3(0, 0, 1080);
        newElement.SetActive(false);
        YG.YG2.saves.energy -= 1;
    }
    public IEnumerator Nikita(GameObject spawndePrefab)
    {
        progressText.gameObject.SetActive(false);
        Gotovo.gameObject.SetActive(true);
        currentSmelts--;
        yield return new WaitForSeconds(1.15f);
        Destroy(spawndePrefab);
        slider.value = 0;
        GameManager.Instance.MaterialInventory[CurrentMaterial] = count + 1;
        SmeltingManager.Instance.nado = 1;
        YG.YG2.saves.ForAchivesMaterial[GameManager.Instance.Materials.IndexOf(CurrentMaterial)] += 1;
        GameObject op= Instantiate(uved, smelting.transform);
        //op.tag = "Anim";
        ASSound.PlayOneShot(sounds[7]);
        Image jk = op.transform.Find("Image").GetComponent<Image>();
        Text jk1 = op.transform.Find("Name_txt").GetComponent<Text>();
        Image jk2 = op.transform.Find("Size").GetComponent<Image>();
        Text jk3 = op.transform.Find("Size/Text").GetComponent<Text>();
        jk2.gameObject.SetActive(false);
        jk.sprite=CurrentMaterial.prefab.GetComponent<Image>().sprite;
        if (YG.YG2.envir.language == "ru")
        {
            jk1.text = CurrentMaterial.Name;
        }
        else if (YG.YG2.envir.language == "en")
        {
            jk1.text = CurrentMaterial.Name_en;
        }
        slider.onValueChanged.RemoveAllListeners();
        FiltersButton(CurrentFilter);
        Canvas.sortingOrder = 1;
        newElement.transform.localPosition = new UnityEngine.Vector3(0, 0, 1080);
        Image im = blackblock.GetComponent<Image>();
        Color cl = im.color;
        cl.a = 0.58f;
        newElement.SetActive(false);
        kovka322.SetActive(false);
        YG.YG2.saves.energy -= 1;
    }
}
