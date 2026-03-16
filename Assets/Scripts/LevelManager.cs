using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public RigidbodyForcesMovementRelative turtle;

    public Trigger trigger01;
    public Trigger trigger02;
    public Trigger trigger03;
    public Trigger trigger04;

    public Transform door01;
    public Transform door02;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(trigger01.presence || trigger02.presence)
        {
            door01.gameObject.SetActive(false);
        }
        else
        {
            door01.gameObject.SetActive(true);
        }

        if(trigger03.presence && trigger04.presence)
        {
            door02.gameObject.SetActive(false);
        }
        else
        {
            door02.gameObject.SetActive(true);
        }

    }
}
