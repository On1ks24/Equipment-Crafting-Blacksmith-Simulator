using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "NewDetail", menuName = "Detail")]
public class Detail : ScriptableObject
{
    public string Name;
    public string Name_en;
    public GameObject prefab;
    public MaterialData material;
    public Ore ore;
    public int AmountMateial;
    public GameObject Icon;
    public Vector2 posi;
    public int degree;
}

