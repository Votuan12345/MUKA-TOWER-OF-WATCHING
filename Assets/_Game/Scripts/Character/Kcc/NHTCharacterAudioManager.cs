// ===== AUDIO SYSTEM =====

using UnityEngine;


namespace NHT
{

    public class NHTCharacterAudioManager : MonoBehaviour
    {
        [SerializeField] private CharacterAudioClips audioClips;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioSource footstepSource;
        private NHTCharacterController characterController;
        public void Initialize()
        {
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();

            if (footstepSource == null)
            {
                footstepSource = gameObject.AddComponent<AudioSource>();
                footstepSource.volume = 1f;
            }

            footstepSource.loop = true;
            footstepSource.clip = audioClips.footWalkStep;
        }
        

        public void PlayJumpSound()
        {
            PlaySound(audioClips.jumpSound);
        }
        public void PlayLandSound()
        {
            PlaySound(audioClips.landSound);
        }

        public void PlayerInvincibleSound()
        {
            PlaySound(audioClips.invincibleSound);
        }
        
        public void UpdateAudio(Vector3 velocity, bool isGrounded)
        {
            // Handle footsteps
            if (isGrounded && velocity.magnitude > 1f && (Time.timeScale == 1))
            {
                
                float speed = velocity.magnitude;
                if (speed < 4)
                {
                    footstepSource.clip = audioClips.footWalkStep;
                }
                else
                {
                    footstepSource.clip = audioClips.footRunstep;

                }

                if (!footstepSource.isPlaying)
                    footstepSource.Play();
            }
            else if (footstepSource.isPlaying)
            {
                footstepSource.Pause();
            }
        }

        public void StopFootstepSound()
        {
            if (footstepSource.isPlaying)
            {
                footstepSource.Pause();
            }
        }
        private void PlaySound(AudioClip clip)
        {
            if (clip != null && audioSource != null)
                audioSource.PlayOneShot(clip);
        }

    }
    [System.Serializable]
    public class CharacterAudioClips
    {
        [Header("Movement Audio")] public AudioClip footRunstep;
        public AudioClip footWalkStep;
        [Header("Action Audio")] public AudioClip jumpSound;
        public AudioClip landSound;
        public AudioClip invincibleSound;
    }
}