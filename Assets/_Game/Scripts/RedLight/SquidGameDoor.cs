using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

public class SquidGameDoor : MonoBehaviour
{
    [SerializeField] private Transform door1;
    [SerializeField] private Transform door2;
    [SerializeField] private AudioSource doorSound;
    private Vector3 door1Pos;
    private Vector3 door2Pos;
    private bool isOpen = false;
    public bool IsOpen => isOpen;
    private void Start()
    {
        door1Pos = door1.localPosition;
        door2Pos = door2.localPosition;
    }
    [Button]
    public void OpenDoor()
    {
        door1.DOLocalMoveZ(5.21f, 2f);
        door2.DOLocalMoveZ(33f, 2f);
        doorSound.Play();
        isOpen = true;
    }
    [Button]
    public void CloseDoor()
    {
        door1.DOLocalMoveZ(11.96f, 2f);
        door2.DOLocalMoveZ(25.97f, 2f);
        doorSound.Play();
        isOpen = false;

    }
}
