using UnityEngine;

namespace StatePattern
{
    public class CrowDie : ICrowState
    {
        private CrowController crowController;

        private Rigidbody2D rb;
        private Transform transform;
        private Animator animator;
        private CameraMovement cameraMovement;
        public CrowDie(Transform _transform, Rigidbody2D _rb, Animator _animator, CameraMovement _cameraMovement)
        {
            transform = _transform;
            rb = _rb;
            animator = _animator;
            cameraMovement = _cameraMovement;
        }

        public void EnterState(CrowController _crowController)
        {
            crowController = _crowController;
            animator.Play("CrowDie");
            cameraMovement.playerDead = true;
        }

        public void UpdateState()
        {

        }

        public void FixedUpdateState()
        {

        }

        public void Collision(Collision2D collision)
        {

        }
    }
}
