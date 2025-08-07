using System.Collections;
using System.Collections.Generic;
using Unity.Burst;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class LvlUp : MonoBehaviour
{
    public AudioClip[] sounds;
    public AudioSource ASSound;
    public static LvlUp Instance;
    public SpriteRenderer CurrentMeha1;
    public SpriteRenderer CurrentMeha2;
    public SpriteRenderer Currentgorn;
    public Sprite[] gornkart;
    public Sprite[] mehakart;

    public GameObject mehaa;
    public GameObject gornn;
    public GameObject krasno;
    public GameObject sila;
    public GameObject vinoslivost;

    public GameObject Cenagorn;
    public GameObject Cenameha;
    public GameObject Cenavinos;
    public GameObject Cenasila;
    public GameObject Cenakras;



    //public int lvlmeha = 0;
    //public int lvlgorn = 0;
    //public int lvlvinos = 0;
    //public int lvlkrasnorech = 0;
    //public int lvlmasterstvo = 0;
    public Image[] gorn;
    public Image[] meha;
    public List<Image> vinos = new List<Image>();
    public List<Image> krasnorech = new List<Image>();
    public List<Image> masterstvo = new List<Image>();
    public int[] gorn1;
    public int[] meha1;
    public int[] vinos1;
    public int[] krasnorech1;
    public int[] masterstvo1;
    public Text gorn2;
    public Text meha2;
    public Text vinos2;
    public Text krasnorech2;
    public Text masterstvo2;

    public Canvas canvas;
    public GameObject gorni;
    public GameObject mehi;

    public GameObject zamok1;
    public GameObject zamok2;

    public GameObject ISOO;
    public GameObject ISOO1;
    public GameObject GOOO;
    public GameObject GOOO1;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        gorn1 = new int[3] { 10000, 17500, 25000 };
        meha1 = new int[3] { 5000, 10000, 15000 };
        vinos1 = new int[8] { 30, 50, 70, 90, 110, 130, 150, 175 };
        krasnorech1 = new int[8] { 20, 40, 60, 80, 100, 120, 140, 160 };
        masterstvo1 = new int[8] { 10, 25, 45, 65, 85, 105, 125, 145 };
    }
    private void Start()
    {
        GameManager.Instance.Materials[6].isAvaible = false;
        GameManager.Instance.Materials[7].isAvaible = false;
        GameManager.Instance.Ores[5].isAvaible = false;
        GameManager.Instance.Ores[6].isAvaible = false;
        GameManager.Instance.Materials[3].isAvaible = false;
        GameManager.Instance.Materials[4].isAvaible = false;
        GameManager.Instance.Materials[5].isAvaible = false;
        int e1 = 0;
        while(e1!=YG2.saves.lvlgorn)
        {
            gorn[e1].color = new Color(103f / 255f, 214f / 255f, 253f / 255f, 1f);
            e1 += 1;
            Currentgorn.sprite = gornkart[e1];
            SmeltingManager.Instance.Gornnn.sprite = gornkart[e1];
            if (e1 == 1)
            {
                GameManager.Instance.Materials[3].isAvaible = true;
                GameManager.Instance.Materials[4].isAvaible = true;
                SmeltingManager.Instance.maxConcurrentSmelts += 1;
                zamok1.SetActive(false);

            }
            else if (e1 == 2)
            {
                GameManager.Instance.Materials[5].isAvaible = true;
                zamok2.SetActive(false);
                SmeltingManager.Instance.maxConcurrentSmelts += 1;
            }
            else if (e1 == 3)
            {
                GameManager.Instance.Materials[6].isAvaible = true;
                GameManager.Instance.Materials[7].isAvaible = true;
                GameManager.Instance.Ores[5].isAvaible = true;
                GameManager.Instance.Ores[6].isAvaible = true;
                ShopManager.Instance.i = 1;
            }
        }
        int e2=0;
        while(e2!=YG2.saves.lvlmeha)
        {
            meha[e2].color = new Color(103f / 255f, 214f / 255f, 253f / 255f, 1f);
            e2+= 1;
            SmeltingManager.Instance.CurrentTemperatureUP += 50f;
            CurrentMeha1.transform.localScale = new Vector3(22.5f, 22.5f, 1);
            CurrentMeha1.sprite = mehakart[e2];
            SmeltingManager.Instance.MaxTemp += 500;
            CurrentMeha2.transform.localScale = new Vector3(22.5f, 22.5f, 1);
            CurrentMeha2.sprite = mehakart[e2];
            SmeltingManager.Instance.CurrentMeha1.sprite = mehakart[e2];
            SmeltingManager.Instance.CurrentMeha1.transform.localScale = new Vector3(22.5f, 22.5f, 1);
            SmeltingManager.Instance.CurrentMeha2.sprite = mehakart[e2];
            SmeltingManager.Instance.CurrentMeha2.transform.localScale = new Vector3(22.5f, 22.5f, 1);
            if (e2 == 1)
            {
                ISOO.SetActive(true);
                ISOO1.SetActive(true);
            }
            else if (e2== 2)
            {
                GOOO.SetActive(true);
                GOOO1.SetActive(true);
            }
        }
        int e4 = 0;
        while (e4 != YG2.saves.lvlvinos)
        {
            vinos[e4].color = new Color(103f / 255f, 214f / 255f, 253f / 255f, 1f);
            e4 += 1;
            GameManager.Instance.Maxenergy += 4;
        }
        int e5 = 0;
        while (e5 != YG2.saves.lvlmasterstvo)
        {
            masterstvo[e5].color = new Color(103f / 255f, 214f / 255f, 253f / 255f, 1f);
            e5 += 1;
            SmeltingManager.Instance.udar -= 1;
        }
        int e3 = 0;
        while (e3 != YG2.saves.lvlkrasnorech)
        {
            krasnorech[e3].color = new Color(103f / 255f, 214f / 255f, 253f / 255f, 1f);
            e3 += 1;
        }
    }
    public void Update()
    {
        if (YG2.saves.lvlmeha < 3)
        {
            meha2.text = meha1[YG2.saves.lvlmeha].ToString();
        }
        if (YG2.saves.lvlgorn < 3)
        {
            gorn2.text = gorn1[YG2.saves.lvlgorn].ToString();
        }
        if (YG2.saves.lvlvinos < 8)
        {
            vinos2.text = vinos1[YG2.saves.lvlvinos].ToString();
        }
        if (YG2.saves.lvlkrasnorech < 8)
        {
            krasnorech2.text = krasnorech1[YG2.saves.lvlkrasnorech].ToString();
        }
        if (YG2.saves.lvlmasterstvo < 8)
        {
            masterstvo2.text = masterstvo1[YG2.saves.lvlmasterstvo].ToString();
        }
        if (YG2.saves.lvlmeha == 3)
        {
            mehaa.SetActive(false);
            Cenameha.SetActive(false);
        }
        if (YG2.saves.lvlgorn == 3)
        {
            gornn.SetActive(false);
            Cenagorn.SetActive(false);
        }
        if (YG2.saves.lvlmasterstvo == 8)
        {
            sila.SetActive(false);
            Cenasila.SetActive(false);
        }
        if (YG2.saves.lvlkrasnorech == 8)
        {
            krasno.SetActive(false);
            Cenakras.SetActive(false);
        }
        if (YG2.saves.lvlvinos == 8)
        {
            vinoslivost.SetActive(false);
            Cenavinos.SetActive(false);
        }
    }

    public void vopros()
    {
        ASSound.PlayOneShot(sounds[1]);
    }
    
    public void mehaup()
    {
        if (YG2.saves.money >= meha1[YG2.saves.lvlmeha])
        {
            ASSound.PlayOneShot(sounds[3]);
            YG2.saves.money -= meha1[YG2.saves.lvlmeha];
            Instantiate(mehi, canvas.transform);
            meha[YG2.saves.lvlmeha].color = new Color(103f / 255f, 214f / 255f, 253f / 255f, 1f);
            YG2.saves.lvlmeha += 1;
            SmeltingManager.Instance.CurrentTemperatureUP += 50f;
            CurrentMeha1.transform.localScale = new Vector3(22.5f, 22.5f, 1);
            CurrentMeha1.sprite = mehakart[YG2.saves.lvlmeha];
            SmeltingManager.Instance.MaxTemp += 500;
            CurrentMeha2.transform.localScale = new Vector3(22.5f, 22.5f, 1);
            CurrentMeha2.sprite = mehakart[YG2.saves.lvlmeha];
            SmeltingManager.Instance.CurrentMeha1.sprite = mehakart[YG2.saves.lvlmeha];
            SmeltingManager.Instance.CurrentMeha1.transform.localScale = new Vector3(22.5f, 22.5f, 1);
            SmeltingManager.Instance.CurrentMeha2.sprite = mehakart[YG2.saves.lvlmeha];
            SmeltingManager.Instance.CurrentMeha2.transform.localScale = new Vector3(22.5f, 22.5f, 1);
            if (YG2.saves.lvlmeha == 1)
            {
                ISOO.SetActive(true);
                ISOO1.SetActive(true);
            }
            else if (YG2.saves.lvlmeha == 2)
            {
                GOOO.SetActive(true);
                GOOO1.SetActive(true);
            }
        }
        else
        {
            if (YG2.envir.language == "ru")
            {
                SmeltingManager.Instance.GoConsole("Слишком мало денег");
            }
            else if (YG2.envir.language == "en")
            {
                SmeltingManager.Instance.GoConsole("Too little money");
            }
            
        }
    }
    public void gornup()
    {

        if (YG2.saves.money >= gorn1[YG2.saves.lvlgorn])
        {
            ASSound.PlayOneShot(sounds[2]);
            YG2.saves.money -= gorn1[YG2.saves.lvlgorn];
            gorn[YG2.saves.lvlgorn].color = new Color(103f / 255f, 214f / 255f, 253f / 255f, 1f);
            YG2.saves.lvlgorn += 1;
            Currentgorn.sprite = gornkart[YG2.saves.lvlgorn];
            SmeltingManager.Instance.Gornnn.sprite = gornkart[YG2.saves.lvlgorn];
            Instantiate(gorni, canvas.transform);
            if (YG2.saves.lvlgorn == 1)
            {
                GameManager.Instance.Materials[3].isAvaible = true;
                GameManager.Instance.Materials[4].isAvaible = true;
                SmeltingManager.Instance.maxConcurrentSmelts += 1;
                zamok1.SetActive(false);

            }
            else if (YG2.saves.lvlgorn == 2)
            {
                GameManager.Instance.Materials[5].isAvaible = true;
                zamok2.SetActive(false);
                SmeltingManager.Instance.maxConcurrentSmelts += 1;
            }
            else if (YG2.saves.lvlgorn == 3)
            {
                GameManager.Instance.Materials[6].isAvaible = true;
                GameManager.Instance.Materials[7].isAvaible = true;
                GameManager.Instance.Ores[5].isAvaible = true;
                GameManager.Instance.Ores[6].isAvaible = true;
                ShopManager.Instance.i = 1;
            }
        }
        else
        {
            if (YG2.envir.language == "ru")
            {
                SmeltingManager.Instance.GoConsole("Слишком мало денег");
            }
            else if (YG2.envir.language == "en")
            {
                SmeltingManager.Instance.GoConsole("Too little money");
            }
        }
    }
    public void vinosup()
    {

        if (YG.YG2.saves.Reputation >= vinos1[YG2.saves.lvlvinos])
        {
            ASSound.PlayOneShot(sounds[0]);
            vinos[YG2.saves.lvlvinos].color = new Color(103f / 255f, 214f / 255f, 253f / 255f, 1f);
            YG2.saves.lvlvinos += 1;
            GameManager.Instance.Maxenergy += 4;
        }
        else
        {
            if (YG2.envir.language == "ru")
            {
                SmeltingManager.Instance.GoConsole("Слишком маленькая репутация");
            }
            else if (YG2.envir.language == "en")
            {
                SmeltingManager.Instance.GoConsole("The reputation is too small");
            }
            
        }

    }
    public void krasnorechup()
    {

        if (YG.YG2.saves.Reputation >= krasnorech1[YG2.saves.lvlkrasnorech])
        {
            ASSound.PlayOneShot(sounds[0]);
            krasnorech[YG2.saves.lvlkrasnorech].color = new Color(103f / 255f, 214f / 255f, 253f / 255f, 1f);
            YG2.saves.lvlkrasnorech += 1;
            YG2.saves.multiplier += 0.05f;
        }
        else
        {
            if (YG2.envir.language == "ru")
            {
                SmeltingManager.Instance.GoConsole("Слишком маленькая репутация");
            }
            else if (YG2.envir.language == "en")
            {
                SmeltingManager.Instance.GoConsole("The reputation is too small");
            }
        }
    }
    public void masterstvoup()
    {

        if (YG.YG2.saves.Reputation >= masterstvo1[YG2.saves.lvlmasterstvo])
        {
            ASSound.PlayOneShot(sounds[0]);
            masterstvo[YG2.saves.lvlmasterstvo].color = new Color(103f / 255f, 214f / 255f, 253f / 255f, 1f);
            YG2.saves.lvlmasterstvo += 1;
            SmeltingManager.Instance.udar -= 1;
        }
        else
        {
            if (YG2.envir.language == "ru")
            {
                SmeltingManager.Instance.GoConsole("Слишком маленькая репутация");
            }
            else if (YG2.envir.language == "en")
            {
                SmeltingManager.Instance.GoConsole("The reputation is too small");
            }
        }
    }

    public GameObject Help;
    public Text Glav;
    public Text Opisanie;

    public void gorn_vopros()
    {
        ASSound.PlayOneShot(sounds[1]);
        Help.SetActive(true);
        if (YG2.envir.language == "ru")
        {
            Glav.text = "Горн";
            Opisanie.text = "При повышении уровня горна вы сможете работать с новыми рудами и металлами.";
        }
        else if (YG2.envir.language == "en")
        {
            Glav.text = "The Forge";
            Opisanie.text = "As your forge level increases, you will be able to work with new ores and metals.";
        }
        
    }
    public void meha_vopros()
    {
        ASSound.PlayOneShot(sounds[1]);
        Help.SetActive(true);
        if (YG2.envir.language == "ru")
        {
            Glav.text = "Меха";
            Opisanie.text = "При повышении уровня мехов вы не только сможете эффективнее раздувать огонь, но и увеличите максимальную температуру.";
        }
        else if (YG2.envir.language == "en")
        {
            Glav.text = "Bellows";
            Opisanie.text = "As you level up your bellows, you will not only be able to fan the fire more efficiently, but also increase the maximum temperature.";
        }
    }
    public void krasno_vopros()
    {
        ASSound.PlayOneShot(sounds[1]);
        Help.SetActive(true);
        if (YG2.envir.language == "ru")
        {
            Glav.text = "Красноречие";
            Opisanie.text = "При повышении уровня красноречия вы сможете лучше торговаться с клиентами и увеличивать цену запрашиваемого оружия.";
        }
        else if (YG2.envir.language == "en")
        {
            Glav.text = "Eloquence";
            Opisanie.text = "As you increase your eloquence level, you will be able to better bargain with customers and increase the price of the requested weapons.";
        }
    }
    public void masters_vopros()
    {
        ASSound.PlayOneShot(sounds[1]);
        Help.SetActive(true);
        if (YG2.envir.language == "ru")
        {
            Glav.text = "Мастерство";
            Opisanie.text = "При повышении уровня мастерства вы сможете быстрее делать клинки для оружий.";
        }
        else if (YG2.envir.language == "en")
        {
            Glav.text = "Mastery";
            Opisanie.text = "As you increase your skill level, you will be able to make blades for weapons faster.";
        }
    }
    public void vinos_vopros()
    {
        ASSound.PlayOneShot(sounds[1]);
        Help.SetActive(true);
        if (YG2.envir.language == "ru")
        {
            Glav.text = "Выносливость";
            Opisanie.text = "При повышении уровня выносливости вы сможете дольше не спать и выполнять больше заказов за один день.";
        }
        else if (YG2.envir.language == "en")
        {
            Glav.text = "Endurance";
            Opisanie.text = "With increased stamina, you will be able to stay awake longer and complete more orders in one day.";
        }
    }
    public void exit12()
    {
        ASSound.PlayOneShot(sounds[4]);
        ShopManager.Instance.nado = 0;
        Help.SetActive(false);
    }

}
