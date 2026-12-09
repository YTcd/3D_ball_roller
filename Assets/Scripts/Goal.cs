using UnityEngine;

public class Goal : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody == null || other.attachedRigidbody.GetComponent<Player>() == null)
            return;

        GameManager.Instance.CompleteLevel();
    }
}
