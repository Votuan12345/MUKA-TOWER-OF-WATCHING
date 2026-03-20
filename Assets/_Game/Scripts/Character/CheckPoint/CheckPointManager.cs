using System;
using System.Collections.Generic;
using DG.Tweening;
using NHT;
using Sirenix.OdinInspector;
using UnityEngine;

public class CheckPointManager : Singleton<CheckPointManager>
{
    [Title("CheckPoint Settings")] [SerializeField, ChildGameObjectsOnly]
    private List<CheckPoint> _checkPoints = new List<CheckPoint>();

    [SerializeField] private NHTCharacterController _characterController;
    [SerializeField, ReadOnly] private int _currentCheckPointIndex = -1;
    public int CurrentIndex => _currentCheckPointIndex;
    public int TotalCheckPoints => _checkPoints.Count;
    public List<CheckPoint> CheckPoints => _checkPoints;
    
    [SerializeField] private GameObject vfxCheckPointPrefab;

    public void LoadSaveCheckPoint()
    {
        _currentCheckPointIndex = DataManager.Ins.GetCheckPoint();
        if (_currentCheckPointIndex == -1)
        {
            GameManager.Ins.SetCharacterDefaultPosition();
            return;
        }

        SetCharacterCurrentCheckPoint();
    }

    private void InitializeCheckPoints()
    {
        foreach (var checkPoint in _checkPoints)
        {
            checkPoint.InitCheckPoint(this);
        }
    }

    [Button("Snap All To Ground", ButtonSizes.Medium)]
    private void SnapAllCheckPointsToGround()
    {
        foreach (var cp in _checkPoints)
        {
            if (cp == null) continue;

            if (Physics.Raycast(cp.transform.position, Vector3.down, out RaycastHit hit, 100f))
            {
                cp.transform.position = hit.point + new Vector3(0, 0.01f, 0);
            }
        }

        Debug.Log($"Snapped {_checkPoints.Count} checkpoints to ground");
    }

    [Button("Get Child CheckPoints", ButtonSizes.Medium)]
    private void GetChildCheckPoints()
    {
        _checkPoints.Clear();
        _checkPoints.AddRange(GetComponentsInChildren<CheckPoint>());
        InitializeCheckPoints();
    }

    public void SetCharacterCurrentCheckPoint()
    {
        if (_currentCheckPointIndex >= _checkPoints.Count) _currentCheckPointIndex = 0;
        
        _characterController.SetCharacterPosition(_checkPoints[_currentCheckPointIndex].transform.position, true);
        NavMeshLinkCostRandomizer.Ins.RandomizeCosts();
    }

    public void SetCharacterNextCheckPoint()
    {
        int nextCheckPoint = _currentCheckPointIndex + 1;

        if (nextCheckPoint >= _checkPoints.Count) nextCheckPoint = _currentCheckPointIndex;
        if(_currentCheckPointIndex >= _checkPoints.Count) nextCheckPoint = 0;
        
        _characterController.SetCharacterPosition(_checkPoints[nextCheckPoint].transform.position, true);
        NavMeshLinkCostRandomizer.Ins.RandomizeCosts();
    }

    public void SetCurrentCheckPoint(CheckPoint checkPoint)
    {
        if (_checkPoints.Contains(checkPoint))
        {
            _currentCheckPointIndex = _checkPoints.IndexOf(checkPoint);
            DataManager.Ins.SetHighestCheckPoint(_currentCheckPointIndex);
            DOVirtual.DelayedCall(2, () =>
            {
                vfxCheckPointPrefab.SetActive(false);
                if (CustomManagerAds.Ins.IsInterCooldownOver())
                    UIManager.Ins.OpenUI<UICheckPoint>();
            });
        }
    }

    public void PlayVFXCheckPoint(CheckPoint checkPoint)
    {
        if (_checkPoints.Contains(checkPoint))
        {
            AudioManager.Ins.PlaySFX("Pop");
            vfxCheckPointPrefab.SetActive(true);
            _currentCheckPointIndex = _checkPoints.IndexOf(checkPoint);
            vfxCheckPointPrefab.transform.position = checkPoint.transform.position;
        }
    }

    [Button("Reset To Checkpoint Below Character", ButtonSizes.Medium)]
    public void ResetToCheckpointBelowCharacter()
    {
        if (_characterController == null)
        {
            Debug.LogWarning("CharacterController is null");
            return;
        }

        float characterY = _characterController.transform.position.y;
        int targetIndex = -1;
        for (int i = 0; i <= _currentCheckPointIndex; i++)
        {
            if (_checkPoints[i].transform.position.y <= characterY)
            {
                targetIndex = i;
            }
        }

        if (targetIndex == -1)
        {
            _currentCheckPointIndex = -1;
            for (int i = 0; i < _checkPoints.Count; i++)
            {
                _checkPoints[i].Reset();
            }

            Debug.LogWarning("No checkpoint found below character");
            return;
        }

        for (int i = targetIndex + 1; i <= _currentCheckPointIndex; i++)
        {
            _checkPoints[i].Reset();
        }

        _currentCheckPointIndex = targetIndex;
        // SetCharacterCurrentCheckPoint();

        Debug.Log($"Reset to checkpoint {targetIndex} at Y={_checkPoints[targetIndex].transform.position.y}");
    }

    [Button("Set CheckPoints", ButtonSizes.Medium)]
    void SetTeleToCheckPoints(int index)
    {
        _currentCheckPointIndex = index;
        SetCharacterCurrentCheckPoint();
    }

    [Button("Find CheckPoint")]
    private void FindCheckPoint()
    {
        _checkPoints.Clear();

        CheckPoint[] cps = GetComponentsInChildren<CheckPoint>();
        _checkPoints.AddRange(cps);
    }

    [Button("Clear CheckPoints")]
    private void ClearCheckPoints()
    {
        _checkPoints.Clear();
    }
}