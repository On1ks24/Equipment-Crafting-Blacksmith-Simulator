using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewOre", menuName = "Ore")]
public class Ore : ScriptableObject
    //сюда входят и дерево и уголь
{
    public string Name;
    public string Name_en;
    public GameObject prefab;
    public int cost;
    public bool isAvaible;
}
