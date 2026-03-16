using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigidbodyImpulseMovement : MonoBehaviour
{
    public Rigidbody2D rigid;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            rigid.AddForce(new Vector2(-10, 0), ForceMode2D.Impulse);
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            rigid.AddForce(new Vector2(10, 0),ForceMode2D.Impulse);
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            rigid.AddForce(new Vector2(0, 10), ForceMode2D.Impulse);
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            rigid.AddForce(new Vector2(0, -10), ForceMode2D.Impulse);
        }
    }
}

