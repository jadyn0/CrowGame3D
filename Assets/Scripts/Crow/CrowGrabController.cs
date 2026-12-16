using StatePattern;
using UnityEngine;
using UnityEngine.InputSystem;

public class CrowGrabController : MonoBehaviour
{
    [SerializeField] private float grabRayLength;
    [SerializeField] private LayerMask grabMask;
    public bool canGrab;
    public bool isGrabbing;
    [HideInInspector] public GameObject targetObject;

    private CrowController crowController;
    [HideInInspector] public InputAction grabAction;

    void Start()
    {
        crowController = gameObject.GetComponent<CrowController>();
        grabAction = InputSystem.actions.FindAction("Attack");
    }

    // Update is called once per frame
    void Update()
    {
        if (!isGrabbing)
        {
            GrabCheck();
        }
        else
        {

        }
    }

    private void GrabCheck()
    {
        Vector2 direction;
        if (transform.localScale.x < 0 || transform.localScale.y < 0)
        {
            direction = Vector2.left;
        }
        else
        {
            direction = Vector2.right;
        }
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, grabRayLength, grabMask);

        // If it hits something...
        if (hit)
        {
            targetObject = hit.transform.gameObject;
;
            canGrab = true;
        }

        else
        {
            targetObject = null;

            canGrab = false;
        }
    }
}
