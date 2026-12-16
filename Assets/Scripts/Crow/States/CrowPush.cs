using UnityEngine;

namespace StatePattern
{
    public class CrowPush : ICrowState
    {
        private CrowController crowController;
        private CrowGrabController crowGrabController;

        private Rigidbody2D rb;
        private Transform transform;
        private Animator animator;

        private float pushSpeed;

        private GameObject target;

        public CrowPush(Transform _transform, Rigidbody2D _rb, Animator _animator, float _pushSpeed, CrowGrabController _crowGrabController)
        {
            transform = _transform;
            rb = _rb;
            animator = _animator;

            pushSpeed = _pushSpeed;

            crowGrabController = _crowGrabController;
        }

        public void EnterState(CrowController _crowController)
        {
            crowController = _crowController;

            target = crowGrabController.targetObject;
        }

        public void UpdateState()
        {
            if (crowController.grabValue <= 0)
            {
                crowController.WalkStateEnter();
            }
            transform.Translate(Vector2.right * crowController.moveValue.x * pushSpeed * Time.deltaTime);
            target.transform.Translate(Vector2.right * crowController.moveValue.x * pushSpeed * Time.deltaTime);
        }

        public void FixedUpdateState()
        {
            //rb.linearVelocityX = Mathf.Lerp(rb.linearVelocityX, crowController.moveValue.x * pushSpeed, 0.1f);
            
        }

        public void Collision(Collision2D collision)
        {
        }

    }

}
