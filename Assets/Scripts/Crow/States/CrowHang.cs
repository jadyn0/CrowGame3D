using UnityEngine;

namespace StatePattern
{
    public class CrowHang : ICrowState
    {
        private CrowController crowController;

        private Rigidbody2D rb;
        private Transform transform;
        private Animator animator;

        private Vector2 climbOffset;
        private float climbTime;

        private bool isClimbing;

        public CrowHang(Transform _transform, Rigidbody2D _rb, Animator _animator, Vector2 _climbOffset, float _climbTime)
        {
            transform = _transform;
            rb = _rb;
            animator = _animator;

            climbOffset = _climbOffset;
            climbTime = _climbTime;

        }

        public void EnterState(CrowController _crowController)
        {
            crowController = _crowController;
            rb.gravityScale = 0;
            rb.linearVelocity = Vector2.zero;

            animator.SetBool("isHanging", true);
        }

        public void UpdateState()
        {
            if (crowController.grabValue <= 0 && !crowController.isClimbing)
            {
                animator.SetBool("isHanging", false);
                crowController.WalkStateEnter();
            }

            if (crowController.moveValue.y > 0 || crowController.jumpAction.triggered)
            {
                crowController.isClimbing = true;
                animator.SetBool("Climb", true);
            }
        }

        public void FixedUpdateState()
        {

        }

        public void Collision(Collision2D collision)
        {
        }

        
    }

}
