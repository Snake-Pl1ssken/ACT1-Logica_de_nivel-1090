using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trigger : MonoBehaviour
{
    public bool presence;

    float timer;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer = timer - Time.deltaTime;

        if(timer < 0)
        {
            presence = false;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        presence = true;
        timer = 0.2f;
    }
}
