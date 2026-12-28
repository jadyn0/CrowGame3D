using StatePattern;
using UnityEngine;

public class FallingBlockHitbox : MonoBehaviour
{
    [SerializeField] private Transform target;
    private CrowController crowController;

    void Update()
    {
        transform.position = new Vector3 (transform.position.x, target.position.y, transform.position.z);
    }


    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            crowController = col.GetComponent<CrowController>();

            crowController.DieStateEnter();

        }

    }
}
