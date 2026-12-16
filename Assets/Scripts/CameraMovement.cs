using TMPro;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Vector3 offset;
    [SerializeField] private float playerDamping;

    public Transform target;

    private Vector3 vel = Vector3.zero;
    public bool isFollowingPlayer;

    private Vector3 targetPos;
    private float damping;

    [SerializeField] private float targetZPos;

    private void Update()
    {
        if (isFollowingPlayer)
        {
            FollowPlayer();
        }
        else
        {
            GoToPos();
        }
    }

    private void FollowPlayer()
    {
        Vector3 targetPosition = target.position + offset;
        targetPosition.z = targetZPos;

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref vel, playerDamping);
    }

    private void GoToPos()
    {
        if (transform.position != targetPos)
        {
            transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref vel, damping);
        }
    }

    public void StartFollowingPlayer(Vector3 _offset, float _targetZPos)
    {
        isFollowingPlayer = true;
        offset = _offset;
        targetZPos = _targetZPos;
    }

    public void StartGoToPos(Vector3 _targetPos, float _damping)
    {

        isFollowingPlayer = false;
        targetPos = _targetPos;
        damping = _damping;
    }
}
