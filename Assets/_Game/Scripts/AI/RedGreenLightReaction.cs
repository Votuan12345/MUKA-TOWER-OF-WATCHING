using System;
using NHT;
using UnityEngine;
using Random = UnityEngine.Random;

public class RedGreenLightReaction: MonoBehaviour
{
    [SerializeField] AIEntity aIEntity;
    private void OnValidate()
    {
        if(aIEntity == null)
            aIEntity = GetComponent<AIEntity>();
    }

    private void OnEnable()
    {
        ParkourGameManager.Ins.ChangeRedLight += CheckRedLight;
        ParkourGameManager.Ins.ChangeGreenLight += CheckGreenLight;
    }

    private void OnDisable()
    {
        ParkourGameManager.Ins.ChangeRedLight -= CheckRedLight;
        ParkourGameManager.Ins.ChangeGreenLight -= CheckGreenLight;
    }

    void CheckRedLight()
    {
        aIEntity.IsRedLight = true;
        if(aIEntity.IsKnocked || aIEntity.IsRecoveringFromKnockBack) return;
        
        float dead = Random.Range(0f, 0.5f);
        float randomValue = Random.Range(0f, 1f);
        
        if (randomValue < dead)
        {
            AudioManager.Ins.PlaySFX("Shooting3D");
            aIEntity.TakeDamage(Vector3.forward, 20f);
            
            //Debug.Log("Hit by red light! AI took damage.");
        }
        else
        {
            aIEntity.SetPauseCharacter(true);
            //Debug.Log("Stop by red light!");
        }
    }

    void CheckGreenLight()
    {
        aIEntity.SetPauseCharacter(false);
        aIEntity.IsRedLight = false;
    }
}