using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigidbodyVelocityMovement : MonoBehaviour
{
    public Rigidbody2D rigid;

    // Start is called before the first frame update
    void Start()
    {
        rigid.velocity = new Vector2(0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.A))
        {
            rigid.velocity = new Vector2(-10, 0);
        }
        else if(Input.GetKey(KeyCode.D))
        {
            rigid.velocity = new Vector2(10, 0);
        }        
        else if (Input.GetKey(KeyCode.W))
        {
            rigid.velocity = new Vector2(0, 10);
        }
        else if (Input.GetKey(KeyCode.S))
        {
            rigid.velocity = new Vector2(0, -10);
        }
        else
        {
            rigid.velocity = new Vector2(0, 0);

            // rigid.velocity = Vector2.zero;
        }

    }
}
