using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using YG;
using Slider = UnityEngine.UI.Slider;

public class Setting : MonoBehaviour
{
    public AudioSource[] AS;
    public Slider[] slider;
    public GameObject Setting1;
    public AudioClip[] sounds;
    public Canvas canvas;
    private void Start()
    {
        Application.targetFrameRate = 90;
        slider[0].value = YG.YG2.saves.slider1;
        slider[1].value = YG.YG2.saves.slider2;
        foreach (Slider slider in slider)
        {
            slider.onValueChanged.AddListener(OnSliderValueChanged);
        }
    }
    private void Update()
    {
        AS[0].volume = slider[0].value / 20;
        AS[1].volume = slider[1].value / 20;
        YG2.saves.slider1 = slider[0].value;
        YG2.saves.slider2 = slider[1].value;
    }

    public void GoSetting()
    {
        AS[1].PlayOneShot(sounds[1]);
        Setting1.SetActive(true);
        canvas.sortingOrder = 2;
    }

    public void exit()
    {
        AS[1].PlayOneShot(sounds[0]);
        Setting1.SetActive(false);
        canvas.sortingOrder = 1;
    }
    void OnSliderValueChanged(float value)
    {
        AS[1].PlayOneShot(sounds[1]);
    }
    public GameObject blackblock;
    public GameObject schet;
    public void No()
    {
        blackblock.SetActive(false);
    }
    public IEnumerator Yes()
    {
        YG2.saves.slider1 = 1;
        YG2.saves.slider2 = 5;
        YG2.saves.currentday = 1;
        YG2.saves.Reputation=0;
        YG2.saves.money=0;
        YG2.saves.energy = 20;
        YG2.saves.lvlmeha=0;
        YG2.saves.lvlgorn=0;
        YG2.saves.lvlvinos=0;
        YG2.saves.lvlkrasnorech=0;
        YG2.saves.lvlmasterstvo = 0;
        YG2.saves.IWantReview = false;
        YG2.saves.IFinishEducation= false;
        YG2.saves.IFinishEducationMultizakaziki= false;
        YG2.saves.IFinishEducationProkachka=false;
        YG2.saves.IFinishGame=false;
        YG2.saves.avan = 0;
        YG2.saves.band=0;
        YG2.saves.krest=0;
        YG2.saves.voin=0;
        YG2.saves.kommand=0;
        YG2.saves.krest1 = new int[7];
        YG2.saves.band1 = new int[10];
        YG2.saves.avan1 = new int[14];
        YG2.saves.voi1 = new int[14];
        YG2.saves.komand1 = new int[4];
        YG2.saves.achievementFlags = new bool[22];
        YG2.saves.Oreo = new int[7];
        YG2.saves.Weaponi = new int[56];
        YG2.saves.Metali = new int[8];
        YG2.saves.Bladi = new int[56];
        YG2.saves.forreview=0;
        YG2.saves.lastCheckedValue = -1;
        int r = 0;
        foreach (Ore ore in GameManager.Instance.Ores)
        {
            GameManager.Instance.OreInventory[ore] = YG2.saves.Oreo[r];
            r++;
        }
        int r1 = 0;
        foreach (MaterialData m in GameManager.Instance.Materials)
        {
            GameManager.Instance.MaterialInventory[m] = YG2.saves.Metali[r1];
            r1++;
        }
        int r2 = 0;
        foreach (WeaponData weapon in GameManager.Instance.Weapons)
        {
            GameManager.Instance.WeaponInventory[weapon] = YG2.saves.Weaponi[r2];
            r2++;
        }
        int r3 = 0;
        foreach (Blade b in GameManager.Instance.Blades)
        {
            GameManager.Instance.BladeInventory[b] = YG2.saves.Bladi[r3];
            r3++;
        }
        int s1 = 0;
        foreach (ClientData w in ClientManager.Instance.clientPrefabsBand)
        {
            w.Initialize();
            w.i = YG2.saves.band1[s1];
            s1++;
        }
        int s2 = 0;
        foreach (ClientData w in ClientManager.Instance.clientPrefabsVoin)
        {
            w.Initialize();
            w.i = YG2.saves.voi1[s2];
            s2++;
        }
        int s3 = 0;
        foreach (ClientData w in ClientManager.Instance.clientPrefabsAvan)
        {
            w.Initialize();
            w.i = YG2.saves.avan1[s3];
            s3++;
        }
        int s4 = 0;
        foreach (ClientData w in ClientManager.Instance.clientPrefabsKommand)
        {
            w.Initialize();
            w.i = YG2.saves.komand1[s4];
            s4++;
        }
        int s5 = 0;
        foreach (ClientData w in ClientManager.Instance.clientPrefabsKrest)
        {
            w.Initialize();
            w.i = YG2.saves.krest1[s5];
            s5++;
        }
        blackblock.SetActive(false);
        schet.SetActive(true);
        yield return new WaitForSeconds(5f);
        schet.SetActive(false);
        exit();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void yess()
    {
        StartCoroutine(Yes());
    }

    public void One()
    {
        YG2.saves.money += 1000;
    }
    public void Two()
    {
        YG2.saves.Reputation += 5;
    }
    public void Three()
    {
        foreach (Ore ore in GameManager.Instance.Ores)
        {
            GameManager.Instance.OreInventory[ore] += 100;
        }
        foreach (MaterialData mat in GameManager.Instance.Materials)
        {
            GameManager.Instance.MaterialInventory[mat] += 100;
        }
    }
    public void Four()
    {
        foreach (WeaponData ore in GameManager.Instance.Weapons)
        {
            GameManager.Instance.WeaponInventory[ore] += 1;
        }
        foreach (Blade mat in GameManager.Instance.Blades)
        {
            GameManager.Instance.BladeInventory[mat] += 1;
        }
    }
}


