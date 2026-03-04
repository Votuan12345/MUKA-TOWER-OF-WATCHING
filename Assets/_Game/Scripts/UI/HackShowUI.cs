using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HackShowUI : MonoBehaviour
{
    private bool isShow;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void Start()
    {
        button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        if (isShow)
        {
            UIManager.Ins.OpenUI<UIGamePlay>();
        }
        else
        {
            UIManager.Ins.CloseUI<UIGamePlay>();
        }

        isShow = !isShow;
    }
}
