using UnityEngine;

namespace StatePattern
{
    public class Crow : ICrowState
    {
        private CrowController crowController;

        private Rigidbody2D rb;
        private Transform transform;
        private Animator animator;
        public Crow(Transform _transform, Rigidbody2D _rb, Animator _animator)
        {
            transform = _transform;
            rb = _rb;
            animator = _animator;
        }

        public void EnterState(CrowController _crowController)
        {
            crowController = _crowController;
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
