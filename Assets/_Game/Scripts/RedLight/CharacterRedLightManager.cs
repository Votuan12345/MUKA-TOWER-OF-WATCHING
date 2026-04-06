using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using NHT;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterRedLightManager : MonoBehaviour
{
    [SerializeField] private RedLightGameManager redLightGameManager;
    [SerializeField] private RedLightAudioManager redLightAudioManager;
    [SerializeField] private Transform headDoll;
    [SerializeField] private Transform blockWall;
    private Vector3 localRotate;

    [Header("PlayerReferences")] [SerializeField]
    private NHTCharacterController character;

    private ICharacterIdentity target;
    private float lastAudioTime = -Mathf.Infinity;

    private void OnValidate()
    {
        if (redLightGameManager == null)
        {
            if (TryGetComponent(out RedLightGameManager redLightGameManager))
            {
                this.redLightGameManager = redLightGameManager;
            }
            else Debug.Log("RedLightManager is null");
        }

        if (redLightAudioManager == null)
        {
            if (TryGetComponent(out RedLightAudioManager redLightAudioManager))
            {
                this.redLightAudioManager = redLightAudioManager;
            }
            else Debug.Log("redLightAudioManager is null");
        }

        if (character == null)
        {
            character = FindObjectOfType<NHTCharacterController>();
            if (character == null) Debug.Log("Character is null");
        }
    }


    private void OnEnable()
    {
        localRotate = headDoll.localEulerAngles;
        redLightGameManager.OnRedLight += HeadDollRotateFront;
        redLightGameManager.OnGreenLight += HeadDollRotateBack;
        redLightGameManager.OnGameTimeUpdate += CheckCharacter;
        redLightGameManager.OnGameStart += RemoveBlockWall;
        redLightGameManager.OnPreparationStart += AddBlockWall;
        target = character.GetComponent<ICharacterIdentity>();
    }

    private void CheckCharacter(float time)
    {
        if (redLightGameManager is null) return;
        if (redLightGameManager.isRedLight && redLightGameManager.isGameActive && !redLightGameManager.isGameOver)
        {
            if (character.IsKnocked || character.IsInvincible) return;
            
            if (character.Motor.Velocity.magnitude > 1 && !target.IsKnocked && target.CanAttack)
            {
                if (Time.time - lastAudioTime >= 2f)
                {
                    redLightAudioManager.PlayShootingSound();
                    target.TakeDamage(character.transform.forward, 10);
                    target.ShowBloodFX();

                    lastAudioTime = Time.time;
                    DOVirtual.DelayedCall(2, () =>
                    {
                        redLightGameManager.RestartGame();
                    });
                }
            }
        }
    }

    private void RemoveBlockWall()
    {
        blockWall.gameObject.SetActive(false);
    }

    private void AddBlockWall()
    {
        blockWall.gameObject.SetActive(true);
    }
    private void OnDisable()
    {
        redLightGameManager.OnRedLight -= HeadDollRotateFront;
        redLightGameManager.OnGreenLight -= HeadDollRotateBack;
        redLightGameManager.OnGameTimeUpdate -= CheckCharacter;
        redLightGameManager.OnGameStart -= RemoveBlockWall;
        redLightGameManager.OnPreparationStart -= AddBlockWall;

    }

    private void HeadDollRotateBack()
    {
        headDoll.DOLocalRotate(new Vector3(localRotate.x, localRotate.y, 180f), 0.3f).SetEase(Ease.OutSine);
    }

    private void HeadDollRotateFront()
    {
        headDoll.DOLocalRotate(localRotate, 0.3f).SetEase(Ease.OutSine);
    }
}