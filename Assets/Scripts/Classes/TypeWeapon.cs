using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewType", menuName = "TypeWeapon")]
public class TypeWeapon : ScriptableObject
{
    public List<Detail> Details;
}
