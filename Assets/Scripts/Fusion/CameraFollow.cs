using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Singleton
    {
        get => _singleton;
        set
        {
            if (value == null)
                _singleton = null;
            else if (_singleton == null)
                _singleton = value;
            else if(_singleton != value)
            {
                Destroy(value);
            }
        }
    }
    private static CameraFollow _singleton;
    public bool isFPS = true;
    private Transform _target;

    private void Awake()
    {
        Singleton = this;
    }

    private void OnDestroy()
    {
        if(Singleton == this)
            Singleton = null;
    }

    private void LateUpdate()
    {
        if (_target != null)
        {
            if(isFPS)
                transform.SetPositionAndRotation(_target.position, _target.rotation);
            else
                transform.SetPositionAndRotation(_target.position - _target.forward * 50 + Vector3.up * 20, Quaternion.Euler(_target.rotation.eulerAngles + Vector3.right * 30));
        }
    }

    public void SetTarget(Transform newTarget)
    {
        _target = newTarget;
    }
}
