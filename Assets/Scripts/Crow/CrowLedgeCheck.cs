using StatePattern;
using UnityEngine;

public class CrowLedgeCheck : MonoBehaviour
{
    [SerializeField] private float radius;
    [SerializeField] private LayerMask climbableMask;
    [SerializeField] private CrowController crowController;

    [SerializeField] private bool ledgeCollider;
    void Update()
    {
        if (ledgeCollider)
        {
            crowController.ledgeDetected = Physics2D.OverlapCircle(transform.position, radius, climbableMask);
        }
        else
        {
            crowController.ledgeDetected = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            ledgeCollider = false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            ledgeCollider = true;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
