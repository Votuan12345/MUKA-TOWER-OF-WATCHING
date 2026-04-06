#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class EditData : MonoBehaviour
{
    private const string ISTUTATTACK = "ISTUTATACK";
    private const string ISTUTLUCKYBOX = "ISTUTLUCKYBOX";
    private const string CHECKPOINT = "CHECKPOINT";
    private const string PLAYER_HEALTH = "PLAYER_HEALTH";
    
    [Button("Load TutAttack Data")]
    public bool GetTutAttack()
    {
        return ES3.Load<bool>(ISTUTATTACK, false);
    }

    [Button("Set TutAttack Data")]
    public void SetTutAttack(bool value)
    {
        ES3.Save(ISTUTATTACK, value);
    }  

    [Button("Load TutLuckyBox Data")]
    public bool GetTutLuckyBox()
    {
        return ES3.Load<bool>(ISTUTLUCKYBOX, false);
    }
    
    [Button("Set TutLuckyBox Data")]
    public void SetTutLuckyBox(bool value)
    {
        ES3.Save(ISTUTLUCKYBOX, value);
    }
    
    [Button("Set CheckPoint Data")]
    public void SetHighestCheckPoint(int checkPoint)
    {
        var current = ES3.Load<int>(CHECKPOINT, -1);
        if(checkPoint > current)
            ES3.Save(CHECKPOINT, checkPoint);
    }
    
    [Button("Reset CheckPoint Data")]
    public void ResetCheckPoint()
    {
        ES3.Save(CHECKPOINT, -1);
    }
    
    [Button("Get CheckPoint Data")]
    public int GetCheckPoint()
    {
        return ES3.Load<int>(CHECKPOINT, -1);
    }
    
    [Button("Set Player Health Data")]
    public void AddPlayerHealth(int heath)
    {
        ES3.Save(PLAYER_HEALTH, heath);
    }
    
    [Button("Get Current Health Data")]
    public int GetCurrentHealth()
    {
        return ES3.Load(PLAYER_HEALTH, 0);
    }
}

#endif