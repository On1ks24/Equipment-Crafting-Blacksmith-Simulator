using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class ShopManager : MonoBehaviour
{
    public AudioClip[] sounds;
    public AudioSource ASSound;
    public static ShopManager Instance;
    public GameObject itemPrefab; // Префаб элемента магазина
    public Transform content; // Контент GridLayoutGroup
    public int i = 1;

    public Dictionary<Ore, int> OreCounts;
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
    void Start()
    {
        OreCounts = new Dictionary<Ore, int>();
        foreach(Ore s in GameManager.Instance.Ores)
        {
            OreCounts[s] = 1;
        }
        foreach (Ore ore in GameManager.Instance.Ores)
        {
            CreateShopItem(ore);
        }
    }
    public GameObject tikbonus1;
    public GameObject netikbonus1;
    public GameObject netikbonus2;
    private void Update()
    {
        SmeltingManager.Instance.UpdateOre();
        if (i == 1)
        {
            foreach (Transform child in content)
            {
                Destroy(child.gameObject);
            }
            foreach (Ore ore in GameManager.Instance.OresForShop)
            {
                CreateShopItem(ore);
            }
            i = 0;
        }
        if((YG2.saves.time==0) || (YG2.ServerTime()-YG2.saves.time>=14400000))
        {
            netikbonus1.SetActive(false); netikbonus2.SetActive(false);
            tikbonus1.SetActive(true);
        }
        else
        {
            netikbonus1.SetActive(true); netikbonus2.SetActive(true);
            tikbonus1.SetActive(false);
        }
    }
    public void tik()
    {
        YG2.saves.money += 100;
        YG2.saves.time=YG2.ServerTime();
        GameManager.Instance.Save();
        netikbonus1.SetActive(true); netikbonus2.SetActive(true);
        tikbonus1.SetActive(false);
    }
    public void chetire_vopros()
    {
        nado = 1;
        LvlUp.Instance.ASSound.PlayOneShot(LvlUp.Instance.sounds[1]);
        LvlUp.Instance.Help.SetActive(true);
        if (YG2.envir.language == "ru")
        {
            LvlUp.Instance.Glav.text = "Регулярная награда";
        }
        else if (YG2.envir.language == "en")
        {
            LvlUp.Instance.Glav.text = "Regular Reward";
        }
        StartCoroutine(UpdateBonusTimer());
    }
    public int nado = 0;
    public IEnumerator UpdateBonusTimer()
    {
        while (nado==1)
        {
            long remainingTime = 14400000 - (YG2.ServerTime() - YG2.saves.time);
            if (remainingTime <= 0)
            {
                if (YG2.envir.language == "ru")
                {
                    LvlUp.Instance.Opisanie.text = "Бонус доступен!";
                }
                else if (YG2.envir.language == "en")
                {
                    LvlUp.Instance.Glav.text = "The bonus is available!";
                }
            }
            else
            {
                TimeSpan timeSpan = TimeSpan.FromMilliseconds(remainingTime);
                if (YG2.envir.language == "ru")
                {
                    LvlUp.Instance.Opisanie.text = "До бонуса осталось: " + timeSpan.ToString(@"hh\:mm\:ss");
                }
                else if (YG2.envir.language == "en")
                {
                    LvlUp.Instance.Opisanie.text = "It's still until the bonus: " + timeSpan.ToString(@"hh\:mm\:ss");
                }
            }
            yield return new WaitForSeconds(1);
        }
    }
    void CreateShopItem(Ore ore)
    {
        if (ore.isAvaible)
        {
            GameObject itemGO = Instantiate(itemPrefab, content);

            Image icon = itemGO.transform.Find("Ico/Image")?.GetComponent<Image>();
            Text nameText = itemGO.transform.Find("Name/Name_txt")?.GetComponent<Text>();
            Button buyButton = itemGO.transform.Find("Button")?.GetComponent<Button>();
            Text kupit = buyButton.transform.Find("cost_txt")?.GetComponent<Text>();
            if(YG2.envir.language=="en")
            {
                kupit.text = "BUY";
            }
            Image cost = itemGO.transform.Find("Cost")?.GetComponent<Image>();
            Text costText = cost.transform.Find("cost_txt")?.GetComponent<Text>();
            icon.sprite = ore.prefab.GetComponent<Image>().sprite;
            if (YG2.envir.language == "ru")
            {
                nameText.text = ore.Name;
            }
            else if (YG2.envir.language == "en")
            {
                nameText.text = ore.Name_en;
            }
            costText.text = ore.cost.ToString();
            Button plus = itemGO.transform.Find("PlusMinus/Plus")?.GetComponent<Button>();
            Button minus = itemGO.transform.Find("PlusMinus/Minus")?.GetComponent<Button>();
            Transform minus1 = itemGO.transform.Find("PlusMinus/Minus/Text")?.GetComponent<Transform>();
            Text countText = itemGO.transform.Find("PlusMinus/Count/Text")?.GetComponent<Text>();
            minus1.gameObject.SetActive(false);
            countText.text = OreCounts[ore].ToString();
            plus.onClick.AddListener(() => pluscount(itemGO,ore));
            minus.onClick.AddListener(() => minusCount(itemGO, ore));
            buyButton.onClick.AddListener(() => BuyItem(ore));
        }
    }

    void pluscount(GameObject itemGO, Ore ore)
    {
        Image cost = itemGO.transform.Find("Cost")?.GetComponent<Image>();
        Text costText = cost.transform.Find("cost_txt")?.GetComponent<Text>();
        Transform plus = itemGO.transform.Find("PlusMinus/Plus/Text")?.GetComponent<Transform>();
        Transform minus = itemGO.transform.Find("PlusMinus/Minus/Text")?.GetComponent<Transform>();
        Text countText = itemGO.transform.Find("PlusMinus/Count/Text")?.GetComponent<Text>();

        if (OreCounts[ore]==1)
        {
            minus.gameObject.SetActive(true);
            OreCounts[ore] = 2;
            countText.text = OreCounts[ore].ToString();
            costText.text = (ore.cost * OreCounts[ore]).ToString();
        }    
        else if (OreCounts[ore]==2)
        {
            OreCounts[ore] = 5;
            countText.text = OreCounts[ore].ToString();
            costText.text = (ore.cost * OreCounts[ore]).ToString();
        }
        else if (OreCounts[ore]==5)
        {
            OreCounts[ore] = 10;
            countText.text = OreCounts[ore].ToString();
            costText.text = (ore.cost * OreCounts[ore]).ToString();
            plus.gameObject.SetActive(false);
        }
    }

    void minusCount(GameObject itemGO, Ore ore)
    {
        Image cost = itemGO.transform.Find("Cost")?.GetComponent<Image>();
        Text costText = cost.transform.Find("cost_txt")?.GetComponent<Text>();
        Transform plus = itemGO.transform.Find("PlusMinus/Plus/Text")?.GetComponent<Transform>();
        Transform minus = itemGO.transform.Find("PlusMinus/Minus/Text")?.GetComponent<Transform>();
        Text countText = itemGO.transform.Find("PlusMinus/Count/Text")?.GetComponent<Text>();
        if (OreCounts[ore] == 2)
        {
            minus.gameObject.SetActive(false);
            OreCounts[ore] = 1;
            countText.text = OreCounts[ore].ToString();
            costText.text = (ore.cost * OreCounts[ore]).ToString();
        }
        else if (OreCounts[ore] == 5)
        {
            OreCounts[ore] = 2;
            countText.text = OreCounts[ore].ToString();
            costText.text = (ore.cost * OreCounts[ore]).ToString();
        }
        else if(OreCounts[ore] == 10)
        {
            plus.gameObject.SetActive(true);
            OreCounts[ore] = 5;
            countText.text = OreCounts[ore].ToString();
            costText.text = (ore.cost * OreCounts[ore]).ToString();
        }
    }
    void BuyItem(Ore ore)
    {
        if (YG2.saves.money >= ore.cost * OreCounts[ore])
        {
            ASSound.PlayOneShot(sounds[0]);
            GameManager.Instance.OreInventory[ore] += OreCounts[ore];
            SmeltingManager.Instance.nado = 1;
            if (ore == GameManager.Instance.Ores[0]) 
            {
                YG2.saves.drevo += OreCounts[ore];
            }
            YG2.saves.money -= ore.cost * OreCounts[ore];
            foreach(Transform child in content)
            {
                Image icon = child.transform.Find("Ico/Image")?.GetComponent<Image>();
                if(icon.sprite==ore.prefab.GetComponent<Image>().sprite)
                {
                    Animator animator = icon.GetComponent<Animator>();
                    StartCoroutine(PlayAnimationAndReset(animator));
                }
            }
        }
        else
        {
            if (YG2.envir.language == "ru")
            {
                SmeltingManager.Instance.GoConsole("Недостаточно денег");
            }
            else if (YG2.envir.language == "en")
            {
                SmeltingManager.Instance.GoConsole("Not enough money");
            }
        }
    }

    private IEnumerator PlayAnimationAndReset(Animator animator)
    {
        animator.SetBool("nikitka", true);

        // Ждем пока анимация завершится
        yield return new WaitForEndOfFrame(); // Это нужно, чтобы анимация началась
        float animationLength = animator.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(animationLength);
        animator.SetBool("nikitka", false);
    }

}
