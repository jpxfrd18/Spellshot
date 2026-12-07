using UnityEngine;

public class ReachTrigger : MonoBehaviour
{
    private bool reached = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!reached && other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            VictoryController.Instance.PlayerReached(gameObject.tag);
            reached = true;
        }
    }
}
