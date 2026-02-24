using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    [SerializeField, ReadOnly] private bool _isReached;
    [SerializeField] private GameObject vfx;
    [SerializeField] private CheckPointManager checkPointManager;
    public bool IsReached => _isReached;
    private GameObject currentVfx;
    
    public void InitCheckPoint(CheckPointManager checkPointManager)
    {
        this.checkPointManager = checkPointManager;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (_isReached || !other.CompareTag("Player")) return;

        _isReached = true;
        if (checkPointManager != null)
        {
            // fix bug: check point
            if (checkPointManager.CurrentIndex < checkPointManager.CheckPoints.IndexOf(this))
            {
                checkPointManager.PlayVFXCheckPoint(this);
                checkPointManager.SetCurrentCheckPoint(this);
            }

        }
        SetVFXCheckPoint();
    }

    private void SetVFXCheckPoint()
    {
        if (currentVfx == null)
        {
            currentVfx = Instantiate(vfx, parent:transform);
        }
        else
        {
            currentVfx.gameObject.SetActive(true);
        }
    }

    public void UnActiveVFX()
    {
        if(currentVfx != null)
            currentVfx.gameObject.SetActive(false);
    }
    public void Reset()
    {
        _isReached = false;
        UnActiveVFX();
    }

}