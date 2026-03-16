using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Switch : MonoBehaviour
{
    public bool on;
    //public Collider2D collider; //mayb?
    public Transform spriteOn;
    public Transform spriteOff;

    // Start is called before the first frame update
    void Start()
    {
        spriteOff.gameObject.SetActive(true);
        spriteOn.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (on)
        {
            spriteOn.gameObject.SetActive(true);
            spriteOff.gameObject.SetActive(false);
        }
        else
        {
            spriteOff.gameObject.SetActive(true);
            spriteOn.gameObject.SetActive(false);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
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
        //else
        //{
        //    on = false;
        //}

        if (on)
        {
            on = false;
        }
        else
        {
            on = true;
        }


        //if (on)
        //{
        //    on = false;
        //}
        //else
        //{
        //    on = true;
        //}
    }

    #region mayB

    //private void OnCollisionExit2D(Collision2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Player"))
    //    {
    //        //on = true;
    //        if (!on)
    //        {
    //            on = true;
    //        }
    //        else
    //        {
    //            on = false;
    //        }
    //    }
    //    else
    //    {
    //        on = true;
    //    }
    //}
    #endregion
}
