using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using YG;

public class ClientManager : MonoBehaviour
{
    public AudioClip[] sounds;
    public AudioSource ASSound;
    public static ClientManager Instance;
    public float spawnInterval = 5.0f; // Интервал появления клиентов
    private bool isClientActive = false;
    public GameObject dialogPanel;

    public Text NameClient;
    public Button acceptButton;
    public Button rejectButton;
    public GameObject uiObject;
    public GameObject currentClient;
    public ClientData currentClientData;
    public GameObject Prodat;
    
    public List<WeaponData> CurrentListWeaponsDragged=new List<WeaponData>();
    public Text phraseText;
    Vector3 start = new Vector3(-1134, -430, 0);
    public Vector3 mid = new Vector3(-718, -430, 0);
    public Vector3 end = new Vector3(823, -430, 0);
    public Transform counterTransform;
    public bool isOrderAccepted = false;
    public bool isOrderCompleted = false;
    public bool bafmoney = false;
    public bool bafrep = false;
    public Transform ClientTransform;

    //Клиенты
    public ClientData[] clientPrefabsAvan;
    public ClientData[] clientPrefabsBand;
    public ClientData[] clientPrefabsVoin;
    public ClientData[] clientPrefabsKommand;
    public ClientData[] clientPrefabsKrest;
    //public int avan = 0;
    //public int band = 0;
    //public int krest = 0;
    //public int voin = 0;
    //public int kommand = 0;
    public Canvas canvas;
    public int InventoryPage = 0;
    public Text Inventory;

    public Transform coun;
    public int CurrentPage = 0;
    public GameObject Poskazka;
    public GameObject NameWeapon;
    public Text NameWeapon1;
    public GameObject Money;
    public Text Money1;
    public Button Right;
    public Button Left;
    public Text number;
    public Button ResetButton;

    public Button Right1; //инвентарь
    public Button Left1; //инвентарь
    public Text numberpage;
    public int o=1;

    public Image strelkaimagelevo;
    public Image strelkaimagevpravo;

    public Image strelKadialoglevo;
    public Image strelkadialogpravo;

    public Text cifri;

    

    
    public ClientData KOROL;
    public void Update()
    {
        if (currentClientData != null)
        {
            if (currentClientData.weapons[currentClientData.i].Count == 1)
            {
                cifri.gameObject.SetActive(false);
            }
            else
            { 
                int z = 0;
                foreach (WeaponData e in CurrentListWeaponsDragged)
                {
                    if(e!=null)
                    {
                        z++;
                    }
                }
                cifri.gameObject.SetActive(true);
                cifri.text = z.ToString() + "/" + currentClientData.weapons[currentClientData.i].Count;
            }
        }
        else
        {
            cifri.gameObject.SetActive(false);
        }
        if(o==1)
        {
            if (CurrentPage == 0)
            {
                Poskazka.SetActive(false);
                NameWeapon.SetActive(false);
                NameWeapon1.text = "";
                Money.SetActive(false);
                Money1.text = "";
                Right.gameObject.SetActive(false);
                Left.gameObject.SetActive(false);
                number.text = "";
                ResetButton.gameObject.SetActive(false);
            }
            else
            {
                number.text = CurrentPage.ToString() + ".";
                Poskazka.SetActive(true);
                NameWeapon.SetActive(true);
                Right.gameObject.SetActive(true);
                Left.gameObject.SetActive(true);
                if (CurrentListWeaponsDragged[CurrentPage - 1] != null)
                {
                    ResetButton.gameObject.SetActive(true);
                    if(YG2.envir.language=="ru")
                    {
                        NameWeapon1.text = CurrentListWeaponsDragged[CurrentPage - 1].Name;
                    }
                    else if (YG2.envir.language=="en")
                    {
                        NameWeapon1.text = CurrentListWeaponsDragged[CurrentPage - 1].Name_en;
                    }
                    GameObject[] details = GameObject.FindGameObjectsWithTag("blade");
                    foreach (GameObject detailsObj in details)
                    {
                        Destroy(detailsObj);
                    }
                    Poskazka.SetActive(false) ;
                    GameObject weaponPrefabInstance = Instantiate(CurrentListWeaponsDragged[CurrentPage - 1].prefab, coun);
                    weaponPrefabInstance.transform.localPosition = new Vector3(-85, -308, 1);
                    if (GameManager.Instance.BigDetails.Contains(CurrentListWeaponsDragged[CurrentPage - 1].Type))
                    {
                        if (CurrentListWeaponsDragged[CurrentPage - 1].Type == GameManager.Instance.BigDetails[0])
                        {
                            weaponPrefabInstance.transform.localScale = new Vector3(40, 40, 40);
                        }
                        else if (CurrentListWeaponsDragged[CurrentPage - 1].Type == GameManager.Instance.BigDetails[1])
                        {
                            weaponPrefabInstance.transform.localScale = new Vector3(35, 35, 35);
                        }
                        else if (CurrentListWeaponsDragged[CurrentPage - 1].Type == GameManager.Instance.BigDetails[4])
                        {
                            weaponPrefabInstance.transform.localScale = new Vector3(55, 55, 45);
                        }
                        else if (CurrentListWeaponsDragged[CurrentPage - 1].Type == GameManager.Instance.BigDetails[3])
                        {
                            weaponPrefabInstance.transform.localScale = new Vector3(45, 45, 45);
                        }
                        else if (CurrentListWeaponsDragged[CurrentPage - 1].Type == GameManager.Instance.BigDetails[5])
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
                        weaponPrefabInstance.transform.localScale = new Vector3(70, 70, 80);
                    }
                    weaponPrefabInstance.transform.rotation = Quaternion.Euler(0, 0, 270f);
                    weaponPrefabInstance.tag = "blade";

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
                    
                    Money.SetActive(true);
                    if (CurrentListWeaponsDragged[CurrentPage - 1] == currentClientData.weapons[currentClientData.i][CurrentPage - 1])
                    {
                        if(currentClientData.isBandit)
                        {
                            Money1.text = Convert.ToInt32(currentClientData.weapons[currentClientData.i][CurrentPage - 1].cost * YG2.saves.multiplier * 2).ToString();
                            Money1.color = Color.green;
                        }
                        else if(bafmoney)
                        {
                            Money1.text = Convert.ToInt32(currentClientData.weapons[currentClientData.i][CurrentPage - 1].cost * YG2.saves.multiplier * 2).ToString();
                            Money1.color = Color.green;
                        }
                        else if(bafmoney && currentClientData.isBandit)
                        {
                            Money1.text = Convert.ToInt32(currentClientData.weapons[currentClientData.i][CurrentPage - 1].cost * YG2.saves.multiplier * 4).ToString();
                            Money1.color = Color.green;
                        }
                        else
                        {
                            Money1.text = Convert.ToInt32(currentClientData.weapons[currentClientData.i][CurrentPage - 1].cost * YG2.saves.multiplier).ToString();
                            Money1.color = Color.green;
                        }
                    }
                    else
                    {
                        Money1.text = Convert.ToInt32(CurrentListWeaponsDragged[CurrentPage - 1].cost * YG2.saves.multiplier * 0.5).ToString();
                        Money1.color = Color.red;
                    }
                }
                else
                {
                    ResetButton.gameObject.SetActive(false);
                    Money.SetActive(false);
                    Money1.text = "";
                    GameObject[] details = GameObject.FindGameObjectsWithTag("blade");
                    foreach(GameObject detailsObj in details)
                    {
                        Destroy(detailsObj);
                    }
                    Poskazka.SetActive(true);
                    if (YG2.envir.language == "ru")
                    {
                        NameWeapon1.text = currentClientData.weapons[currentClientData.i][CurrentPage - 1].Name;
                    }
                    else if (YG2.envir.language == "en")
                    {
                        NameWeapon1.text = currentClientData.weapons[currentClientData.i][CurrentPage - 1].Name_en;
                    }
                    
                }
            }
            o = 0;
        }
        if (YG2.envir.language == "ru")
        {
            Inventory.text = (InventoryPage + 1).ToString() + " | Страница";
        }
        else if (YG2.envir.language == "en")
        {
            Inventory.text = (InventoryPage + 1).ToString() + " | Page";
        }
        if (InventoryPage == 0)
        {
            Left1.interactable = false;
            strelkaimagelevo.color = new Color(36f / 255f, 19f / 255f, 3f / 255f, 1f);
        }
        else
        {
            strelkaimagelevo.color = new Color(123f / 255f, 77f / 255f, 41f / 255f, 1f);
            Left1.interactable = true;
        }
        int d = 0;
        foreach (int t in GameManager.Instance.WeaponInventory.Values)
        {
            d += t;
        }
        if(d==InventoryPage*16 && d!=0)
        {
            InventoryPage--;
            InventoryManager.Instance.i = 1;
        }
        if (InventoryPage == (d-1)/16)
        {
            strelkaimagevpravo.color = new Color(36f / 255f, 19f / 255f, 3f / 255f, 1f);
            Right1.interactable=false;
        }
        else
        {
            strelkaimagevpravo.color = new Color(123f / 255f, 77f / 255f, 41f / 255f, 1f);
            Right1.interactable = true;
        }
        if(CurrentPage>0)
        {
            if(CurrentPage==1)
            {
                strelKadialoglevo.color = new Color(128f / 255f, 128f / 255f, 128f / 255f, 1f);
                Left.interactable = false;
            }
            else 
            {
                strelKadialoglevo.color = new Color(255f / 255f, 255f / 255f, 255f / 255f, 1f);
                Left.interactable = true; 
            }
            if(CurrentPage==currentClientData.weapons[currentClientData.i].Count)
            {
                strelkadialogpravo.color = new Color(128f / 255f, 128f / 255f, 128f / 255f, 1f);
                Right.interactable = false;
            }
            else 
            {
                strelkadialogpravo.color = new Color(255f / 255f, 255f / 255f, 255f / 255f, 1f);
                Right.interactable = true; 
            }
            if(1 == currentClientData.weapons[currentClientData.i].Count)
            {
                RectTransform gg = NameWeapon.GetComponent<RectTransform>();
                gg.sizeDelta = new Vector3(560, gg.sizeDelta.y,1);
                Right.gameObject.SetActive(false);
                Left.gameObject.SetActive(false);
                number.gameObject.SetActive(false);
            }
            else
            {
                RectTransform gg = NameWeapon.GetComponent<RectTransform>();
                gg.sizeDelta = new Vector3(472, gg.sizeDelta.y,1);
                Right.gameObject.SetActive(true);
                Left.gameObject.SetActive(true);
                number.gameObject.SetActive(true);
            }
        }

        foreach (ClientData w in clientPrefabsBand)
        {
            if(w.i==3)
            {
                w.i = 0;
            }
        }
        foreach (ClientData w in clientPrefabsVoin)
        {
            if (w.i == 3)
            {
                w.i = 0;
            }
        }
        foreach (ClientData w in clientPrefabsAvan)
        {
            if (w.i == 3)
            {
                w.i = 0;
            }
        }
        foreach (ClientData w in clientPrefabsKommand)
        {
            if (w.i == 4)
            {
                w.i = 0;
            }
        }
        foreach (ClientData w in clientPrefabsKrest)
        {
            if (w.i == 3)
            {
                w.i = 0;
            }
        }
    }
    private void Start()
    {
        if(YG2.saves.IFinishEducation)
        {
            StartCoroutine(SpawnClients());
        }
        acceptButton.onClick.AddListener(OnAccept);
        rejectButton.onClick.AddListener(OnReject);
        dialogPanel.SetActive(false);
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        int s1 = 0;
        foreach(ClientData w in clientPrefabsBand)
        {
            w.Initialize();
            w.i = YG2.saves.band1[s1];
            s1++;
        }
        int s2 = 0;
        foreach (ClientData w in clientPrefabsVoin)
        {
            w.Initialize();
            w.i = YG2.saves.voi1[s2];
            s2++;
        }
        int s3 = 0;
        foreach (ClientData w in clientPrefabsAvan)
        {
            w.Initialize();
            w.i = YG2.saves.avan1[s3];
            s3++;
        }
        int s4 = 0;
        foreach (ClientData w in clientPrefabsKommand)
        {
            w.Initialize();
            w.i = YG2.saves.komand1[s4];
            s4++;
        }
        int s5 = 0;
        foreach (ClientData w in clientPrefabsKrest)
        {
            w.Initialize();
            w.i = YG2.saves.krest1[s5];
            s5++;
        }
        KOROL.Initialize();
        KOROL.i = 0;
    }
    public void Reset()
    {
        ASSound.PlayOneShot(sounds[12]);
        GameManager.Instance.WeaponInventory[CurrentListWeaponsDragged[CurrentPage - 1]] += 1;
        CurrentListWeaponsDragged[CurrentPage - 1] = null;
        GameObject[] details = GameObject.FindGameObjectsWithTag("blade");
        foreach (GameObject detailsObj in details)
        {
            Destroy(detailsObj);
        }
        Money.SetActive(false);
        Money1.text = "";
        Poskazka.SetActive(true);
        NameWeapon1.text = currentClientData.weapons[currentClientData.i][CurrentPage - 1].Name;
        if (YG2.envir.language == "ru")
        {
            NameWeapon1.text = currentClientData.weapons[currentClientData.i][CurrentPage - 1].Name;
        }
        else if (YG2.envir.language == "en")
        {
            NameWeapon1.text = currentClientData.weapons[currentClientData.i][CurrentPage - 1].Name_en;
        }
        InventoryManager.Instance.i = 1;
        ResetButton.gameObject.SetActive(false);
        foreach (Transform child in InventoryManager.Instance.gridLayoutGroup)
        {
            Image canvasGroup2 = child.GetComponent<Image>();
            canvasGroup2.raycastTarget = true;
        }
    }
    public GameObject plus;
    public void Prodatfunc()
    {
        if(currentClientData.weapons[currentClientData.i].Count>1)
        {
            YG2.saves.multik += 1;
        }
        if(clientPrefabsBand.Contains(currentClientData))
        {
            YG2.saves.ba += 1;
        }
        if (clientPrefabsKrest.Contains(currentClientData))
        {
            YG2.saves.kr += 1;
        }
        if (clientPrefabsAvan.Contains(currentClientData))
        {
            YG2.saves.ava += 1;
        }
        if (clientPrefabsVoin.Contains(currentClientData))
        {
            YG2.saves.voi += 1;
        }
        if (clientPrefabsKommand.Contains(currentClientData))
        {
            YG2.saves.lor += 1;
        }
        foreach (Transform child in InventoryManager.Instance.gridLayoutGroup)
        {
            Image canvasGroup2 = child.GetComponent<Image>();
            canvasGroup2.raycastTarget = false;
        }
        int kolvooruj = currentClientData.weapons[currentClientData.i].Count;
        int pravoruj = 0;
        int itogmoney = 0;
        int itogrep = 0;
        for (int t = 0; t < currentClientData.weapons[currentClientData.i].Count; t++)
        {
            if (currentClientData.weapons[currentClientData.i][t] == CurrentListWeaponsDragged[t])
            {
                if (bafmoney)
                {
                    itogmoney += Convert.ToInt32(currentClientData.weapons[currentClientData.i][t].cost * YG2.saves.multiplier * 2);
                }
                else
                {
                    itogmoney += Convert.ToInt32(currentClientData.weapons[currentClientData.i][t].cost * YG2.saves.multiplier);
                }
                if(bafrep)
                {
                    itogrep += 4;
                }
                else
                {
                    itogrep += 2;
                }
                pravoruj++;
            }
            else
            {
                if (CurrentListWeaponsDragged[t] == null)
                {
                    itogmoney += Convert.ToInt32(currentClientData.weapons[currentClientData.i][t].cost * 0);
                    itogrep -= 2;
                }
                else
                {
                    if (bafmoney)
                    {
                        itogmoney += Convert.ToInt32(CurrentListWeaponsDragged[t].cost * YG2.saves.multiplier * 0.5*2);
                    }
                    else
                    {
                        itogmoney += Convert.ToInt32(CurrentListWeaponsDragged[t].cost * YG2.saves.multiplier *0.5);
                    }
                    itogrep -= 1;
                }
            }
            CurrentPage = 0;
            o = 1;
        }
        if (pravoruj == kolvooruj)
        {
            if (kolvooruj == 1)
            {
                ASSound.PlayOneShot(sounds[6]);
            }
            else if (kolvooruj == 2)
            {
                ASSound.PlayOneShot(sounds[4]);
            }
            else if (kolvooruj > 2)
            {
                ASSound.PlayOneShot(sounds[5]);
            }
        }
        else
        {
            ASSound.PlayOneShot(sounds[3]);
        }
        if(currentClientData.isBandit)
        {
            itogmoney = itogmoney * 2;
            YG2.saves.money += itogmoney;
            itogrep = -5;
            YG.YG2.saves.Reputation +=itogrep;
        }
        else
        {
            YG2.saves.money += itogmoney;
            YG.YG2.saves.Reputation += itogrep;
        }
        currentClientData.i += 1;
        dialogPanel.SetActive(false);
        GameObject neww = Instantiate(plus, dima.transform);
        neww.tag = "Anim";
        Transform gg= neww.transform.Find("Money").GetComponent<Transform>();
        gg.gameObject.SetActive(true);
        Text moneys = neww.transform.Find("Money/Text").GetComponent<Text>();
        Text reputations = neww.transform.Find("Reputation/Text").GetComponent<Text>();
        moneys.text = "+" + itogmoney.ToString();
        if (itogrep >= 0)
        {
            reputations.text = "+" + itogrep.ToString();
        }
        else
        {
            reputations.text = itogrep.ToString();
        }
        isOrderAccepted = false;
        isOrderCompleted = true;
        GameObject[] details = GameObject.FindGameObjectsWithTag("blade");
        foreach (GameObject detailsObj in details)
        {
            Destroy(detailsObj);
        }
        Prodat.SetActive(false);
        YG2.saves.forreview += 1;
    }
    public void Right12()
    {
        ASSound.PlayOneShot(sounds[0]);
        CurrentPage += 1;
        o = 1;
        InventoryManager.Instance.i = 1;
    }
    public void Left12()
    {
        ASSound.PlayOneShot(sounds[0]);
        CurrentPage -= 1;
        o = 1;
        InventoryManager.Instance.i = 1;
    }
    public void RightInv()
    {
        ASSound.PlayOneShot(sounds[0]);
        InventoryPage += 1;
        InventoryManager.Instance.i = 1;
    }
    public void LeftInv()
    {
        ASSound.PlayOneShot(sounds[0]);
        InventoryPage -= 1;
        InventoryManager.Instance.i = 1;
    }
    public IEnumerator SpawnClients()
    {
        while (true)
        {
            yield return new WaitUntil(() => !isClientActive);
            SpawnClient();
            yield return new WaitForSeconds(spawnInterval);
        }

    }
    public Animator ClientAnimator;

    private void SpawnClient()
    {
        int m = UnityEngine.Random.Range(0, 101);
        if(!YG2.saves.IFinishGame && YG2.saves.lor >=16)
        {
            currentClientData = KOROL;
        }
        else if (!YG2.saves.IFinishEducation)
        {
            clientPrefabsKrest[0].i = 0;
            YG2.saves.krest1[0] = 0;
            currentClientData = clientPrefabsKrest[0];
        }
        else
        {
            if (YG2.saves.lvlgorn == 0)
            {
                if (m <= 80)
                {
                    currentClientData = clientPrefabsKrest[YG2.saves.krest];
                    YG2.saves.krest++;
                    if (YG2.saves.krest == clientPrefabsKrest.Length)
                    {
                        YG2.saves.krest = 0;
                    }
                }
                else
                {
                    currentClientData = clientPrefabsBand[YG2.saves.band];
                    YG2.saves.band++;
                    if (YG2.saves.band == clientPrefabsBand.Length)
                    {
                        YG2.saves.band = 0;
                    }
                }
            }
            else if (YG2.saves.lvlgorn == 1)
            {
                if (m <= 40)
                {
                    currentClientData = clientPrefabsKrest[YG2.saves.krest];
                    YG2.saves.krest++;
                    if (YG2.saves.krest == clientPrefabsKrest.Length)
                    {
                        YG2.saves.krest = 0;
                    }
                }
                else if (m <= 55)
                {
                    currentClientData = clientPrefabsBand[YG2.saves.band];
                    YG2.saves.band++;
                    if (YG2.saves.band == clientPrefabsBand.Length)
                    {
                        YG2.saves.band = 0;
                    }
                }
                else
                {
                    currentClientData = clientPrefabsAvan[YG2.saves.avan];
                    YG2.saves.avan++;
                    if (YG2.saves.avan == clientPrefabsAvan.Length)
                    {
                        YG2.saves.avan = 0;
                    }
                }
            }
            else if (YG2.saves.lvlgorn == 2)
            {
                if (m <= 10)
                {
                    currentClientData = clientPrefabsKrest[YG2.saves.krest];
                    YG2.saves.krest++;
                    if (YG2.saves.krest == clientPrefabsKrest.Length)
                    {
                        YG2.saves.krest = 0;
                    }
                }
                else if (m <= 20)
                {
                    currentClientData = clientPrefabsAvan[YG2.saves.avan];
                    YG2.saves.avan++;
                    if (YG2.saves.avan == clientPrefabsAvan.Length)
                    {
                        YG2.saves.avan = 0;
                    }
                }
                else if (m <= 40)
                {
                    currentClientData = clientPrefabsBand[YG2.saves.band];
                    YG2.saves.band++;
                    if (YG2.saves.band == clientPrefabsBand.Length)
                    {
                        YG2.saves.band = 0;
                    }
                }
                else
                {
                    currentClientData = clientPrefabsVoin[YG2.saves.voin];
                    YG2.saves.voin++;
                    if (YG2.saves.voin == clientPrefabsVoin.Length)
                    {
                        YG2.saves.voin = 0;
                    }
                }
            }
            else
            {
                if (m <= 5)
                {
                    currentClientData = clientPrefabsKrest[YG2.saves.krest];
                    YG2.saves.krest++;
                    if (YG2.saves.krest == clientPrefabsKrest.Length)
                    {
                        YG2.saves.krest = 0;
                    }
                }
                else if (m <= 30)
                {
                    currentClientData = clientPrefabsKommand[YG2.saves.kommand];
                    YG2.saves.kommand++;
                    if (YG2.saves.kommand == clientPrefabsKommand.Length)
                    {
                        YG2.saves.kommand = 0;
                    }
                }
                else if (m <= 55)
                {
                    currentClientData = clientPrefabsVoin[YG2.saves.voin];
                    YG2.saves.voin++;
                    if (YG2.saves.voin == clientPrefabsVoin.Length)
                    {
                        YG2.saves.voin = 0;
                    }
                }
                else if (m <= 75)
                {
                    currentClientData = clientPrefabsBand[YG2.saves.band];
                    YG2.saves.band++;
                    if (YG2.saves.band == clientPrefabsBand.Length)
                    {
                        YG2.saves.band = 0;
                    }
                }
                else
                {
                    currentClientData = clientPrefabsAvan[YG2.saves.avan];
                    YG2.saves.avan++;
                    if (YG2.saves.avan == clientPrefabsAvan.Length)
                    {
                        YG2.saves.avan = 0;
                    }
                }
            }
        }
        GameManager.Instance.CurrentClient = currentClientData;

        // Создаем временный объект, который не добавляется в сцену
        GameObject tempSpriteObject = new GameObject("TempSpriteObject");
        Image spriteRenderer = tempSpriteObject.AddComponent<Image>();
        spriteRenderer.sprite = currentClientData.prefab;
        spriteRenderer.SetNativeSize();
        ClientAnimator.SetBool("gogo", true);
        // Клонируем временный объект и добавляем его в сцену
        GameObject clonedSpriteObject = Instantiate(tempSpriteObject, ClientTransform);
        clonedSpriteObject.transform.localPosition = new Vector3(0, 0, 0);
        // Удаляем временный объект, так как он больше не нужен
        DestroyImmediate(tempSpriteObject);

        // Присваиваем клонированный объект переменной currentClient
        currentClient = clonedSpriteObject;
        //currentClient.transform.localPosition = start;
        isClientActive = true;
        isOrderCompleted = false; // Сброс флага завершения заказа
        StartCoroutine(MoveClient());
    }


    public float delay = 0.01f;


    private IEnumerator ShowText(string fullText)
    {
        int characterCount = fullText.Length;
        if (characterCount > 242)
        {
            phraseText.fontSize = 23;
        }
        else
        {
            phraseText.fontSize = 27;
        }
        phraseText.text = ""; // Очищаем текстовый компонент

        foreach (char letter in fullText)
        {
            phraseText.text += letter; // Добавляем букву к тексту
            yield return new WaitForSeconds(delay); // Ждем заданное время
        }
    }
    bool IsPointerOverGameObject(GameObject gameObject)
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = Input.mousePosition;
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (RaycastResult result in results)
        {
            if (result.gameObject == gameObject)
            {
                return true;
            }
        }
        return false;
    }
    public GameObject KorolNashPrishel;
    public GameObject Korolevish;
    public GameObject TEXT1;
    public GameObject TEXT2;
    public IEnumerator MoveClient()
    {
        if (currentClientData != KOROL)
        {
            yield return new WaitForSeconds(1.1f);
            ClientManager.Instance.OnClientReachedMidPoint();
            yield return new WaitUntil(() => !dialogPanel.activeSelf);

            if (!isOrderAccepted)
            {
                yield return new WaitForSeconds(1f);
                ClientAnimator.SetBool("gogogo", true);
                yield return new WaitForSeconds(2.2f);
                StartCoroutine(OnClientExit());
            }
            else
            {
                yield return new WaitUntil(() => isOrderCompleted); // Ожидание завершения заказа
                yield return new WaitForSeconds(1f);
                ClientAnimator.SetBool("gogogo", true);
                yield return new WaitForSeconds(2.2f);
                StartCoroutine(OnClientExit());
            }
        }
        else
        {
            yield return new WaitForSeconds(1.1f);
            KorolNashPrishel.SetActive(true);
            TEXT1.SetActive(true);
            while (true)
            {
                if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Korolevish))
                {
                    break;
                }
                yield return null;
            }

            while (Input.GetMouseButton(0))
            {
                yield return null;
            }
            TEXT1.SetActive(false);
            TEXT2.SetActive(true);
            while (true)
            {
                if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(Korolevish))
                {
                    break;
                }
                yield return null;
            }

            while (Input.GetMouseButton(0))
            {
                yield return null;
            }
            Korolevish.SetActive(false);
            KorolNashPrishel.SetActive(false);
            ClientManager.Instance.OnClientReachedMidPoint();
            yield return new WaitUntil(() => !dialogPanel.activeSelf);
            yield return new WaitUntil(() => isOrderCompleted); // Ожидание завершения заказа
            yield return new WaitForSeconds(1f);
            ClientAnimator.SetBool("gogogo", true);
            yield return new WaitForSeconds(2.2f);
            StartCoroutine(OnClientExit());
        }
    }
    public void OnClientReachedMidPoint()
    {

        if (YG2.envir.language == "ru")
        {
            NameClient.text = currentClientData.Name;
        }
        else if (YG2.envir.language == "en")
        {
            NameClient.text = currentClientData.Name_en;
        }
        if (YG.YG2.envir.language == "ru")
        {
            StartCoroutine(ShowText(currentClientData.phrases[currentClientData.i]));
        }
        else if (YG.YG2.envir.language == "en")
        {
            StartCoroutine(ShowText(currentClientData.phrases_en[currentClientData.i]));
        }
        int r = 0;
        CurrentListWeaponsDragged.Clear();
        foreach (WeaponData i in currentClientData.weapons[currentClientData.i])
        {
            CurrentListWeaponsDragged.Add(null);
            r++;
        }
        dialogPanel.SetActive(true);
        acceptButton.gameObject.SetActive(true);
        if(currentClientData==KOROL)
        {
            rejectButton.gameObject.SetActive(false);
        }
        else
        {
            rejectButton.gameObject.SetActive(true);
        }
    }
    public GameObject master;
    public IEnumerator OnClientExit()
    {
        Destroy(currentClient);
        ClientAnimator.SetBool("gogogo", false);
        ClientAnimator.SetBool("gogo", false);
        dialogPanel.SetActive(false); // Скрыть диалоговую панель при выходе клиента
        if(currentClientData==KOROL)
        {
            KorolNashPrishel.SetActive(true);
            master.SetActive(true);
            while (true)
            {
                if (Input.GetMouseButtonDown(0) && IsPointerOverGameObject(master))
                {
                    break;
                }
                yield return null;
            }
            while (Input.GetMouseButton(0))
            {
                yield return null;
            }
            KorolNashPrishel.SetActive(false);
            YG2.saves.IFinishGame = true;
        }
        isClientActive = false;
    }

    private void OnAccept()
    {
        ASSound.PlayOneShot(sounds[2]);
        CurrentPage = 1;
        o = 1;
        foreach (Transform child in InventoryManager.Instance.gridLayoutGroup)
        {
            Image canvasGroup2 = child.GetComponent<Image>();
            canvasGroup2.raycastTarget = true;
        }
        isOrderAccepted = true;
        acceptButton.gameObject.SetActive(false); // Скрыть кнопку принятия
        rejectButton.gameObject.SetActive(false); // Скрыть кнопку отклонения
        Prodat.SetActive(true);
    }
    public GameObject dima;

    private void OnReject()
    {
        YG2.saves.forreview+=1;
        ASSound.PlayOneShot(sounds[1]);
        currentClientData.i += 1;
        YG.YG2.saves.Reputation -= 1;
        GameObject neww = Instantiate(plus, dima.transform);
        Transform gg = neww.transform.Find("Money").GetComponent<Transform>();
        gg.gameObject.SetActive(false);
        Text reputations = neww.transform.Find("Reputation/Text").GetComponent<Text>();
        reputations.text = "-1";
        dialogPanel.SetActive(false);
    }

}