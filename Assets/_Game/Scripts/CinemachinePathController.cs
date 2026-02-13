using System;
using UnityEngine;
using Cinemachine;
using Cysharp.Threading.Tasks;
using System.Threading;
using Sirenix.OdinInspector;

public class CinemachinePathController : MonoBehaviour
{
    [Title("Cinemachine Settings")]
    [SerializeField] private CinemachineVirtualCamera[] virtualCameras;
    [SerializeField] private float[] delayTimes;
    [SerializeField] private CinemachineBrain brain;
    [Title("Audio")]
    [SerializeField] private AudioSource audioSource;
    
    private CancellationTokenSource cts;

    // private void Start()
    // {
    //     StartMovement().Forget();
    // }

    [Button("Preview Camera Sequence")]
    public async UniTaskVoid StartMovement()
    {
        if (virtualCameras == null || virtualCameras.Length == 0) return;
        
        audioSource?.Play();
        
        cts?.Cancel();
        cts = new CancellationTokenSource();
        
        try
        {
            await SwitchCamerasAsync(cts.Token);
        }
        catch (OperationCanceledException) { }
    }
    
    private async UniTask SwitchCamerasAsync(CancellationToken token)
    {
        int length = virtualCameras.Length;
        
        for (int i = 0; i < length; i++)
        {
            SetActiveCamera(i);
            await UniTask.Delay((int)(delayTimes[i] * 1000), cancellationToken: token);
        }
        
        GameManager.Ins.OnStartSquidGame();
        gameObject.SetActive(false);
    }
    
    private void SetActiveCamera(int index)
    {
        int length = virtualCameras.Length;
        for (int i = 0; i < length; i++)
        {
            if (i == index)
            {
                virtualCameras[i].gameObject.SetActive(true);
                brain.m_DefaultBlend.m_Time = delayTimes[i];
                if (i == 1)
                {
                    brain.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.Linear;
                }
                else if (i == 0)
                {
                    brain.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.EaseIn;

                }
                else if(i==2)
                {
                    brain.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.EaseOut;
                }
                else
                {
                    brain.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.EaseInOut;
                }
            }
            else
            {
                virtualCameras[i].gameObject.SetActive(false);
            }
            
        }
    }
    
    private void OnDestroy()
    {
        cts?.Cancel();
        cts?.Dispose();
    }
}