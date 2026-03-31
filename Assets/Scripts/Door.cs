using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.U2D;

public class Door : MonoBehaviour
{
    public bool on;
    public Transform door;
    public int axis2Switch = -90;
    public int axis2Switch2 = -90;

    // Start is called before the first frame update
    void Start()
    {
        door.gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {

        if (on)
        {
            door.DORotate(new Vector3(0, 0, axis2Switch), 0.5f);
        }
        else
        {
            door.DORotate(new Vector3(0, 0, axis2Switch2), 0.5f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (on)
        {
            on = false;
        }
        else
        {
            on = true;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        on = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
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
