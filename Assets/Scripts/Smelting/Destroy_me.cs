using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destroy_me : MonoBehaviour
{
    public float i;
    private void Start()
    {
        StartCoroutine(Destroy());
    }

    IEnumerator Destroy()
    {
        while (true)
        {
            yield return new WaitForSeconds(i);
            Destroy(gameObject);
        }
    }
}
