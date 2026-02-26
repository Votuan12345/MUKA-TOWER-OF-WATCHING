using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.AI;

public class Test : MonoBehaviour
{
    [Button("Set Time Scale to 0")]
    private void TestButton()
    {
        Time.timeScale = 0;
    }

    [Button("Set Time Scale to 1")]
    private void TestButton1()
    {
        Time.timeScale = 1;
    }
    
    [Button("Check NavLink")]
    private void CheckNavLink(NavMeshAgent agent)
    {
        Debug.Log(agent.isOnOffMeshLink);
    }
}
