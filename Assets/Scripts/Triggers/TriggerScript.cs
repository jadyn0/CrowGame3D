using StatePattern;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
public class TriggerScript : MonoBehaviour
{
    [SerializeField] private string targetTag;
    private CrowController crowController;

    [SerializeField] private bool killCrow;
    [SerializeField] private bool pushObject;
    [SerializeField] private bool rotateObject;
    [SerializeField] private GameObject pushTarget;
    [SerializeField] private Vector3 pushForce;
    [SerializeField] private bool hasBeenTriggered;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag(targetTag))
        {
            crowController = col.GetComponent<CrowController>();
            if (killCrow) 
            {
                crowController.DieStateEnter();
            }
            if (pushObject && !hasBeenTriggered)
            {
                pushTarget.GetComponent<Rigidbody>().AddForce(pushForce, ForceMode.Impulse);
                hasBeenTriggered = true;
            }

            if (rotateObject && !hasBeenTriggered)
            {
                pushTarget.GetComponent<Rigidbody>().AddTorque(pushForce, ForceMode.Impulse);
                hasBeenTriggered = true;
            }
        }

    }
}
