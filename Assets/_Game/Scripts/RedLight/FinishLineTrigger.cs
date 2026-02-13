using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinishLineTrigger: MonoBehaviour
{
    [SerializeField] private RedLightGameManager gameManager;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameManager.PlayerReachedGoal();
            return;
        }
        // var botRunner = other.GetComponent<BotBehaviorTreeRunner>();
        // if (botRunner != null)
        // {
        //     botRunner.SetBotFinishGame(true);
        // }
    }
}