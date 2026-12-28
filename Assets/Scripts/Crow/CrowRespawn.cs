using UnityEngine;

public class CrowRespawn : MonoBehaviour
{
    public GameObject checkpoint;

    [SerializeField] Animator animator;

    public void Die()
    {
        animator.Play("CrowDie");
    }

    public void Respawn()
    {
        transform.position = checkpoint.transform.position;
    }
}
