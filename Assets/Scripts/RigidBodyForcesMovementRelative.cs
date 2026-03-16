using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigidbodyForcesMovementRelative : MonoBehaviour
{
    public Rigidbody2D rigid;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            rigid.AddTorque(10);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            rigid.AddTorque(-10);
        }

        if (Input.GetKey(KeyCode.W))
        {
            rigid.AddForce(transform.up * 50);
        }

    }

}
