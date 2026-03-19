using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HackShowUI : MonoBehaviour
{
    private bool isShow;
    public List<GameObject> list = new List<GameObject>();

    public GameObject button;

    private void OnEnable()
    {
        button.SetActive(ManagerAds.ins.isMaketing);
    }
    public void OnClick()
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] != null)
            {
                list[i].SetActive(isShow);
            }
        }

        isShow = !isShow;
    }
}
