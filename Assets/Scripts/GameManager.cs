using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.UI;
using YG;
using YG.Insides;

public interface DataItem { }

public class GameManager : MonoBehaviour
{
    //public bool IFinishGame=false;
    public Text day;
    public Image black1;
    public Image black2;
    public Image black3;
    public Image black4;
    public AudioClip[] sounds;
    public AudioSource ASSound;
    public AudioSource Musicc;
    public AudioClip[] musics;
    //≈ƒ»Õ—“¬≈ÕÕ€… › «≈ÃœÀﬂ–
    public static GameManager Instance;
    //Cœ»—Œ  ƒÀﬂ ‘» —¿ — ≈…À¿ ¡ŒÀ‹ÿ»’ ƒ≈“¿À≈…
    public List<TypeWeapon> BigDetails=new List<TypeWeapon>();
    //Œ—ÕŒ¬Õ¿ﬂ ’”…Õﬂ ƒÀﬂ —Œ’–¿Õ≈Õ»ﬂ
    //public int money = 2000;
    //public int Reputation = 0;
    //public int energy = 20;
    public int Maxenergy = 20;
    public Text Money1;
    public Text Reputation1;
    public Text Energy1;
    //»Ì‚ÂÌÚ‡Ë
    public Dictionary<WeaponData, int> WeaponInventory;
    public Dictionary<Ore, int> OreInventory;
    public Dictionary<Blade, int> BladeInventory;
    public Dictionary<MaterialData, int> MaterialInventory;

    //¬—≈ › «≈ÃœÀﬂ–€ Œ¡⁄≈ “Œ¬
    public List<WeaponData> Weapons = new List<WeaponData>();
    public List<Blade> Blades1 = new List<Blade>();
    public List<Blade> Blades = new List<Blade>();
    public List<Ore> Ores = new List<Ore>();
    public List<MaterialData> Materials = new List<MaterialData>();

    //ÚÂÍÛ˘ËÈ ÍÎËÂÌÚ
    public ClientData CurrentClient;
    //ıÁ
    public WeaponData CurrentSellWeapon;
    public WeaponData CurrentMakeWeapon;

    public List<DataItem> Filters=new List<DataItem>();

    //œ≈–≈’Œƒ Ã≈∆ƒ” —÷≈Õ¿Ã»
    public GameObject Store;
    public GameObject StorePanel;
    public GameObject Counter;
    public GameObject CounterPanel;
    public GameObject LevelUp;
    public GameObject LevelUpPanel;
    public GameObject Smelting;
    public GameObject SmeltingPanel;
    public GameObject OrePanel;
    public GameObject MaterialPanel;
    public Text Panel;
    public GameObject client;
    private bool isResettingEnergy = false;
    int hj = 0;

    public List<Ore> OresForShop = new List<Ore>();

    public GameObject voskl;
    public List<Text> TextTranslate = new List<Text>();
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
        Filters.Add(Materials[0]); Filters.Add(Blades[44]); Filters.Add(Blades[52]); Filters.Add(Blades[36]); Filters.Add(Blades[20]); Filters.Add(Blades[28]); Filters.Add(Blades[4]); Filters.Add(Blades[12]);
        OreInventory = new Dictionary<Ore, int>();
        WeaponInventory = new Dictionary<WeaponData, int>();
        MaterialInventory = new Dictionary<MaterialData, int>();
        BladeInventory = new Dictionary<Blade, int>();
        foreach (MaterialData i in Materials)
        {
            MaterialInventory[i] = 0;
        }
        foreach (WeaponData w in Weapons)
        {
            WeaponInventory[w] = 0;
        }
        foreach (Blade b in Blades)
        {
            BladeInventory[b] = 0;
        }
        foreach (Ore b in Ores)
        {
            OreInventory[b] = 0;
        }
    }
    public IEnumerator Save()
    {
        while(true)
        {
            yield return new WaitForSeconds(5f);
            YG2.SetLeaderboard("LeaderbordReputation", YG2.saves.Reputation);
            int r = 0;
            foreach (Ore ore in Ores)
            {
                YG2.saves.Oreo[r] = OreInventory[ore];
                r++;
            }
            int r1 = 0;
            foreach (MaterialData m in Materials)
            {
                YG2.saves.Metali[r1] = MaterialInventory[m];
                r1++;
            }
            int r2 = 0;
            foreach (WeaponData weapon in Weapons)
            {
                YG2.saves.Weaponi[r2] = WeaponInventory[weapon];
                r2++;
            }
            int r3 = 0;
            foreach (Blade b in Blades)
            {
                YG2.saves.Bladi[r3] = BladeInventory[b];
                r3++;
            }
            int s1 = 0;
            foreach (ClientData w in ClientManager.Instance.clientPrefabsBand)
            {
                YG2.saves.band1[s1] = w.i;
                s1++;
            }
            int s2 = 0;
            foreach (ClientData w in ClientManager.Instance.clientPrefabsVoin)
            {
                YG2.saves.voi1[s2]=w.i;
                s2++;
            }
            int s3 = 0;
            foreach (ClientData w in ClientManager.Instance.clientPrefabsAvan)
            {
                YG2.saves.avan1[s3]=w.i;
                s3++;
            }
            int s4 = 0;
            foreach (ClientData w in ClientManager.Instance.clientPrefabsKommand)
            {
                YG2.saves.komand1[s4]= w.i;
                s4++;
            }
            int s5 = 0;
            foreach (ClientData w in ClientManager.Instance.clientPrefabsKrest)
            {
                YG2.saves.krest1[s5]= w.i;
                s5++;
            }
            YG2.SaveProgress();
        }
    }
    public GameObject Review;

    private void CheckMoney()
    {
        if (YG2.saves.forreview>0 && YG2.saves.forreview % 10 == 0 && YG2.saves.forreview != YG2.saves.lastCheckedValue && !YG2.saves.IWantReview && !Education.Instance.Education1.activeSelf)
        {
            Review.SetActive(true);
            YG2.saves.lastCheckedValue = YG2.saves.forreview;
        }
    }
    public void exitReview()
    {
        ASSound.PlayOneShot(sounds[2]);
        Review.SetActive(false);
    }
    public void Start()
    {
        if(YG2.envir.language=="en")
        {
            TextTranslate[0].text = "RECEIVED!";
            TextTranslate[1].text = "RECEIVE";
            TextTranslate[2].text = "REGULAR BONUS";
            TextTranslate[3].text = "AD";
            TextTranslate[4].text = "AD";
            TextTranslate[5].text = "AD";
            TextTranslate[6].text = "AD";
            TextTranslate[7].text = "BELLOWS";
            TextTranslate[8].text = "FORGE";
            TextTranslate[9].text = "ENDURANCE";
            TextTranslate[10].text = "ELOQUENCE";
            TextTranslate[11].text = "MASTERY";
            TextTranslate[12].text = "Settings";
            TextTranslate[13].text = "Music";
            TextTranslate[14].text = "Sound";
            TextTranslate[15].text = "RESET PROGRESS";
            TextTranslate[16].text = "Forge";
            TextTranslate[17].text = "Short";
            TextTranslate[18].text = "Long";
            TextTranslate[19].text = "Assemble";
            TextTranslate[20].text = "SELECT THE REQUIRED BLADE";
            TextTranslate[21].text = "Done!";
            TextTranslate[22].text = "AGREE";
            TextTranslate[23].text = "DENY";
            TextTranslate[24].text = "SELL";
            TextTranslate[25].text = "RESET";
            TextTranslate[26].text = "[DRAG THE WEAPON HERE]";
            TextTranslate[27].text = "Achievement";
            TextTranslate[28].text = "Create 50 ingots of iron";
            TextTranslate[29].text = "Buy 100 Wood";
            TextTranslate[30].text = "Create 20 ingots of tin";
            TextTranslate[31].text = "Create 20 ingots of copper";
            TextTranslate[32].text = "Create 20 ingots of bronze";
            TextTranslate[33].text = "Create 20 ingots of steel";
            TextTranslate[34].text = "Create 20 ingots of damascus steel";
            TextTranslate[35].text = "Create 10 ingots of silver";
            TextTranslate[36].text = "Create 10 ingots of gold";
            TextTranslate[37].text = "Create the most expensive weapon";
            TextTranslate[38].text = "Perform all the improvements";
            TextTranslate[39].text = "Reach the maximum level of the forge";
            TextTranslate[40].text = "Reach the maximum level of bellows";
            TextTranslate[41].text = "Reach the maximum furnace temperature";
            TextTranslate[42].text = "Create 100 Weapons";
            TextTranslate[43].text = "Complete multi-orders 20 times";
            TextTranslate[44].text = "Complete Peasant orders 20 times";
            TextTranslate[45].text = "Complete Bandits' orders 20 times";
            TextTranslate[46].text = "Complete Adventurer orders 20 times";
            TextTranslate[47].text = "Complete orders of Warriors 20 times";
            TextTranslate[48].text = "Complete the orders of all the Lords";
            TextTranslate[49].text = "To fulfill a special order";
            TextTranslate[50].text = "I always knew that you would reach great heights. You were my best student, and I'm proud of you.\r\nYou've always been striving for perfection. But remember that the path of a master never ends. If you want, you can always try your hand at another craft.\r\nI heard that a tailor's shop has opened in a nearby town. Maybe someday you'll want to try yourself there.\r\nYou can continue working if you want. See you later, my friend.";
            TextTranslate[51].text = "Hello, I've heard a lot of good things about you. Your reputation has reached my ears, and I decided to visit you personally.";
            TextTranslate[52].text = "Your efforts have not gone unnoticed. You have helped many people, and your work has benefited the entire kingdom. I came to express my gratitude and offer you a special order.";
            TextTranslate[53].text = "Welcome, young blacksmith! I see you're new. This is your new forge, and here you will learn the art of forging.";
            TextTranslate[54].text = "This forge has been here for many generations. She has survived wars and peaceful times, and has always been the heart of our small town.";
            TextTranslate[55].text = "Not only swords are forged here, but also other types of weapons. Every blacksmith who worked here left a piece of his soul within these walls.";
            TextTranslate[56].text = "But before we start, I have to ask you. Are you ready to study and become a part of this great tradition?";
            TextTranslate[57].text = "I respect your choice. I hope you know what to do. Good luck!";
            TextTranslate[58].text = "Great! Then let's continue...";
            TextTranslate[59].text = "Look! It looks like you have your first client! This is a great opportunity to showcase your skills.";
            TextTranslate[60].text = "If you agree to an order, you automatically accept it.";
            TextTranslate[61].text = "If you refuse, it will damage your reputation. I recommend that you chase away only bandits.";
            TextTranslate[62].text = "Click \"AGREE\" and accept the order.";
            TextTranslate[63].text = "Great! Now that you have accepted the order, you need to go to the forge to get started.";
            TextTranslate[64].text = "Now that you're in the forge, you need to choose a blade for your future weapon.";
            TextTranslate[65].text = "Hmm, when you chose the blades for the weapon, you found that you didn't have enough necessary materials to make the part.";
            TextTranslate[66].text = "Go to the tavern and buy everything you need.";
            TextTranslate[67].text = "Here you can buy the necessary materials to work in the forge. And also get a special reward for free.";
            TextTranslate[68].text = "Buy the necessary materials for your first order.";
            TextTranslate[69].text = "Good. Now go back to the forge.";
            TextTranslate[70].text = "Let's create your first ingot. Select an ingot and click to melt it.";
            TextTranslate[71].text = "Hmm, it seems you have a low furnace temperature for melting metals. Fill in the temperature scale with bellows.";
            TextTranslate[72].text = "Pinch and pull down, and then up, and repeat until the temperature scale is completely filled!";
            TextTranslate[73].text = "Great! Now the metal has completely melted. It remains to shape it!";
            TextTranslate[74].text = "Very good! Now it remains to melt the blades for the weapon.";
            TextTranslate[75].text = "Wonderful! You're doing great! So what? All that remains is to collect your first weapon, blacksmith. \r\nHurry up, the customer is waiting for his order!";
            TextTranslate[76].text = "Choose which blade you will use.";
            TextTranslate[77].text = "Hmm, please note that you also need resources to build weapons. But it's okay, I'll help you the first time, blacksmith.";
            TextTranslate[78].text = "That's much better, isn't it? Well, let's create your first weapon already! Click the \"Assemble\" button.";
            TextTranslate[79].text = "Now let's close the build and get back to the customer.";
            TextTranslate[80].text = "As you've already noticed, there are new weapons in your inventory. Give it to the client, let's see his reaction.";
            TextTranslate[81].text = "The price is green, which means that the customer is satisfied! If the price is red, then the customer will be unhappy with the order.";
            TextTranslate[82].text = "To avoid mistakes, pay attention to which weapon the client prefers.";
            TextTranslate[83].text = "If you still put the wrong weapon down, it doesn't matter, you can press the RESET button, and then the weapon will return back to your inventory.";
            TextTranslate[84].text = "Complete the deal!";
            TextTranslate[85].text = "Excellent! The client is satisfied! I can see that you're doing well. Now try to complete the orders yourself without my help. But I will definitely come back! Good luck!";
            TextTranslate[86].text = "Congratulations, blacksmith! You got a multi-order. This means that the client is asking you to create several weapons at once. Let me tell you how to do it.";
            TextTranslate[87].text = "First, create the first weapon and give it to the client.";
            TextTranslate[88].text = "Good! Now look at what the next weapon the client is asking for.";
            TextTranslate[89].text = "Now create a second weapon and give it to the client as well.";
            TextTranslate[90].text = "Great! All you have to do is complete the deal. Good luck!";
            TextTranslate[91].text = "It's amazing how quickly you've earned your first reputation! Well, now you have the opportunity to upgrade your skills!";
            TextTranslate[92].text = "Here you can upgrade your Forge and Bellows, as well as improve your blacksmith skills.";
            TextTranslate[93].text = "Your skill has now increased to 2! This means that now you can make weapons even faster.";
            TextTranslate[94].text = "You can view more detailed information about the improvement by clicking on the icon. Keep raising the reputation of your forge to attract more and more new customers. Good luck! I'll see you again...";
            TextTranslate[95].text = "Would you like to complete the training?";
            TextTranslate[96].text = "No";
            TextTranslate[97].text = "Yes";
            TextTranslate[98].text = "Are you sure?\n\nIt is not possible to cancel this action.";
            TextTranslate[99].text = "No";
            TextTranslate[100].text = "Yes";
            TextTranslate[101].text = "Resetting the progress...";
            TextTranslate[102].text = "Master";
            TextTranslate[103].text = "Master";
            TextTranslate[104].text = "King Dmitry";
            TextTranslate[105].text = "You fall asleep...";
        }
        YG2.onReviewSent += ThanksForReview;
        if (YG2.saves.IWantReview)
        {
            Maxenergy += 4;
        }
        int r = 0;
        foreach (Ore ore in Ores)
        {
            OreInventory[ore] = YG2.saves.Oreo[r];
            r++;
        }
        int r1 = 0;
        foreach (MaterialData m in Materials)
        {
            MaterialInventory[m] = YG2.saves.Metali[r1];
            r1++;
        }
        int r2 = 0;
        foreach (WeaponData weapon in Weapons)
        {
            WeaponInventory[weapon] = YG2.saves.Weaponi[r2];
            r2++;
        }
        int r3 = 0;
        foreach (Blade b in Blades)
        {
            BladeInventory[b] = YG2.saves.Bladi[r3];
            r3++;
        }
        GoToStore();
        GoToCounter();
        if (musics.Length > 0)
        {
            PlayRandomMusic();
        }
        if(!YG2.saves.IFinishEducation)
        {
            StartCoroutine(Education.Instance.EducationPartOne());
        }
        else
        {
            StartCoroutine(Save());
        }
    }
    public void ThanksForReview(bool Success)
    {
        if(Success)
        {
            YG2.saves.IWantReview = true;
            Maxenergy += 4;
            Review.SetActive(false);
        }
    }
    public Canvas canvas;
    public GameObject sleepblock;
    public void Update()
    {
        CheckMoney();
        if (YG2.saves.lvlvinos <= 7)
        {
            if (YG2.saves.Reputation >= LvlUp.Instance.vinos1[YG2.saves.lvlvinos])
            {
                voskl.SetActive(true);
            }
            else
            {
                voskl.SetActive(false);
            }
        }
        if (YG2.saves.lvlmasterstvo <= 7)
        {
            if (YG2.saves.Reputation >= LvlUp.Instance.masterstvo1[YG2.saves.lvlmasterstvo])
            {
                voskl.SetActive(true);
            }
            else
            {
                voskl.SetActive(false);
            }
        }
        if (YG2.saves.lvlkrasnorech <= 7)
        {
            if (YG2.saves.Reputation >= LvlUp.Instance.krasnorech1[YG2.saves.lvlkrasnorech])
            {
                voskl.SetActive(true);
            }
            else
            {
                voskl.SetActive(false);
            }
        }
        if (YG2.saves.lvlmeha <= 2)
        {
            if (YG2.saves.money >= LvlUp.Instance.meha1[YG2.saves.lvlmeha])
            {
                voskl.SetActive(true);
            }
            else
            {
                voskl.SetActive(false);
            }
        }
        if (YG2.saves.lvlgorn <= 2)
        {
            if (YG2.saves.money >= LvlUp.Instance.gorn1[YG2.saves.lvlgorn])
            {
                voskl.SetActive(true);
            }
            else
            {
                voskl.SetActive(false);
            }
        }
        day.text = YG2.saves.currentday.ToString();
        Money1.text = YG2.saves.money.ToString();
        Reputation1.text= YG2.saves.Reputation.ToString();
        Energy1.text=YG2.saves.energy.ToString()+'/'+Maxenergy.ToString();
        if (YG2.saves.energy == 0 && !isResettingEnergy)
        {
            if(!SmeltingManager.Instance.GoToSborkaBull)
            {
                canvas.sortingOrder = 2;
            }
            sleepblock.SetActive(true);
            StartCoroutine(ResetEnergyWithDelay());
        }
    }
    IEnumerator ResetEnergyWithDelay()
    {
        isResettingEnergy = true;
        yield return new WaitForSeconds(1f);
        YG2.InterstitialAdvShow();
        YG2.saves.energy = Maxenergy;
        YG2.saves.currentday += 1;
        ASSound.PlayOneShot(sounds[1]);
        yield return new WaitForSeconds(1f);
        if(!SmeltingManager.Instance.GoToSborkaBull)
        {
            canvas.sortingOrder = 1;
        }
        isResettingEnergy = false;
        sleepblock.SetActive(false);
        
    }
    public void GoToStore()
    {
        client.SetActive(false);
        black1.gameObject.SetActive(true);
        black2.gameObject.SetActive(true);
        black3.gameObject.SetActive(false);
        black4.gameObject.SetActive(true);
        hj++;
        if (hj > 2)
        {
            ASSound.PlayOneShot(sounds[0]);
        }
        GameObject[] parts = GameObject.FindGameObjectsWithTag("particle");
        foreach (GameObject j in parts)
        {
            Destroy(j);
        }
        if (YG2.envir.language == "ru")
        {
            Panel.text = "Ã‡„‡ÁËÌ";
        }
        else if (YG2.envir.language == "en")
        {
            Panel.text = "Shop";
        }
        Store.SetActive(true);
        StorePanel.SetActive(true);
        Smelting.SetActive(false);
        SmeltingPanel.SetActive(false);
        Counter.SetActive(false);
        CounterPanel.SetActive(false);
        LevelUp.SetActive(false);
        LevelUpPanel.SetActive(false);
        OrePanel.SetActive(true);
        MaterialPanel.SetActive(true);
        GameObject[] parts1 = GameObject.FindGameObjectsWithTag("Anim");
        foreach (GameObject j in parts1)
        {
            Destroy(j);
        }
        foreach (Transform child in SmeltingManager.Instance.smelting.transform)
        {
            Destroy(child.gameObject);
        }
    }
    void PlayRandomMusic()
    {
        int randomIndex = Random.Range(0, musics.Length);
        Musicc.clip = musics[randomIndex];
        Musicc.Play();
        Invoke("PlayRandomMusic", Musicc.clip.length);
    }
    public void GoToCounter()
    {
        client.SetActive(true);
        black1.gameObject.SetActive(false);
        black2.gameObject.SetActive(true);
        black3.gameObject.SetActive(true);
        black4.gameObject.SetActive(true);
        hj++;
        if (hj>2)
        {
            ASSound.PlayOneShot(sounds[0]);
        }
        GameObject[] parts = GameObject.FindGameObjectsWithTag("particle");
        foreach (GameObject j in parts)
        {
            Destroy(j);
        }
        if (YG2.envir.language == "ru")
        {
            Panel.text = "»Ì‚ÂÌÚ‡¸";
        }
        else if (YG2.envir.language == "en")
        {
            Panel.text = "Inventory";
        }
        Store.SetActive(false);
        StorePanel.SetActive(false);
        Smelting.SetActive(false);
        SmeltingPanel.SetActive(false);
        Counter.SetActive(true);
        CounterPanel.SetActive(true);
        LevelUp.SetActive(false);
        LevelUpPanel.SetActive(false);
        OrePanel.SetActive(false);
        MaterialPanel.SetActive(false);
        GameObject[] parts1 = GameObject.FindGameObjectsWithTag("Anim");
        foreach (GameObject j in parts1)
        {
            Destroy(j);
        }
        foreach (Transform child in SmeltingManager.Instance.smelting.transform)
        {
            Destroy(child.gameObject);
        }
    }
    public void GoToSmelting()
    {
        client.SetActive(false);
        black1.gameObject.SetActive(true);
        black2.gameObject.SetActive(false);
        black3.gameObject.SetActive(true);
        black4.gameObject.SetActive(true);
        hj++;
        if (hj > 2)
        {
            ASSound.PlayOneShot(sounds[0]);
        }
        
        if (YG2.envir.language == "ru")
        {
            Panel.text = " ÛÁÌˇ";
        }
        else if (YG2.envir.language == "en")
        {
            Panel.text = "Smithy";
        }
        Store.SetActive(false);
        StorePanel.SetActive(false);
        Smelting.SetActive(true);
        SmeltingPanel.SetActive(true);
        Counter.SetActive(false);
        CounterPanel.SetActive(false);
        LevelUp.SetActive(false);
        LevelUpPanel.SetActive(false);
        OrePanel.SetActive(true);
        MaterialPanel.SetActive(true);
        GameObject[] parts1 = GameObject.FindGameObjectsWithTag("Anim");
        foreach (GameObject j in parts1)
        {
            Destroy(j);
        }
        SmeltingManager.Instance.nado = 1;
        foreach (Transform child in SmeltingManager.Instance.smelting.transform)
        {
            Destroy(child.gameObject);
        }
    }
    public void GoToLevelUp()
    {
        client.SetActive(false);
        black1.gameObject.SetActive(true);
        black2.gameObject.SetActive(true);
        black3.gameObject.SetActive(true);
        black4.gameObject.SetActive(false);
        hj++;
        if (hj > 2)
        {
            ASSound.PlayOneShot(sounds[0]);
        }
        GameObject[] parts = GameObject.FindGameObjectsWithTag("particle");
        foreach (GameObject j in parts)
        {
            Destroy(j);
        }
        if(YG2.envir.language=="ru")
        {
            Panel.text = "”ÎÛ˜¯ÂÌËˇ";
        }
        else if (YG2.envir.language == "en")
        {
            Panel.text = "Improvements";
        }
        Store.SetActive(false);
        StorePanel.SetActive(false);
        Smelting.SetActive(false);
        SmeltingPanel.SetActive(false);
        Counter.SetActive(false);
        CounterPanel.SetActive(false);
        LevelUp.SetActive(true);
        LevelUpPanel.SetActive(true);
        OrePanel.SetActive(false);
        MaterialPanel.SetActive(false);
        GameObject[] parts1 = GameObject.FindGameObjectsWithTag("Anim");
        foreach (GameObject j in parts1)
        {
            Destroy(j);
        }
        foreach (Transform child in SmeltingManager.Instance.smelting.transform)
        {
            Destroy(child.gameObject);
        }
    }
    
}
