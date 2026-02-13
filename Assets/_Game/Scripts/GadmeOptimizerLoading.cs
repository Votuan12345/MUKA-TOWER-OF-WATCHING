using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Cysharp.Threading.Tasks;
using Gadsme;

public class GadmeOptimizerLoading : MonoBehaviour
{
    [SerializeField] private List<GameObject> adsObjects = new List<GameObject>();
    [SerializeField] private float interval = 0.5f;
    [SerializeField] private List<GadsmePlacement> placements = new List<GadsmePlacement>();
    
    private CancellationTokenSource cancellationTokenSource;

    private void Start() => LoadAdsAsync().Forget();

    private void OnDestroy() => cancellationTokenSource?.Cancel();

    private async UniTaskVoid LoadAdsAsync()
    {
        if (adsObjects.Count == 0) return;

        cancellationTokenSource = new CancellationTokenSource();
        
        try
        {
            foreach (var adsObject in adsObjects)
            {
                if (adsObject != null)
                {
                    adsObject.SetActive(true);
                    LODObjectActivator.Ins.Register(adsObject); // NO Unregister because i lazy
                    await UniTask.Delay((int)(interval * 1000), cancellationToken: cancellationTokenSource.Token);
                }
            }
        }
        catch (System.OperationCanceledException)
        {
            // Loading was cancelled, ignore
        }
    }

    [ContextMenu("Get Placements")]
    public void GetPlacements()
    {
        placements.Clear();
        var placementSet = new HashSet<GadsmePlacement>();

        foreach (var adsObject in adsObjects)
        {
            if (adsObject == null) continue;
            
            var foundPlacements = adsObject.GetComponentsInChildren<GadsmePlacement>(true);
            foreach (var placement in foundPlacements)
            {
                placementSet.Add(placement);
            }
        }

        placements.AddRange(placementSet);
    }

    [ContextMenu("Disable Ads")]
    public void DisableAds() => SetAdsClickInteraction(false);

    [ContextMenu("Enable Ads")]
    public void EnableAds() => SetAdsClickInteraction(true);

    [ContextMenu("Get Child GameObjects")]
    public void GetChildGameObjects()
    {
        adsObjects.Clear();
        for (int i = 0; i < transform.childCount; i++)
        {
            adsObjects.Add(transform.GetChild(i).gameObject);
        }
    }

    [ContextMenu("Destroy All Ads")]
    public void DestroyAllAds()
    {
        cancellationTokenSource?.Cancel();
        
        placements.Clear();
        
        for (int i = adsObjects.Count - 1; i >= 0; i--)
        {
            if (adsObjects[i] != null)
            {
#if UNITY_EDITOR
                DestroyImmediate(adsObjects[i]);
#else
                Destroy(adsObjects[i]);
#endif
            }
        }
        
        adsObjects.Clear();
    }

    [ContextMenu("Set Parent to This")]
    public void SetParentToThis()
    {
        foreach (var adsObject in adsObjects)
        {
            if (adsObject != null)
            {
                adsObject.transform.SetParent(transform);
            }
        }
    }

    private void SetAdsClickInteraction(bool enabled)
    {
        foreach (var placement in placements)
        {
            if (placement != null)
            {
                placement.clickInteraction = enabled;
            }
        }
    }
}