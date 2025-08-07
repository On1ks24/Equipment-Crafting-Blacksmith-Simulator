using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Weapon")]
public class WeaponData : ScriptableObject
{
    public string Name;
    public string Name_en;
    public GameObject prefab;
    public GameObject Icon;
    public TypeWeapon Type;
    public int cost;
}