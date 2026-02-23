using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[Serializable]
public class FollowConfig
{
    public Transform transform;
    public bool canDisableWhenFar;
    public float maxDistance;
    public bool isCurrentlyVisible = true;
    // Cache components để tránh GetComponent calls mỗi frame
    public Renderer[] renderers;
    public Collider[] colliders;
    public Image[] images;
    public TMP_Text[] texts;

    public FollowConfig(Transform tf, bool canDisable = false, float maxDist = 50f)
    {
        transform = tf;
        canDisableWhenFar = canDisable;
        maxDistance = maxDist;

        if (canDisable)
            CacheComponents();
    }

    public void CacheComponents()
    {
        if (transform == null) return;

        renderers = transform.GetComponentsInChildren<Renderer>(true);
        colliders = transform.GetComponentsInChildren<Collider>(true);
        images    = transform.GetComponentsInChildren<Image>(true);
        texts     = transform.GetComponentsInChildren<TMP_Text>(true);
    }

    public void SetVisible(bool visible)
    {
        if (!canDisableWhenFar || isCurrentlyVisible == visible) return;

        isCurrentlyVisible = visible;

        if (renderers != null)
        {
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i] != null)
                    renderers[i].enabled = visible;
        }

        if (colliders != null)
        {
            for (int i = 0; i < colliders.Length; i++)
                if (colliders[i] != null)
                    colliders[i].enabled = visible;
        }

        if (images != null)
        {
            for (int i = 0; i < images.Length; i++)
                if (images[i] != null)
                    images[i].enabled = visible;
        }

        if (texts != null)
        {
            for (int i = 0; i < texts.Length; i++)
                if (texts[i] != null)
                    texts[i].enabled = visible;
        }

#if UNITY_EDITOR
        //Debug.Log($"[FollowManager] {(visible ? "Show" : "Hide")} {transform?.name}");
#endif
    }
}

public class WorldCameraFollowManager : Singleton<WorldCameraFollowManager>
{
    [Header("Performance Settings")]
    [SerializeField] private float updateInterval = 0.05f;
    [SerializeField] private float cullingDistance = 100f;
    [SerializeField] private int maxUpdatePerFrame = 15;

    private readonly List<FollowConfig> followConfigs = new List<FollowConfig>();
    private Transform targetToLookAt;
    [SerializeField] private Camera mainCamera;
    private float lastUpdateTime;
    private int currentUpdateIndex;
    private Vector3 cameraPosition;

    private void Awake()
    {
        // mainCamera = Camera.main;
    }

    public void Register(Transform tf, bool canDisableWhenFar = true, float maxDistance = 50f)
    {
        if (tf == null) return;

        for (int i = 0; i < followConfigs.Count; i++)
        {
            if (followConfigs[i].transform == tf) return; // đã tồn tại
        }

        followConfigs.Add(new FollowConfig(tf, canDisableWhenFar, maxDistance));
    }

    public void Unregister(Transform tf)
    {
        for (int i = followConfigs.Count - 1; i >= 0; i--)
        {
            if (followConfigs[i].transform == tf)
            {
                var config = followConfigs[i];

                if (config.canDisableWhenFar && !config.isCurrentlyVisible)
                    config.SetVisible(true);

                followConfigs.RemoveAt(i);
                return;
            }
        }
    }

    public void SetCanDisableWhenFar(Transform tf, bool canDisable, float maxDistance = 50f)
    {
        for (int i = 0; i < followConfigs.Count; i++)
        {
            var config = followConfigs[i];
            if (config.transform == tf)
            {
                if (!config.canDisableWhenFar && canDisable)
                    config.CacheComponents();
                else if (config.canDisableWhenFar && !canDisable)
                    config.SetVisible(true);

                config.canDisableWhenFar = canDisable;
                config.maxDistance = maxDistance;
                return;
            }
        }
    }

    private void LateUpdate()
    {
        targetToLookAt = mainCamera?.transform;
        if (targetToLookAt == null || followConfigs.Count == 0) return;

        if (Time.time - lastUpdateTime < updateInterval) return;
        lastUpdateTime = Time.time;

        cameraPosition = targetToLookAt.position;
        int updatedThisFrame = 0;
        int startIndex = currentUpdateIndex;
        int configCount = followConfigs.Count;

        for (int i = 0; i < configCount && updatedThisFrame < maxUpdatePerFrame; i++)
        {
            int index = (startIndex + i) % configCount;
            var config = followConfigs[index];
            if (config.transform == null) continue;

            Vector3 pos = config.transform.position;
            float sqrDistance =
                (cameraPosition.x - pos.x) * (cameraPosition.x - pos.x) +
                (cameraPosition.y - pos.y) * (cameraPosition.y - pos.y) +
                (cameraPosition.z - pos.z) * (cameraPosition.z - pos.z);

            // Quản lý ẩn/hiện
            if (config.canDisableWhenFar)
            {
                float maxDistSqr = config.maxDistance * config.maxDistance;
                bool shouldBeVisible = sqrDistance <= maxDistSqr;

                if (config.isCurrentlyVisible != shouldBeVisible)
                    config.SetVisible(shouldBeVisible);

                if (!shouldBeVisible) continue; // Không quay khi đang ẩn
            }

            // Culling rotation
            if (sqrDistance > cullingDistance * cullingDistance) continue;

            // Quay theo camera
            // float dirX = cameraPosition.x - pos.x;
            // float dirZ = cameraPosition.z - pos.z;
            float dirX =pos.x -  cameraPosition.x;
            float dirZ =pos.z - cameraPosition.z ;

            if (dirX * dirX + dirZ * dirZ > 0.001f)
            {
                config.transform.rotation = Quaternion.LookRotation(new Vector3(dirX, 0, dirZ));
            }

            updatedThisFrame++;
        }

        currentUpdateIndex = (startIndex + maxUpdatePerFrame) % configCount;
    }

    public int GetRegisteredCount() => followConfigs.Count;

    public int GetVisibleCount()
    {
        int count = 0;
        for (int i = 0; i < followConfigs.Count; i++)
        {
            if (followConfigs[i].isCurrentlyVisible) count++;
        }
        return count;
    }

    private void OnDestroy()
    {
        for (int i = 0; i < followConfigs.Count; i++)
        {
            var config = followConfigs[i];
            if (config.canDisableWhenFar && !config.isCurrentlyVisible)
                config.SetVisible(true);
        }
        followConfigs.Clear();
    }

    [ContextMenu("Debug Info")]
    private void DebugInfo()
    {
        Debug.Log($"[FollowManager] Total: {GetRegisteredCount()}, Visible: {GetVisibleCount()}");
    }
}

// using System;
// using System.Collections.Generic;
// using UnityEngine;
//
// public class WorldCameraFollowManager : Singleton<WorldCameraFollowManager>
// {
//     private List<Transform> worldTransform = new List<Transform>();
//     private Transform targetToLookAt;
//     private Camera camera;
//
//     private void Awake()
//     {
//         camera = Camera.main;
//     }
//
//     public void Register(Transform tf)
//     {
//         if (!worldTransform.Contains(tf))
//             worldTransform.Add(tf);
//     }
//
//     public void Unregister(Transform tf)
//     {
//         worldTransform.Remove(tf);
//     }
//
//     public void SetTarget(Transform target)
//     {
//         targetToLookAt = target;
//     }
//
//     private void LateUpdate()
//     {
//         targetToLookAt = camera?.transform;
//         if (targetToLookAt == null) return;
//     
//         Vector3 lookTarget = targetToLookAt.position;
//         foreach (var tf in worldTransform)
//         {
//             if (tf == null) continue;
//
//             Vector3 direction = lookTarget - tf.position;
//             direction.y = 0;
//
//             if (direction.sqrMagnitude > 0.001f)
//                 tf.rotation = Quaternion.LookRotation(direction);
//         }
//     }
// }