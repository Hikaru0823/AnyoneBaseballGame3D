using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NonDestroy : MonoBehaviour
{
    public static NonDestroy instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
