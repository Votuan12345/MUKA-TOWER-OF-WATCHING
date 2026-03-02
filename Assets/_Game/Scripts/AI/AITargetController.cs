using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using Sirenix.OdinInspector;
using UnityEngine;

public class AITargetController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] List<Target> targets = new List<Target>();
    [SerializeField] private Transform playerTransform;
    
    private float resetTimer = 20f;
    private float timer = 0f;
   
    public int CheckTargetIndex(Target target)
    {
        return targets.IndexOf(target);
    }

    public Target GetTargets(int index)
    {
        if (index > targets.Count - 1)
        {
            return null;
        }
        return targets[index];
    }

    // public void SetBotInRandomTarget(GameObject bot)
    // {
    //     var botCharacterIdentity = bot.GetComponent<ICharacterIdentity>();
    //     int random = Random.Range(0, 4);
    //
    //     if (random < 2)
    //     {
    //         Target closestTarget = GetClosestTarget(player.transform);
    //         if (closestTarget != null)
    //         {
    //             botCharacterIdentity.SetCharacterPosition(closestTarget.transform.position, true);
    //         }
    //     }
    //     else
    //     {
    //         Vector3 randomOffset = GetRandomOffset(2f);
    //         Vector3 targetPosition = player.transform.position + randomOffset;
    //
    //         botCharacterIdentity.SetCharacterPosition(targetPosition, true);
    //     }
    // }
    
    // call in AI
    // fix bug: add parameter AIEntity to get current index target
    public void SetBotInRandomTarget(GameObject bot)
    {
        var botCharacterIdentity = bot.GetComponent<ICharacterIdentity>();
        AIEntity aiEntity = bot.GetComponent<AIEntity>();
        
        if (botCharacterIdentity == null || aiEntity == null) return;

        int randomCase;

        if (GameManager.Ins.GameState == GameState.SquidGame)
        {
            randomCase = Random.Range(0, 2) == 0 ? 0 : 2;
        }
        else
        {
            //randomCase = Random.Range(0, 3);
            // fix bug
            randomCase = 2;
        }
        
        //Debug.Log(randomCase);
        
        switch (randomCase)
        {
            case 0:
                Target weightedTarget = GetWeightedRandomTarget(player.transform);
                if (weightedTarget != null)
                {
                    botCharacterIdentity.SetCharacterPosition(weightedTarget.transform.position, true);
                }
                break;
            
            // random position near player
            case 1:
                Vector3 nearPlayerOffset = GetRandomOffset(3f);
                Vector3 nearPlayerPos = player.position + nearPlayerOffset;
                botCharacterIdentity.SetCharacterPosition(nearPlayerPos, true);
                break;
            
            case 2:
                Target randomTarget = GetRandomTarget(aiEntity);
                if (randomTarget != null)
                {
                    botCharacterIdentity.SetCharacterPosition(randomTarget.Nodes[0].transform.position, true);
                }
                break;
        }
        
        aiEntity.AnimationManager.ShowTeleEffect(true);
    }
    private Target GetRandomTarget(AIEntity aiEntity)
    {
        if (targets == null || targets.Count == 0) return null;

        float min = float.MaxValue;
        Target targetSpawn = null;
        
        foreach(var target in targets)
        {
            float disSqrt = (target.Nodes[0].transform.position - player.position).sqrMagnitude;

            if (disSqrt < min)
            {
                min = disSqrt;
                targetSpawn = target;
            }
        }
        
        int index = targets.IndexOf(targetSpawn);

        float randomTarget = UnityEngine.Random.Range(0f, 1f);

        if (randomTarget <= 0.3f)
        {
            index--;
            if(index < 0) index = 0;
        }
        else if (randomTarget <= 0.6f)
        {
            index++;
        }
        
        if (index == targets.Count - 1) index = targets.Count - 2;
        aiEntity.CurrentIndexTarget = index + 1;
        
        //int randomIndex = Random.Range(0, targets.Count);
        
        // fix bug:
        //int randomIndex = Random.Range(0, aiEntity.CurrentIndexTarget);
        //int random = aiEntity.CurrentIndexTarget;
        //if(random == 0) return targets[0];
        
        //return targets[aiEntity.CurrentIndexTarget-1];
        return targets[index];
    }

    private Target GetWeightedRandomTarget(Transform playerTransform)
    {
        if (targets == null || targets.Count == 0) return null;

        List<float> weights = new List<float>();
        float totalWeight = 0f;

        foreach (var target in targets)
        {
            float distance = Vector3.Distance(playerTransform.position, target.transform.position);
            float weight = Mathf.Max(0.1f, distance);
            weights.Add(weight);
            totalWeight += weight;
        }

        float randomValue = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int i = 0; i < targets.Count; i++)
        {
            cumulative += weights[i];
            if (randomValue <= cumulative)
            {
                return targets[i];
            }
        }

        return targets[targets.Count - 1];
    }
    private Vector3 GetRandomOffset(float maxOffset)
    {
        float offsetX = Random.Range(-maxOffset, maxOffset);
        float offsetZ = Random.Range(-maxOffset, maxOffset);
        return new Vector3(offsetX, 0, offsetZ);
    }
    public Target GetClosestTarget(Transform playerTransform)
    {
        Target closestTarget = null;
        float shortestDistance = Mathf.Infinity;

        foreach (var target in targets)
        {
            float distance = Vector3.Distance(playerTransform.position, target.transform.position);
            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                closestTarget = target;
            }
        }

        return closestTarget;
    }

    public int GetTargetsCount()
    {
        return targets.Count;
    }
    
    [Button]
    private void GetTargets()
    {
        targets.Clear();
        foreach (Transform child in transform)
        {
            if (child.TryGetComponent(out Target target))
            {
                targets.Add(target);
                target.GetNodes();
            }
        }
    }
    
}
