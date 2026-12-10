using UnityEngine;

public class EctorrisDrilBossScript : MonoBehaviour
{
    [SerializeField] private PlayerController player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player.gameObject)
        {
        }
    }
}