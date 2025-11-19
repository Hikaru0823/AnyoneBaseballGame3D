using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NCloneBall : NetworkBehaviour
{
    // Start is called before the first frame update
    public override void Spawned()
    {
        GetComponent<Rigidbody>().AddForce(Vector3.left * 70, ForceMode.Impulse);
    }

    // Update is called once per frame
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Catcher")
        {
            Runner.Despawn(this.GetComponent<NetworkObject>());
        }
    }
}
