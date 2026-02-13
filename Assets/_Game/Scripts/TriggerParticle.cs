using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using NHT;
using UnityEngine;

public class TriggerParticle : MonoBehaviour
{
    [SerializeField] private List<ParticleSystem> particles;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out NHTCharacterController nHTCharacterController))
        {
            
            foreach (var particle in particles)
            {
                particle.gameObject.SetActive(true);
            }

            AudioManager.Ins.PlayLoop("Firework");
            DOVirtual.DelayedCall(3, () =>
            {
                particles.ForEach(particle => particle.gameObject.SetActive(false));
                AudioManager.Ins.StopLoop("Firework");
            });
        }
    }
}
