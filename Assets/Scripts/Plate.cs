using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plate : MonoBehaviour
{
    public bool on;
    //public Collider2D collider; //mayb?
    public Transform plateOn;
    public Transform plateOff;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (on)
        {
            plateOn.gameObject.SetActive(true);
            plateOff.gameObject.SetActive(false);
        }
        else
        {
            plateOn.gameObject.SetActive(false);
            plateOff.gameObject.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //if (collision.gameObject.CompareTag("Player"))
        //{
        //    //on = true;
        //    if (on)
        //    {
        //        on = false;
        //    }
        //    else
        //    {
        //        on = true;
        //    }
        //}

        if (on)
        {
            on = false;
        }
        else
        {
            on = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        //if (collision.gameObject.CompareTag("Player"))
        //{
        //    //on = true;
        //    if (!on)
        //    {
        //        on = true;
        //    }
        //    else
        //    {
        //        on = false;
        //    }
        //}

        if (!on)
        {
            on = true;
        }
        else
        {
            on = false;
        }
    }
}
