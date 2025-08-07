using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class Mexa : MonoBehaviour
{
    public SmeltingManager smeltingmanager;
    public Slider _Slider;
    public float Progress;
    public Transform Garmoshka;
    public RectTransform _Garmoshka;
    public Transform Info;
    public GameObject InfoPref;
    public Image FilledAmountImage; // Добавьте ссылку на изображение
    private int A;
    private float targetFillAmount; // Целевое значение fillAmount
    public Transform p;
    public Transform start;
    public Light i;
    private bool hasPlayedSoundForA1 = false;
    private bool hasPlayedSoundForA0 = false;
    int u = 0;
    public Canvas canvas;
    public GameObject smelting;
    private void Start()
    {
        StartCoroutine(TemperatureDown());
    }
    private void Update()
    {
        Progress = _Slider.value;
        Garmoshka.localPosition = new Vector2(-849, -260 - Progress * 100);
        _Garmoshka.sizeDelta = new Vector2(596, 660 - Progress * 350);

        if (Progress >= 1 && A == 0)
        {
            if (smeltingmanager.CurrentTemperature + smeltingmanager.CurrentTemperatureUP >= smeltingmanager.MaxTemp)
            {
                smeltingmanager.CurrentTemperature += smeltingmanager.MaxTemp - smeltingmanager.CurrentTemperature;
                if (YG2.envir.isDesktop)
                {
                    Instantiate(p, start);
                }
            }
            else
            {
                smeltingmanager.CurrentTemperature += smeltingmanager.CurrentTemperatureUP;
                if (YG2.envir.isDesktop)
                {
                    Instantiate(p, start);
                }
            }
            A = 1;
            
            GameObject uy= Instantiate(InfoPref, smelting.transform);
            Text text = uy.GetComponent<Text>();
            uy.tag = "Anim";
            text.text = "+"+smeltingmanager.CurrentTemperatureUP.ToString() + " C";


        }
        if (Progress <= 0)
        {
            A = 0;
        }
        if(A==1)
        {
            u = 1;
        }
        if(u>0)
        {
            if (A == 1 && !hasPlayedSoundForA1)
            {
                SmeltingManager.Instance.ASSound.PlayOneShot(SmeltingManager.Instance.sounds[3]);
                hasPlayedSoundForA1 = true;
                hasPlayedSoundForA0 = false; // Сбрасываем флаг для другого условия
            }
            else if (A == 0 && !hasPlayedSoundForA0)
            {
                hasPlayedSoundForA0 = true;
                hasPlayedSoundForA1 = false; // Сбрасываем флаг для другого условия
            }
        }
        if (smeltingmanager.CurrentTemperature <= 0)
        {
            smeltingmanager.CurrentTemperature = 1;
        }

        // Установите целевое значение fillAmount
        targetFillAmount = smeltingmanager.CurrentTemperature / 2500;

        // Плавно изменяйте fillAmount
        FilledAmountImage.fillAmount = Mathf.Lerp(FilledAmountImage.fillAmount, targetFillAmount, 3f * Time.deltaTime);
        i.intensity =Mathf.Lerp(i.intensity,(5*SmeltingManager.Instance.CurrentTemperature)/2500, 3f*Time.deltaTime);
    }
    public void FixedUpdate()
    {
    }
    IEnumerator TemperatureDown()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            smeltingmanager.CurrentTemperature -= 0.30f * smeltingmanager.CurrentTemperature / 10;
        }
    }
}
