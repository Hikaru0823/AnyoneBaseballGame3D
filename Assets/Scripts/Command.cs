using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KanKikuchi.AudioManager;

public class Command : MonoBehaviour
{
    bool isTimerOn = false;
    private bool isTyping;
    private float timer;
    private String pass;
    private String command;

    void Update()
    {
        if (isTimerOn)
        {
            timer -= Time.deltaTime;
            if (timer < 0)
            {
                isTyping = false;
                isTimerOn = false;
                command = "";
            }
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            timer = 1.0f;
                isTyping = true;
                isTimerOn = true;
                command = "w";
        }

        if (isTyping)
        {
            if (Input.GetKeyDown(KeyCode.A))
            { 
                if(command == "w")
                    command += "a"; 
                else if (command == "wacc")
                {
                    BGMManager.Instance.Play(BGMPath.WACCA);
                }
                else
                    command = "";
            }

            if (Input.GetKeyDown(KeyCode.C))
            {
                if (command == "wa")
                    command += "c";
                else if (command == "wac")
                    command += "c";
                else
                    command = "";
            }
        }
    }
}
