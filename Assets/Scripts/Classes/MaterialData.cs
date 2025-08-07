using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewMaterial", menuName = "Material")]
public class MaterialData : ScriptableObject,DataItem
{
    public string Name;
    public string Name_en;
    public GameObject prefab;
    public Ore ore;
    public MaterialData material1;
    public MaterialData material2;
    public bool isAvaible;
}
