using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewBlade", menuName = "Blade")]
public class Blade : ScriptableObject,DataItem
{
    public string Name;
    public string Name_en;
    public MaterialData Material;
    public int Amount;
    public GameObject prefab;
    public GameObject Icon;
    public WeaponData Weapon;
    public int degrees;
    public Sprite Lava;
}

