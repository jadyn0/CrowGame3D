using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class CameraTrigger : MonoBehaviour
{
    //[SerializeField] private string targetTag;
    [SerializeField] private bool isStaticCamera;
    [SerializeField] private CameraMovement cameraMovement;
    [SerializeField] private GameObject target;
    [SerializeField] private float damping;

    [SerializeField] private Vector3 offset;
    [SerializeField] private float targetZPos;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            if (isStaticCamera)
            {
                cameraMovement.StartGoToPos(target.transform.position, damping); 
            }

            else
            {
                cameraMovement.StartFollowingPlayer(offset, targetZPos, damping);
            }
        }
    }
}
