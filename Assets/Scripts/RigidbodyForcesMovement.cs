using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigidoCuerpoMovimientoPorFuerzas : MonoBehaviour
{
    public Rigidbody2D rigid;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.A))
        {
            rigid.AddForce(new Vector2(-10,0));
        }
        else if (Input.GetKey(KeyCode.D))
        {
            rigid.AddForce(new Vector2(10, 0));
        }

        if (Input.GetKey(KeyCode.W))
        {
            rigid.AddForce(new Vector2(0, 10));
        }
        else if (Input.GetKey(KeyCode.S))
        {
            rigid.AddForce(new Vector2(0, -10));
        }
    }
}
