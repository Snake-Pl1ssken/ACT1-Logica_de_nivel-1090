using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TimerOnScreen : MonoBehaviour
{

    public int TimeToEnd = 0;
    [SerializeField] TextMeshProUGUI textoTiempo;
    [SerializeField] private float time;
    public bool OutOfTime;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    void TimerToShow()
    {
        time -= Time.deltaTime;
        TimeToEnd = Mathf.FloorToInt(time);

        textoTiempo.text = TimeToEnd.ToString("000");
    }

    // Update is called once per frame
    void Update()
    {
        TimerToShow();

        if (time <= 0)
        {
            OutOfTime = true;
        }
    }
}
