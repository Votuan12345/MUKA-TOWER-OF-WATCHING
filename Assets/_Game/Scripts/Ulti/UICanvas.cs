using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UICanvas : MonoBehaviour
{
    public bool IsDestroyOnClose = false;
    protected RectTransform m_RectTransform;
    
    private void Start()
    {
        OnInit();
    }

    protected void OnInit()
    {
        m_RectTransform = GetComponent<RectTransform>();
        
    }
    
    public virtual void Setup()
    {
        UIManager.Ins.AddBackUI(this);
        UIManager.Ins.PushBackAction(this, BackKey);
    }

   
    public virtual void BackKey()
    {

    }
    
    public virtual void Open()
    {
        gameObject.SetActive(true);
    }

    public virtual void Preload()
    {
        gameObject.SetActive(false);
    }
    public virtual void CloseDirectly()
    {
        UIManager.Ins.RemoveBackUI(this);
        gameObject.SetActive(false);
        if (IsDestroyOnClose)
        {
            Destroy(gameObject);
        }
    }
  
    public virtual void Close(float delayTime)
    {
        Invoke(nameof(CloseDirectly), delayTime);
    }
    
}
