using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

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
}
