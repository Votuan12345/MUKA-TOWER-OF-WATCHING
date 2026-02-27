using System.Collections.Generic;
using UnityEngine;
using Unity.AI.Navigation;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

public class NavMeshLinkCostRandomizer : Singleton<NavMeshLinkCostRandomizer>
{
    // Area type IDs - match your NavMesh area settings
    // private static readonly int[] TargetAreaTypes =
    // {
    //     UnityEngine.AI.NavMesh.GetAreaFromName("RightCurveJump"),
    //     UnityEngine.AI.NavMesh.GetAreaFromName("LeftCurveJump"),
    //     UnityEngine.AI.NavMesh.GetAreaFromName("MoveBackCurveJump"),
    //     UnityEngine.AI.NavMesh.GetAreaFromName("Ladder")
    // };

    [SerializeField] private List<NavMeshLink> links = new();

    [Header("Cost Range")]
    [SerializeField] private int minCost = -1;
    [SerializeField] private int maxCost = 5;

// #if UNITY_EDITOR
//     [Button("Find All Target Links"), GUIColor(0.4f, 0.8f, 1f)]
//     private void FindLinks()
//     {
//         links.Clear();
//         var all = FindObjectsByType<NavMeshLink>(FindObjectsSortMode.None);
//
//         foreach (var link in all)
//         {
//             foreach (var area in TargetAreaTypes)
//             {
//                 if (area >= 0 && link.area == area)
//                 {
//                     links.Add(link);
//                     break;
//                 }
//             }
//         }
//
//         Debug.Log($"[NavMeshLinkCost] Found {links.Count} links.");
//     }
//
//     [Button("Preview Random Costs"), GUIColor(0.4f, 1f, 0.6f)]
//     private void PreviewRandomize() => RandomizeCosts();
// #endif
    public void RandomizeCosts()
    {
        foreach (var link in links)
        {
            if (link == null) continue;
            link.costModifier = Random.Range(minCost, maxCost);
        }
    }

#if UNITY_EDITOR
    [Button("Find All Links")]
    private void FindLinks()
    {
        links.Clear();
        links.AddRange(GetComponentsInChildren<NavMeshLink>());
    }

    [Button("Find Links Jump")]
    private void FindLinksJump()
    {
        foreach (var link in links)
        {
            if(link.area == 2) Debug.Log(link.name);
        }
    }
    #endif
}
