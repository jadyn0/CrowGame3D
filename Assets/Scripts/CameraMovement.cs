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

    public bool playerDead, playerRespawning;

    [SerializeField] private float targetZPos;


    //death stuff
    [SerializeField] private float deathZoomDamp;
    [SerializeField] private Transform player;
    [SerializeField] private  Vector3 deathZoomOffset;


    private void Update()
    {
        if (playerDead)
        {
            ZoomIn();
        }
        else if (playerRespawning)
        {
            ZoomOut();
        }
        else if (isFollowingPlayer)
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

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref vel, damping);
    }

    private void GoToPos()
    {
        if (transform.position != targetPos)
        {
            transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref vel, damping);
        }
    }

    public void StartFollowingPlayer(Vector3 _offset, float _targetZPos, float _damping)
    {
        isFollowingPlayer = true;
        offset = _offset;
        targetZPos = _targetZPos;
        damping = _damping;
    }

    public void StartGoToPos(Vector3 _targetPos, float _damping)
    {

        isFollowingPlayer = false;
        targetPos = _targetPos;
        damping = _damping;
    }

    private void ZoomIn()
    {
        Vector3 targetPosition = player.position + deathZoomOffset;
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref vel, deathZoomDamp);
    }

    private void ZoomOut()
    {
        Vector3 targetPosition = target.position + offset;
        targetPosition.z = targetZPos;
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref vel, deathZoomDamp);
    }
    public void tpToPlayer(Vector3 prevPlayerPos, Vector3 currentPlayerPos)
    {
        Vector3 posDifference = transform.position - prevPlayerPos;
        transform.position = currentPlayerPos + posDifference;
    }
}
