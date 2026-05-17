using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEditor.Progress;
using TMPro;

public class LevelManager : MonoBehaviour
{
    [Header("Plates")]
    public GameObject[] plates;
    [Space(15)]

    [Header("Doors")]
    public GameObject[] doors;
    [Space(15)]

    [Header("Switch")]
    public GameObject[] switches;
    [Space(15)]
    public int indexSwitch = 0;
    public int indexDoor = 0;
    public int indexItem = 0;

    [Header("Plates")]
    public GameObject[] Items;
    [Space(15)]


    [Header("Canvas And More")]
    public GameObject BG;
    public GameObject Succes;
    public GameObject SuccesButton;
    public GameObject OutOftime;
    public GameObject OutOftimeButton;    
    public GameObject ItemAmarrillo;
    public GameObject ItemAzul;
    public GameObject ClockHud;
    public GameObject Timer;

    // Start is called before the first frame update
    void Start()
    {
        while (indexSwitch < 6)
        {
            Debug.Log(indexSwitch);
            switches[indexSwitch].GetComponent<Switch>().on = false;
            indexSwitch++;
        }

        while (indexDoor < 9)
        {
            Debug.Log(indexDoor);
            doors[indexDoor].GetComponent<Door>().on = false;
            indexDoor++;
        }

        while (indexItem < 2)
        {
            Debug.Log(indexDoor);
            Items[indexItem].GetComponent<Item>().on = false;
            indexItem++;
        }
    }


    // Update is called once per frame
    void Update()
    {

        //TimerToShow();

        #region P1_Ocupado->B1_Abierta
        if (plates[0].GetComponent<Plate>().on == true)
        {
            doors[0].GetComponent<Door>().on = true;
        }
        else
        {
            doors[0].GetComponent<Door>().on = false;
        }
        #endregion

        #region S1_On->B2_Abierta
        if (switches[0].GetComponent<Switch>().on == true)
        {
            doors[1].GetComponent<Door>().on = true;
        }
        else
        {
            doors[1].GetComponent<Door>().on = false;
        }
        #endregion

        #region S2_On&&S3_on->B3_Abierta
        if (switches[1].GetComponent<Switch>().on == true && switches[2].GetComponent<Switch>().on == true)
        {
            doors[2].GetComponent<Door>().on = true;
        }
        else
        {
            doors[2].GetComponent<Door>().on = false;
        }
        #endregion

        #region P2_Ocupado->B4_Abierta
        if (plates[1].GetComponent<Plate>().on == true)
        {
            doors[3].GetComponent<Door>().on = true;
        }
        else
        {
            doors[3].GetComponent<Door>().on = false;
        }
        #endregion

        #region P3_Ocupado->B5_Abierta
        if (plates[2].GetComponent<Plate>().on == true)
        {
            doors[4].GetComponent<Door>().on = true;
        }
        else
        {
            doors[4].GetComponent<Door>().on = false;
        }
        #endregion

        #region S4_On->B7_Abierta
        if (switches[3].GetComponent<Switch>().on == true)
        {
            doors[6].GetComponent<Door>().on = true;
        }
        #endregion

        #region P3_Ocupado&&P4_Ocupado->B6_Abierta
        if (plates[2].GetComponent<Plate>().on == true && plates[3].GetComponent<Plate>().on == true)
        {
            doors[5].GetComponent<Door>().on = true;
        }
        else
        {
            doors[5].GetComponent<Door>().on = false;
        }
        #endregion

        #region P5_Ocupado->B8_Abierta
        if (plates[4].GetComponent<Plate>().on == true)
        {
            doors[7].GetComponent<Door>().on = true;
        }
        else
        {
            doors[7].GetComponent<Door>().on = false;
        }
        #endregion

        #region P6_Ocupado||P7_Ocupado||P8_Ocupado||P9_Ocupado->S5_Off&&S6_Off
        if (plates[5].GetComponent<Plate>().on == true || plates[6].GetComponent<Plate>().on == true || plates[7].GetComponent<Plate>().on == true || plates[8].GetComponent<Plate>().on == true)
        {
            switches[4].GetComponent<Switch>().on = false;
            switches[5].GetComponent<Switch>().on = false;
        }

        #endregion 

        #region S5_On&&S6_On->B9_Abierta
        if (switches[4].GetComponent<Switch>().on == true && switches[5].GetComponent<Switch>().on == true)
        {
            doors[8].GetComponent<Door>().on = true;
        }
        #endregion

        #region Apagar O Encender Items
        if (Items[0].GetComponent<Item>().on )
        {
            ItemAmarrillo.gameObject.SetActive(false);
        }


        if (Items[1].GetComponent<Item>().on)
        {
            ItemAzul.gameObject.SetActive(false);
        }
        #endregion


        #region Logica Succes y OutOfTime
        if (Items[0].GetComponent<Item>().on && Items[1].GetComponent<Item>().on)
        {
            Time.timeScale = 0f;

            BG.gameObject.SetActive(true);
            Succes.gameObject.SetActive(true);
            SuccesButton.gameObject.SetActive(true);
            
            ItemAmarrillo.gameObject.SetActive(false);
            ItemAzul.gameObject.SetActive(false);
            Timer.gameObject.SetActive(false);
            ClockHud.gameObject.SetActive(false);
        }


        if (Timer.GetComponent<TimerOnScreen>().OutOfTime)
        {
            Time.timeScale = 0f;
            BG.gameObject.SetActive(true);
            //Debug.Log("outOfTime");
            OutOftime.gameObject.SetActive(true);
            OutOftimeButton.gameObject.SetActive(true);

            ItemAmarrillo.gameObject.SetActive(false);
            ItemAzul.gameObject.SetActive(false);
            Timer.gameObject.SetActive(false);
            ClockHud.gameObject.SetActive(false);
        }
        #endregion
    }

    #region FuncionBotones
    public void SuccesButtonFunction()
    {
        BG.gameObject.SetActive(false);
        Succes.gameObject.SetActive(false);
        SuccesButton.gameObject.SetActive(false);
        SceneManager.LoadScene("MainMenu");
    }    
    
    public void OutOfTimeButtonFunction()
    {
        BG.gameObject.SetActive(false);
        OutOftime.gameObject.SetActive(false);
        OutOftimeButton.gameObject.SetActive(false);
        SceneManager.LoadScene("MainMenu");
    }
    #endregion
}
