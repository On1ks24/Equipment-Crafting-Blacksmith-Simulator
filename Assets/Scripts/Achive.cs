using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YG;



public class Achive : MonoBehaviour
{
    public GameObject voskl;
    public GameObject[] Achives;
    //private bool[] achievementFlags = new bool[22];
    public void Start()
    {
        if (YG2.saves.achievementFlags[0])
        {
            odin();
        }
        if (YG2.saves.achievementFlags[1])
        {
            dva();
        }
        if (YG2.saves.achievementFlags[2])
        {
            tri();
        }
        if (YG2.saves.achievementFlags[3])
        {
            chetire();
        }
        if (YG2.saves.achievementFlags[4])
        {
            pyat();
        }
        if (YG2.saves.achievementFlags[5])
        {
            shest();
        }
        if (YG2.saves.achievementFlags[6])
        {
            sem();
        }
        if (YG2.saves.achievementFlags[7])
        {
            vosem();
        }
        if (YG2.saves.achievementFlags[8])
        {
            devyat();
        }
        if (YG2.saves.achievementFlags[9])
        {
            desyat();
        }
        if (YG2.saves.achievementFlags[10])
        {
            odinnad();
        }
        if (YG2.saves.achievementFlags[11])
        {
            dvennad();
        }
        if (YG2.saves.achievementFlags[12])
        {
            trinad();
        }
        if (YG2.saves.achievementFlags[13])
        {
            chetirenad();
        }
        if (YG2.saves.achievementFlags[14])
        {
            pyatnad();
        }
        if (YG2.saves.achievementFlags[15])
        {
            shestnad();
        }
        if (YG2.saves.achievementFlags[16])
        {
            semnad();
        }
        if (YG2.saves.achievementFlags[17])
        {
            vosemnad();
        }
        if (YG2.saves.achievementFlags[18])
        {
            devyatnad();
        }
        if (YG2.saves.achievementFlags[19])
        {
            dvadnad();
        }
        if (YG2.saves.achievementFlags[20])
        {
            dvadodinnad();
        }
        if (YG2.saves.achievementFlags[21])
        {
            dvaddvanad();
        }
    }
    public void Update()
    {
        if (!YG2.saves.achievementFlags[0])
        {
            Text text = Achives[0].transform.Find("+/Text").GetComponent<Text>();
            text.text= YG2.saves.ForAchivesMaterial[0].ToString();
        }
        if (!YG2.saves.achievementFlags[0] && YG2.saves.ForAchivesMaterial[0] >= 50)
        {
            Image image = Achives[0].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(odin);
            YG2.saves.achievementFlags[0] = true;
            voskl.SetActive(true);
        }
        if (!YG2.saves.achievementFlags[1])
        {
            Text text = Achives[1].transform.Find("+/Text").GetComponent<Text>();
            text.text = YG2.saves.drevo.ToString();
        }
        if (!YG2.saves.achievementFlags[1] && YG2.saves.drevo >= 100)
        {

            Image image = Achives[1].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            //ÈÑÏÐÀÂÜ

            Button button = image.gameObject.GetComponent<Button>();
            if (button == null)
            {
                button = image.gameObject.AddComponent<Button>();
            }
            button.onClick.AddListener(dva);
            YG2.saves.achievementFlags[1] = true;
            voskl.SetActive(true);
        }
        if (!YG2.saves.achievementFlags[2])
        {
            Text text = Achives[2].transform.Find("+/Text").GetComponent<Text>();
            text.text = YG2.saves.ForAchivesMaterial[1].ToString();
        }
        if (!YG2.saves.achievementFlags[2] && YG2.saves.ForAchivesMaterial[1] >= 20)
        {

            Image image = Achives[2].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(tri);
            YG2.saves.achievementFlags[2] = true;
            voskl.SetActive(true);
        }
        if (!YG2.saves.achievementFlags[3])
        {
            Text text = Achives[3].transform.Find("+/Text").GetComponent<Text>();
            text.text = YG2.saves.ForAchivesMaterial[2].ToString();
        }
        if (!YG2.saves.achievementFlags[3] && YG2.saves.ForAchivesMaterial[2] >= 20)
        {
            voskl.SetActive(true);
            Image image = Achives[3].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(chetire);
            YG2.saves.achievementFlags[3] = true;
        }
        if (!YG2.saves.achievementFlags[4])
        {
            Text text = Achives[4].transform.Find("+/Text").GetComponent<Text>();
            text.text = YG2.saves.ForAchivesMaterial[3].ToString();
        }
        if (!YG2.saves.achievementFlags[4] && YG2.saves.ForAchivesMaterial[3] >= 20)
        {
            voskl.SetActive(true);
            Image image = Achives[4].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(pyat);
            YG2.saves.achievementFlags[4] = true;
        }
        if (!YG2.saves.achievementFlags[5])
        {
            Text text = Achives[5].transform.Find("+/Text").GetComponent<Text>();
            text.text = YG2.saves.ForAchivesMaterial[4].ToString();
        }
        if (!YG2.saves.achievementFlags[5] && YG2.saves.ForAchivesMaterial[4] >= 20)
        {
            voskl.SetActive(true);
            Image image = Achives[5].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(shest);
            YG2.saves.achievementFlags[5] = true;
        }
        if (!YG2.saves.achievementFlags[6])
        {
            Text text = Achives[6].transform.Find("+/Text").GetComponent<Text>();
            text.text = YG2.saves.ForAchivesMaterial[5].ToString();
        }
        if (!YG2.saves.achievementFlags[6] && YG2.saves.ForAchivesMaterial[5] >= 20)
        {
            voskl.SetActive(true);
            Image image = Achives[6].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(sem);
            YG2.saves.achievementFlags[6] = true;
        }
        if (!YG2.saves.achievementFlags[7])
        {
            Text text = Achives[7].transform.Find("+/Text").GetComponent<Text>();
            text.text = YG2.saves.ForAchivesMaterial[6].ToString();
        }
        if (!YG2.saves.achievementFlags[7] && YG2.saves.ForAchivesMaterial[6] >= 10)
        {
            voskl.SetActive(true);
            Image image = Achives[7].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(vosem);
            YG2.saves.achievementFlags[7] = true;
        }
        if (!YG2.saves.achievementFlags[8])
        {
            Text text = Achives[8].transform.Find("+/Text").GetComponent<Text>();
            text.text = YG2.saves.ForAchivesMaterial[7].ToString();
        }
        if (!YG2.saves.achievementFlags[8] && YG2.saves.ForAchivesMaterial[7] >= 10)
        {
            voskl.SetActive(true);
            Image image = Achives[8].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(devyat);
            YG2.saves.achievementFlags[8] = true;
        }

        if (!YG2.saves.achievementFlags[9] && GameManager.Instance.WeaponInventory[GameManager.Instance.Weapons[27]] >= 1)
        {
            voskl.SetActive(true);
            Image image = Achives[9].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(desyat);
            YG2.saves.achievementFlags[9] = true;
        }

        if (!YG2.saves.achievementFlags[10] && YG2.saves.lvlmasterstvo == 8 && YG2.saves.lvlkrasnorech == 8 && YG2.saves.lvlvinos == 8)
        {
            voskl.SetActive(true);
            Image image = Achives[10].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(odinnad);
            YG2.saves.achievementFlags[10] = true;
        }

        if (!YG2.saves.achievementFlags[11] && YG2.saves.lvlgorn == 3)
        {
            voskl.SetActive(true);
            Image image = Achives[11].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(dvennad);
            YG2.saves.achievementFlags[11] = true;
        }

        if (!YG2.saves.achievementFlags[12] && YG2.saves.lvlmeha == 3)
        {
            voskl.SetActive(true);
            Image image = Achives[12].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(trinad);
            YG2.saves.achievementFlags[12] = true;
        }

        if (!YG2.saves.achievementFlags[13] && SmeltingManager.Instance.CurrentTemperature >= 2497)
        {
            voskl.SetActive(true);
            Image image = Achives[13].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(chetirenad);
            YG2.saves.achievementFlags[13] = true;
        }
        if (!YG2.saves.achievementFlags[14])
        {
            Text text = Achives[14].transform.Find("+/Text").GetComponent<Text>();
            text.text = YG2.saves.schet.ToString();
        }
        if (!YG2.saves.achievementFlags[14] && YG2.saves.schet >= 100)
        {
            voskl.SetActive(true);
            Image image = Achives[14].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(pyatnad);
            YG2.saves.achievementFlags[14] = true;
        }
        if (!YG2.saves.achievementFlags[15])
        {
            Text text = Achives[15].transform.Find("+/Text").GetComponent<Text>();
            text.text = YG2.saves.multik.ToString();
        }
        if (!YG2.saves.achievementFlags[15] && YG2.saves.multik >= 20)
        {
            voskl.SetActive(true);
            Image image = Achives[15].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(shestnad);
            YG2.saves.achievementFlags[15] = true;
        }
        if (!YG2.saves.achievementFlags[16])
        {
            Text text = Achives[16].transform.Find("+/Text").GetComponent<Text>();
            text.text = YG2.saves.kr.ToString();
        }
        if (!YG2.saves.achievementFlags[16] && YG2.saves.kr >= 20)
        {
            voskl.SetActive(true);
            Image image = Achives[16].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(semnad);
            YG2.saves.achievementFlags[16] = true;
        }
        if (!YG2.saves.achievementFlags[17])
        {
            Text text = Achives[17].transform.Find("+/Text").GetComponent<Text>();
            text.text = YG2.saves.ba.ToString();
        }
        if (!YG2.saves.achievementFlags[17] && YG2.saves.ba >= 20)
        {
            voskl.SetActive(true);
            Image image = Achives[17].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(vosemnad);
            YG2.saves.achievementFlags[17] = true;
        }
        if (!YG2.saves.achievementFlags[18])
        {
            Text text = Achives[18].transform.Find("+/Text").GetComponent<Text>();
            text.text = YG2.saves.ava.ToString();
        }
        if (!YG2.saves.achievementFlags[18] && YG2.saves.ava >= 20)
        {
            voskl.SetActive(true);
            Image image = Achives[18].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(devyatnad);
            YG2.saves.achievementFlags[18] = true;
        }
        if (!YG2.saves.achievementFlags[19])
        {
            Text text = Achives[19].transform.Find("+/Text").GetComponent<Text>();
            text.text = YG2.saves.voi.ToString();
        }
        if (!YG2.saves.achievementFlags[19] && YG2.saves.voi >= 20)
        {
            voskl.SetActive(true);
            Image image = Achives[19].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(dvadnad);
            YG2.saves.achievementFlags[19] = true;
        }
        if (!YG2.saves.achievementFlags[20])
        {
            Text text = Achives[20].transform.Find("+/Text").GetComponent<Text>();
            text.text = YG2.saves.lor.ToString();
        }
        if (!YG2.saves.achievementFlags[20] && YG2.saves.lor >= 16)
        {
            voskl.SetActive(true);
            Image image = Achives[20].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(dvadodinnad);
            YG2.saves.achievementFlags[20] = true;
        }

        if (!YG2.saves.achievementFlags[21] && YG2.saves.IFinishGame)
        {
            voskl.SetActive(true);
            Image image = Achives[21].transform.Find("++").GetComponent<Image>();
            image.gameObject.SetActive(true);
            Button button = image.gameObject.AddComponent<Button>();
            button.onClick.AddListener(dvaddvanad);
            YG2.saves.achievementFlags[21] = true;
        }
    }

    public void odin()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        GameManager.Instance.MaterialInventory[GameManager.Instance.Materials[0]] += 10;
        SmeltingManager.Instance.nado = 1;
        Image iconImage = Achives[0].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image2 = Achives[0].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image image = Achives[0].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[0].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void dva()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        GameManager.Instance.OreInventory[GameManager.Instance.Ores[0]] += 10;
        SmeltingManager.Instance.nado = 1;
        Image image2 = Achives[1].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[1].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[1].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[1].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void tri()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        GameManager.Instance.MaterialInventory[GameManager.Instance.Materials[1]] += 5;
        SmeltingManager.Instance.nado = 1;
        Image image2 = Achives[2].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[2].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[2].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[2].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void chetire()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        GameManager.Instance.MaterialInventory[GameManager.Instance.Materials[2]] += 5;
        SmeltingManager.Instance.nado = 1;
        Image image2 = Achives[3].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[3].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[3].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[3].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void pyat()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        GameManager.Instance.MaterialInventory[GameManager.Instance.Materials[3]] += 5;
        SmeltingManager.Instance.nado = 1;
        Image image2 = Achives[4].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[4].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[4].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[4].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void shest()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        GameManager.Instance.MaterialInventory[GameManager.Instance.Materials[4]] += 5;
        SmeltingManager.Instance.nado = 1;
        Image image2 = Achives[5].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[5].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[5].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[5].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void sem()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        GameManager.Instance.MaterialInventory[GameManager.Instance.Materials[5]] += 5;
        SmeltingManager.Instance.nado = 1;
        Image image2 = Achives[6].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[6].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[6].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[6].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void vosem()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        GameManager.Instance.MaterialInventory[GameManager.Instance.Materials[6]] += 2;
        SmeltingManager.Instance.nado = 1;
        Image image2 = Achives[7].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[7].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[7].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[7].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void devyat()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        GameManager.Instance.MaterialInventory[GameManager.Instance.Materials[7]] += 2;
        SmeltingManager.Instance.nado = 1;
        Image image2 = Achives[8].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[8].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[8].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[8].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void desyat()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        Image image2 = Achives[9].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[9].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[9].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[9].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void odinnad()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        YG2.saves.money += 2500;
        Image image2 = Achives[10].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[10].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[10].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[10].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void dvennad()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        Image image2 = Achives[11].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[11].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[11].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[11].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void trinad()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        Image image2 = Achives[12].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[12].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[12].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[12].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void chetirenad()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        Image image2 = Achives[13].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[13].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[13].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[13].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void pyatnad()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        YG2.saves.money += 2500;
        Image image2 = Achives[14].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[14].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[14].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[14].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void shestnad()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        YG2.saves.money += 1000;
        Image image2 = Achives[15].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[15].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[15].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[15].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void semnad()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        YG2.saves.money += 875;
        Image image2 = Achives[16].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[16].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[16].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[16].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void vosemnad()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        YG2.saves.money += 875;
        Image image2 = Achives[17].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[17].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[17].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[17].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void devyatnad()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        YG2.saves.money += 1125;
        Image image2 = Achives[18].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[18].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[18].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[18].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void dvadnad()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        YG2.saves.money += 1500;
        Image image2 = Achives[19].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[19].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[19].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[19].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void dvadodinnad()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        YG2.saves.money += 2500;
        Image image2 = Achives[20].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[20].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[20].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[20].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public void dvaddvanad()
    {
        voskl.SetActive(false);
        ASSound.PlayOneShot(sounds[2]);
        Image image2 = Achives[21].transform.Find("++").GetComponent<Image>();
        image2.gameObject.SetActive(false);
        Image iconImage = Achives[21].transform.Find("RAM/Image").GetComponent<Image>();
        iconImage.gameObject.SetActive(true);
        Image image = Achives[21].transform.Find("+").GetComponent<Image>();
        image.gameObject.SetActive(false);
        Image image1 = Achives[21].transform.Find("Image").GetComponent<Image>();
        image1.gameObject.SetActive(false);
    }
    public GameObject Achivee;
    public AudioClip[] sounds;
    public AudioSource ASSound;
    public void exit()
    {
        ASSound.PlayOneShot(sounds[0]);
        Achivee.SetActive(false);
        SmeltingManager.Instance.Canvas.sortingOrder = 1;
    }
    public void GOGOGO()
    {
        ASSound.PlayOneShot(sounds[1]);
        Achivee.SetActive(true);
        SmeltingManager.Instance.Canvas.sortingOrder = 2;
    }
}
