using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class Bonusi : MonoBehaviour
{
    public float duration = 120f; // Длительность таймера в секундах (2 минуты)
    private float moneyTimer;
    private float reputationTimer;
    private float cooldownTimer = 180f; // Общий кулдаун 3 минуты
    private float currentCooldown = 0f;
    public Text moneyTimerText; // Ссылка на текстовый элемент UI для отображения таймера денег
    public Text reputationTimerText; // Ссылка на текстовый элемент UI для отображения таймера репутации
    private bool isMoneyTimerRunning = false;
    private bool isReputationTimerRunning = false;

    public Text plusmoney;

    public GameObject boost;
    public GameObject imagemon;
    public GameObject imagerep;
    private string rewardID = "R-A-14897019-1";

    public Text text;
    void Start()
    {
        UpdateMoneyTimerText();
        UpdateReputationTimerText();
    }

    void Update()
    {
        if (isMoneyTimerRunning && moneyTimer > 0)
        {
            moneyTimer -= Time.deltaTime;
            UpdateMoneyTimerText();
        }

        if (isReputationTimerRunning && reputationTimer > 0)
        {
            reputationTimer -= Time.deltaTime;
            UpdateReputationTimerText();
        }

        if (currentCooldown > 0)
        {
            currentCooldown -= Time.deltaTime;
        }

        if (YG2.saves.lvlgorn == 0)
        {
            plusmoney.text = "+500";
        }
        else if (YG2.saves.lvlgorn == 1)
        {
            plusmoney.text = "+1000";
        }
        else
        {
            plusmoney.text = "+2000";
        }

        if (YG2.saves.lvlgorn == 0)
        {
            text.text = "+3";
        }
        else if (YG2.saves.lvlgorn == 1)
        {
            text.text = "+6";
        }
        else if (YG2.saves.lvlgorn == 2)
        {
            text.text = "+10";
        }
        else
        {
            text.text = "+15";
        }
    }

    private bool CheckCooldown()
    {
        if (currentCooldown > 0)
        {
            if (YG2.envir.language == "ru")
            {
                SmeltingManager.Instance.GoConsole("Вы пока не можете получить бонусы за рекламу!");
            }
            else if (YG2.envir.language == "en")
            {
                SmeltingManager.Instance.GoConsole("You can't get advertising bonuses yet!");
            }
            return false;
        }
        currentCooldown = cooldownTimer;
        return true;
    }

    public void StartMoneyTimer()
    {
        if (!CheckCooldown()) return;

        YG2.RewardedAdvShow(rewardID, () =>
        {
            if (!isMoneyTimerRunning)
            {
                moneyTimer = duration;
                isMoneyTimerRunning = true;
                boost.SetActive(true);
                imagemon.SetActive(true);
                imagerep.SetActive(false);
                ClientManager.Instance.bafmoney = true; // Устанавливаем значение денег в true
                
                if (YG2.envir.language == "ru")
                {
                    SmeltingManager.Instance.GoConsole("Бонус увеличения стоимости X2 запущен");
                }
                else if (YG2.envir.language == "en")
                {
                    SmeltingManager.Instance.GoConsole("The X2 Value Increase Bonus has been launched");
                }
                UpdateMoneyTimerText();
                Invoke("RevertMoney", duration);
            }
        });
    }

    public void StartReputationTimer()
    {
        if (!CheckCooldown()) return;

        YG2.RewardedAdvShow(rewardID, () =>
        {
            if (!isReputationTimerRunning)
            {
                reputationTimer = duration;
                isReputationTimerRunning = true;
                boost.SetActive(true);
                imagemon.SetActive(false);
                imagerep.SetActive(true);
                ClientManager.Instance.bafrep = true; // Устанавливаем значение репутации в true
                if (YG2.envir.language == "ru")
                {
                    SmeltingManager.Instance.GoConsole("Бонус увеличения репутации X2 запущен");
                }
                else if (YG2.envir.language == "en")
                {
                    SmeltingManager.Instance.GoConsole("Reputation Boost Bonus X2 launched");
                }
                UpdateReputationTimerText();
                Invoke("RevertReputation", duration);
            }
        });
    }

    public void UpdateMoneyTimerText()
    {
        int minutes = Mathf.FloorToInt(moneyTimer / 60);
        int seconds = Mathf.FloorToInt(moneyTimer % 60);
        moneyTimerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void UpdateReputationTimerText()
    {
        int minutes = Mathf.FloorToInt(reputationTimer / 60);
        int seconds = Mathf.FloorToInt(reputationTimer % 60);
        reputationTimerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void RevertMoney()
    {
        boost.SetActive(false);
        ClientManager.Instance.bafmoney = false; // Возвращаем значение денег обратно
        
        if (YG2.envir.language == "ru")
        {
            SmeltingManager.Instance.GoConsole("Бонус увеличения стоимости X2 закончился");
        }
        else if (YG2.envir.language == "en")
        {
            SmeltingManager.Instance.GoConsole("The X2 value increase bonus is over");
        }
        isMoneyTimerRunning = false;
    }

    public void RevertReputation()
    {
        boost.SetActive(false);
        ClientManager.Instance.bafrep = false; // Возвращаем значение репутации обратно
        
        if (YG2.envir.language == "ru")
        {
            SmeltingManager.Instance.GoConsole("Бонус увеличения репутации X2 закончился");
        }
        else if (YG2.envir.language == "en")
        {
            SmeltingManager.Instance.GoConsole("The Reputation Boost bonus X2 is over");
        }
        isReputationTimerRunning = false;
    }

    public void plus()
    {
        if (!CheckCooldown()) return;

        YG2.RewardedAdvShow(rewardID, () =>
        {
            if (YG2.saves.lvlgorn == 0)
            {
                YG2.saves.money += 500;
            }
            else if (YG2.saves.lvlgorn == 1)
            {
                YG2.saves.money += 1000;
            }
            else
            {
                YG2.saves.money += 2000;
            }
        });
    }

    public void hochurudu()
    {
        if (!CheckCooldown()) return;

        YG2.RewardedAdvShow(rewardID, () =>
        {
            if (YG2.saves.lvlgorn == 0)
            {
                GameManager.Instance.OreInventory[GameManager.Instance.Ores[2]] += 3;
                GameManager.Instance.OreInventory[GameManager.Instance.Ores[3]] += 3;
                GameManager.Instance.OreInventory[GameManager.Instance.Ores[4]] += 3;
                SmeltingManager.Instance.nado = 1;
            }
            else if (YG2.saves.lvlgorn == 1)
            {
                GameManager.Instance.OreInventory[GameManager.Instance.Ores[2]] += 6;
                GameManager.Instance.OreInventory[GameManager.Instance.Ores[3]] += 6;
                GameManager.Instance.OreInventory[GameManager.Instance.Ores[4]] += 6;
                SmeltingManager.Instance.nado = 1;
            }
            else if (YG2.saves.lvlgorn == 2)
            {
                GameManager.Instance.OreInventory[GameManager.Instance.Ores[2]] += 10;
                GameManager.Instance.OreInventory[GameManager.Instance.Ores[3]] += 10;
                GameManager.Instance.OreInventory[GameManager.Instance.Ores[4]] += 10;
                SmeltingManager.Instance.nado = 1;
            }
            else
            {
                GameManager.Instance.OreInventory[GameManager.Instance.Ores[2]] += 15;
                GameManager.Instance.OreInventory[GameManager.Instance.Ores[3]] += 15;
                GameManager.Instance.OreInventory[GameManager.Instance.Ores[4]] += 15;
                SmeltingManager.Instance.nado = 1;
            }
        });
    }

    public void odin_vopros()
    {
        LvlUp.Instance.ASSound.PlayOneShot(LvlUp.Instance.sounds[1]);
        LvlUp.Instance.Help.SetActive(true);
        if (YG2.envir.language == "ru")
        {
            LvlUp.Instance.Glav.text = "Награда";
            LvlUp.Instance.Opisanie.text = "Вы сможете продавать оружия по двойной цене в течение двух минут.";
        }
        else if (YG2.envir.language == "en")
        {
            LvlUp.Instance.Glav.text = "Reward";
            LvlUp.Instance.Opisanie.text = "You will be able to sell weapons at double the price within two minutes.";
        }
    }
    public void dva_vopros()
    {
        LvlUp.Instance.ASSound.PlayOneShot(LvlUp.Instance.sounds[1]);
        LvlUp.Instance.Help.SetActive(true);
        if (YG2.envir.language == "ru")
        {
            LvlUp.Instance.Glav.text = "Награда";
            LvlUp.Instance.Opisanie.text = "Вы сможете получать двойную репутацию в течении двух минут.";
        }
        else if (YG2.envir.language == "en")
        {
            LvlUp.Instance.Glav.text = "Reward";
            LvlUp.Instance.Opisanie.text = "You can get a double reputation within two minutes.";
        }
    }
    public void tri_vopros()
    {
        LvlUp.Instance.ASSound.PlayOneShot(LvlUp.Instance.sounds[1]);
        LvlUp.Instance.Help.SetActive(true); 
        if (YG2.envir.language == "ru")
        {
            LvlUp.Instance.Glav.text = "Награда";
            LvlUp.Instance.Opisanie.text = "Вы получите указанное количество монет.";
        }
        else if (YG2.envir.language == "en")
        {
            LvlUp.Instance.Glav.text = "Reward";
            LvlUp.Instance.Opisanie.text = "You will receive the specified number of coins.";
        }
    }
    public void chetire_vopros()
    {
        LvlUp.Instance.ASSound.PlayOneShot(LvlUp.Instance.sounds[1]);
        LvlUp.Instance.Help.SetActive(true);
        if (YG2.envir.language == "ru")
        {
            LvlUp.Instance.Glav.text = "Награда";
            LvlUp.Instance.Opisanie.text = "Вы получите КАЖДУЮ руду(железную, оловянную и медную) в указанном количестве.";
        }
        else if (YG2.envir.language == "en")
        {
            LvlUp.Instance.Glav.text = "Reward";
            LvlUp.Instance.Opisanie.text = "You will receive EACH ore (iron, tin and copper) in the specified amount.";
        }
    }
}
