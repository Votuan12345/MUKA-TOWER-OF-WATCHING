using UnityEngine;

public class ResetSquidTrigger: MonoBehaviour
{
    [SerializeField] private RedLightGameManager gameManager;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameManager.CloseGame();
            return;
        }
    }
}