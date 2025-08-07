using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FixBugSmelting : MonoBehaviour
{
    void OnEnable()
    {
        SmeltingManager.Instance.FiltersButton(SmeltingManager.Instance.CurrentFilter);
    }
}
