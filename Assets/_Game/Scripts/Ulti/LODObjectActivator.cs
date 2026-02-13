using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class LODObjectActivator : Singleton<LODObjectActivator>
{

    [Header("Performance Settings")]
    [SerializeField] private float updateInterval = 0.3f;
    [SerializeField] private int maxUpdatePerFrame = 10;
    [SerializeField] private float defaultMaxDistance = 50f;

    private readonly List<LODObject> lodObjects = new();
    
    private Transform cameraTransform;
    private CancellationTokenSource cancellationToken;
    private Vector3 cameraPosition;
    private int currentIndex;

    private void Start()
    {
        cameraTransform = Camera.main?.transform;
        cancellationToken = new CancellationTokenSource();
        UpdateLoop(cancellationToken.Token).Forget();
    }

    public void Register(GameObject obj, float maxDistance = -1f)
    {
        if (obj == null) return;
        
        float distance = maxDistance > 0 ? maxDistance : defaultMaxDistance;
        
        // Kiểm tra đã tồn tại chưa
        foreach (var lod in lodObjects)
        {
            if (lod.gameObject == obj) return;
        }
        
        lodObjects.Add(new LODObject(obj, distance));
    }

    public void Unregister(GameObject obj)
    {
        for (int i = lodObjects.Count - 1; i >= 0; i--)
        {
            if (lodObjects[i].gameObject == obj)
            {
                // Đảm bảo object được bật lại trước khi xóa
                lodObjects[i].gameObject.SetActive(true);
                lodObjects.RemoveAt(i);
                return;
            }
        }
    }

    private async UniTaskVoid UpdateLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            await UniTask.Delay((int)(updateInterval * 1000), cancellationToken: token);
            
            if (cameraTransform == null || lodObjects.Count == 0) continue;

            cameraPosition = cameraTransform.position;
            ProcessObjects();
        }
    }

    private void ProcessObjects()
    {
        int processed = 0;
        int count = lodObjects.Count;
        
        for (int i = 0; i < count && processed < maxUpdatePerFrame; i++)
        {
            int index = (currentIndex + i) % count;
            var lodObj = lodObjects[index];
            
            if (lodObj.gameObject == null)
            {
                lodObjects.RemoveAt(index);
                count--;
                continue;
            }

            // Tính khoảng cách squared để tránh sqrt
            Vector3 pos = lodObj.transform.position;
            float sqrDistance = (cameraPosition - pos).sqrMagnitude;
            float maxDistSqr = lodObj.maxDistance * lodObj.maxDistance;
            
            bool shouldBeActive = sqrDistance <= maxDistSqr;
            
            if (lodObj.gameObject.activeSelf != shouldBeActive)
            {
                lodObj.gameObject.SetActive(shouldBeActive);
            }
            
            processed++;
        }
        
        currentIndex = (currentIndex + maxUpdatePerFrame) % count;
    }

    public int GetTotalCount() => lodObjects.Count;

    public int GetActiveCount()
    {
        int count = 0;
        foreach (var lod in lodObjects)
        {
            if (lod.gameObject != null && lod.gameObject.activeSelf)
                count++;
        }
        return count;
    }
    private void OnDestroy()
    {
        cancellationToken?.Cancel();
        cancellationToken?.Dispose();
        
        // Bật lại tất cả objects
        foreach (var lod in lodObjects)
        {
            if (lod.gameObject != null)
                lod.gameObject.SetActive(true);
        }
        lodObjects.Clear();
    }

    [System.Serializable]
    private class LODObject
    {
        public GameObject gameObject;
        public Transform transform;
        public float maxDistance;

        public LODObject(GameObject go, float distance)
        {
            gameObject = go;
            transform = go.transform;
            maxDistance = distance;
        }
    }
}
