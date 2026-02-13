using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RedLightUIManager : MonoBehaviour
{
    [SerializeField] TextMeshPro textMesh;
    private TextMeshProUGUI timeGamePlay;
    [SerializeField] private RedLightGameManager redLightGameManager;
    private Action onGreenLightAction;
    private Action onRedLightAction;
    private Action<float, float> onTimeLightAction;

    private void OnValidate()
    {
        if (redLightGameManager == null)
        {
            if (TryGetComponent(out RedLightGameManager redLightGameManager))
            {
                this.redLightGameManager = redLightGameManager;
            }
            else Debug.Log("RedLightManager is null");
        }

        if (textMesh == null)
        {
            textMesh = FindObjectOfType<TextMeshPro>();
            if (textMesh == null)
            {
                Debug.Log("TextMeshPro is null");
            }
        }
    }

    void OnEnable()
    {
        timeGamePlay = UIManager.Ins.GetUI<UIGamePlay>().timeText;
        timeGamePlay.color = textMesh.color;
        redLightGameManager.OnGameTimeUpdate += UpdateTimeText;
        onGreenLightAction = () => UIManager.Ins.GetUI<UIGamePlay>().SetRedGreenLight(false);
        onRedLightAction = () => UIManager.Ins.GetUI<UIGamePlay>().SetRedGreenLight(true);
        onTimeLightAction = (time, totalTime) => UIManager.Ins.GetUI<UIGamePlay>().UpdateFillRedLight(time, totalTime); 
        redLightGameManager.OnGreenLight += onGreenLightAction;
        redLightGameManager.OnRedLight += onRedLightAction;
        redLightGameManager.OnPreparationTimeUpdate += UpdateTimeText;
        redLightGameManager.OnLightTimeUpdate += onTimeLightAction;
    }

    void OnDisable()
    {
        timeGamePlay.gameObject.SetActive(false);
        redLightGameManager.OnGameTimeUpdate -= UpdateTimeText;
        redLightGameManager.OnGreenLight -= onGreenLightAction;
        redLightGameManager.OnRedLight -= onRedLightAction;
        redLightGameManager.OnPreparationTimeUpdate -= UpdateTimeText;
        redLightGameManager.OnLightTimeUpdate -= onTimeLightAction;


    }

    private void UpdateTimeText(float time)
    {
        timeGamePlay.text = time.ToString("F0");
        textMesh.text = time.ToString("F0");
        // if (time == 0)
        // {
        //     timeGamePlay.text = "Time's up!";
        //     textMesh.text = "Time's up!";
        // }
    }
}