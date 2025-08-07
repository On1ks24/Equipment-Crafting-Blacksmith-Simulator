using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewClient", menuName = "Client")]
public class ClientData : ScriptableObject
{
    public int i = 0;
    public enum classing { }

    public string Name;
    public string Name_en;
    public List<string> phrases = new List<string>();
    public List<string> phrases_en = new List<string>();
    public Sprite prefab;
    public List<WeaponData> weapon1=new List<WeaponData>();
    public List<WeaponData> weapon2 = new List<WeaponData>();
    public List<WeaponData> weapon3 = new List<WeaponData>();
    public List<WeaponData> weapon4 = new List<WeaponData>();
    public List<List<WeaponData>> weapons;
    public bool isBandit;
    public void Initialize()
    {
        weapons = new List<List<WeaponData>> { weapon1, weapon2, weapon3, weapon4 };
    }
}
