using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

public class CharacterDeathCamera : Singleton<CharacterDeathCamera>
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Camera deathCamera;
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField] private int loopCount = 5;
    [SerializeField] private float moveToStartDuration = 0.5f;
    [SerializeField] private float zoomDuration = 0.3f;
    [SerializeField] private AudioSource audioSource;
    private Vector3 defaultPosition;
    private Sequence deathSequence;
    public bool isPlaying;
    private void Awake()
    {
        defaultPosition = deathCamera.transform.position;
    }

    [Button]
    public void OnCharacterDeath()
    {
        SetupCameraDeath(true);
        PlayAnimationDeath();
        GameManager.Ins.CharacterController.ResetLastStableHighestPosition();
        audioSource.Play();
    }

    [Button]
    public void OnCharacterRevived()
    {
        ResetCamera();
    }

    void PlayAnimationDeath()
    {
        deathSequence?.Kill();
        
        deathSequence = DOTween.Sequence();
        deathSequence.Append(deathCamera.transform.DOMove(startPoint.position, moveToStartDuration).SetEase(Ease.OutQuad))
            .Append(deathCamera.transform.DOMove(endPoint.position, zoomDuration).SetEase(Ease.InOutQuad).SetLoops(loopCount, LoopType.Yoyo))
            .OnComplete(() =>
            {
                ResetCamera();
                //
                GameManager.Ins.SetCharecterInvincible(2f);
            });
    }

    private void ResetCamera()
    {
        deathSequence?.Kill();
        deathCamera.transform.position = defaultPosition;
        SetupCameraDeath(false);
        audioSource.Stop();
    }

    private void SetupCameraDeath(bool value)
    {
        playerCamera.gameObject.SetActive(!value);
        deathCamera.gameObject.SetActive(value);
        if (value)
            UIManager.Ins.CloseUI<UIGamePlay>();
        else
            UIManager.Ins.OpenUI<UIGamePlay>();
        isPlaying = value;

    }

    private void OnDestroy()
    {
        deathSequence?.Kill();
    }
}