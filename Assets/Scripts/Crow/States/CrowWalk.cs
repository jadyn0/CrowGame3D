using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StatePattern
{

    public class CrowWalk : ICrowState
    {
        private CrowController crowController;
        private CrowGrabController crowGrabController;

        private Rigidbody2D rb;
        private Transform transform;
        private Animator animator;

        public bool isShiftWalking;

        private float walkSpeed;
        private float shiftWalkSpeed;
        private float jumpForce;

        private float gravityScale;

        private Vector2 posLastFrame;




        public CrowWalk(Transform _transform, Rigidbody2D _rb, Animator _animator, float _walkSpeed, float _shiftWalkSpeed, float _jumpForce, float _gravityScale, CrowGrabController _crowGrabController)
        {
            transform = _transform;
            rb = _rb;
            animator = _animator;

            walkSpeed = _walkSpeed;
            shiftWalkSpeed = _shiftWalkSpeed;
            jumpForce = _jumpForce;

            gravityScale = _gravityScale;

            crowGrabController = _crowGrabController;
        }

        public void EnterState(CrowController _crowController)
        {
            crowController = _crowController;
            

            animator.SetTrigger("hasLanded");

            //return rotation to normal
            transform.eulerAngles = new Vector3(0, 0, 0);

            //no wings gravity
            rb.gravityScale = gravityScale;

            //turn trail off
            crowController.SetTrail(false);
        }

        public void UpdateState()
        {

            //if mouse clicked
            if (crowController.grabValue > 0)
            {
                //if there is something in front & mouse is clicked enter push state
                if (crowGrabController.canGrab == true)
                {
                    crowController.PushStateEnter();
                }

                //check if there is a ledge when clicked
                else if (crowController.ledgeDetected)
                {
                    crowController.HangStateEnter();
                }

            }

            //check if there is a ledge when clicked

            //jump when space is pressed
            if (crowController.jumpAction.triggered && crowController.jumpAction.ReadValue<float>() > 0f && crowController.IsGrounded(crowController.groundedRayCastLength))
            {
                Jump();
            }
            
            Flip();
            
            //fly when space is pressed in the air
            if (crowController.jumpAction.triggered && crowController.jumpAction.ReadValue<float>() > 0f && !crowController.IsGrounded(crowController.groundedRayCastLength) && crowController.canFly)
            {
                crowController.FlyStateEnter();
            }

            
        }

        public void FixedUpdateState()
        {

            //move player slow if shifting

            if (crowController.sprintValue != 0)
            {
                rb.linearVelocityX = Mathf.Lerp(rb.linearVelocityX, crowController.moveValue.x * shiftWalkSpeed, 0.1f);
                isShiftWalking = true;
            }

            //move player fast if walking
            else
            {
                rb.linearVelocityX = Mathf.Lerp(rb.linearVelocityX, crowController.moveValue.x * walkSpeed, 0.1f);
                isShiftWalking = false;
            }

            //check if player pos is moving
            if (Mathf.Round(transform.position.x * 100) != Mathf.Round(posLastFrame.x * 100))
            {
                animator.SetBool("isWalking", true);
            }
            else
            {
                animator.SetBool("isWalking", false);
            }

            posLastFrame = transform.position;

            //restore stamina
            if (crowController.stamina < crowController.maxStamina)
            {
                crowController.stamina += crowController.staminaDrain;
                crowController.updateStaminaBar();
            }
        }

        public void Jump()
        {
            rb.AddForceY(jumpForce, ForceMode2D.Impulse);

            animator.SetTrigger("jump");
        }

        public void Flip()
        {
            Vector3 localScale = transform.localScale;
            if (crowController.moveValue.x < 0f || crowController.moveValue.x > 0f)
            {
                if (Mathf.Round(crowController.moveValue.x) != localScale.x)
                {
                    if (crowController.IsGrounded(crowController.groundedRayCastLength))
                    {
                        animator.SetTrigger("turn");
                    }
                    
                    localScale.x *= -1f;
                }

                transform.localScale = localScale;
            }
        }


        public void Collision(Collision2D collision)
        {
        }
    }
}