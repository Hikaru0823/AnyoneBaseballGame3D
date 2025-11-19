using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pitcher : MonoBehaviour
{
    [SerializeField] PitchManager manager;

    public void ThrewBall()
    {
        manager.ThrewBall();
    }
}
