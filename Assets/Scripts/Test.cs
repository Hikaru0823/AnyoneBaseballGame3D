using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    void Start()
    {

    }

    void FixedUpdate()
    {
        transform.RotateAround(new Vector3(80, 0, 0), Vector3.up, 0.05f);
        transform.LookAt(new Vector3(80, 0, 0));
    }
}
