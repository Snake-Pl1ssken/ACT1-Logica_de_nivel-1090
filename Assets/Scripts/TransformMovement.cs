using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformMovement : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        transform.position = new Vector3(0, -2.25f, 0);
    }

    // Update is called once per frame
    void Update()
    {
        /*
        if(Input.GetKey(KeyCode.A))
        {
            transform.position = transform.position + new Vector3(-10, 0, 0) * Time.deltaTime;
        }
        else if(Input.GetKey(KeyCode.D))
        {
            transform.position = transform.position + new Vector3(10, 0, 0) * Time.deltaTime;
        }
        */

        if (Input.GetKey(KeyCode.A))
        {
            transform.position = transform.position - 10 * Vector3.right * Time.deltaTime;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            transform.position = transform.position + 10 * Vector3.right * Time.deltaTime;
        }

        // Limitar el movimiento

        if(transform.position.x < -5.5f)
        {
            transform.position = new Vector3(-5.5f, -2.25f, 0);
        }
        else if(transform.position.x > 5.5f)
        {
            transform.position = new Vector3(5.5f, -2.25f, 0);
        }
    }
}
