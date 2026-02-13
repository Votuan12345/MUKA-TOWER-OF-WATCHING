using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceWall : MonoBehaviour
{
    [Header("Ice Wall Settings")]
    [SerializeField] private List<GameObject> iceBlocks = new List<GameObject>();
    [SerializeField] private float spawnDelay = 0.1f;
    [SerializeField] private float despawnDelay = 0.1f;
    
    private bool isSpawning = false;
    private bool isDespawning = false;

    private void Start()
    {
        HideAllBlocks();
    }

    public void SetPositionAndRotation(Vector3 newPosition, Quaternion newRotation)
    {
        transform.position = newPosition;
        transform.rotation = newRotation;
    }
    
    public void SpawnWall()
    {
        if (isSpawning || isDespawning) return;
        
        StartCoroutine(SpawnSequence());
    }
    
    public void DespawnWall()
    {
        if (isSpawning || isDespawning) return;
        
        StartCoroutine(DespawnSequence());
    }

    private IEnumerator SpawnSequence()
    {
        isSpawning = true;

        // Spawn từ trên xuống (index 0 -> cuối)
        for (int i = 0; i < iceBlocks.Count; i++)
        {
            if (iceBlocks[i] != null)
            {
                iceBlocks[i].SetActive(true);
                yield return new WaitForSeconds(spawnDelay);
            }
        }

        isSpawning = false;
    }

    private IEnumerator DespawnSequence()
    {
        isDespawning = true;

        // Despawn từ dưới lên (index cuối -> 0)
        for (int i = iceBlocks.Count - 1; i >= 0; i--)
        {
            if (iceBlocks[i] != null)
            {
                iceBlocks[i].SetActive(false);
                yield return new WaitForSeconds(despawnDelay);
            }
        }

        isDespawning = false;
    }
    public void HideAllBlocks()
    {
        foreach (GameObject block in iceBlocks)
        {
            if (block != null)
            {
                block.SetActive(false);
            }
        }
    }
    
    public void SetBlocks(List<GameObject> newBlocks)
    {
        iceBlocks = new List<GameObject>(newBlocks);
    }
    public bool IsSpawning => isSpawning;
    public bool IsDespawning => isDespawning;
}