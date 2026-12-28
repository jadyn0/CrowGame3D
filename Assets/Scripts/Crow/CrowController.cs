using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace StatePattern
{
    public class CrowController : MonoBehaviour
    {
        [HideInInspector] public CrowFly crowFly;
        [HideInInspector] public CrowWalk crowWalk;
        [HideInInspector] public CrowPush crowPush;
        [HideInInspector] public CrowHang crowHang;
        [HideInInspector] public CrowDie crowDie;

        private ICrowState currentState;

        [HideInInspector] public Animator animator;
        [HideInInspector] public Rigidbody2D rb;
        [SerializeField] private CameraMovement cameraMovement;

        [HideInInspector] public InputAction moveAction, jumpAction, sprintAction, grabAction;
        [HideInInspector] public Vector2 moveValue;
        [HideInInspector] public float jumpValue;
        [HideInInspector] public float sprintValue;
        [HideInInspector] public float grabValue;

        public bool canFly;
        [SerializeField] private float glideSpeed = 1f;
        [SerializeField] private float crawlFlySpeed = 10f;
        [SerializeField] private float minGlideSpeed, maxGlideSpeed;

        [SerializeField] private float glideDamp = 0.15f;
        [SerializeField] private float rotationDamp = 0.15f;
        [SerializeField] private float collisionMultiplier = 0.4f;
        public float maxStamina, staminaDrain, stamina;
        //[SerializeField] private Slider staminaBar;


        [SerializeField] private float walkSpeed = 10f;
        [SerializeField] private float shiftWalkSpeed = 5f;
        [SerializeField] private float jumpForce = 10f;

        [SerializeField] private float flyingGravityScale = 1f;
        [SerializeField] private float walkingGravityScale = 5f;

        [SerializeField] private float pushSpeed;


        public float groundedRayCastLength, hoverRayCastLength;
        [SerializeField] private LayerMask groundMask;


        [SerializeField] private TrailRenderer wingTrail;

        private CrowGrabController crowGrabController;

        //ledge handing 
        public bool ledgeDetected;
        public bool isClimbing;

        [SerializeField] Vector2 climbOffset;
        [SerializeField] float climbTime;


        //death stuff
        public GameObject checkpoint;
        private CheckpointTrigger checkpointTrigger;


        private void InitializeStates()
        {
            crowFly = new CrowFly(transform, rb, animator, glideSpeed, crawlFlySpeed, maxGlideSpeed, minGlideSpeed, glideDamp, rotationDamp, collisionMultiplier, flyingGravityScale);
            crowWalk = new CrowWalk(transform, rb, animator, walkSpeed, shiftWalkSpeed, jumpForce, walkingGravityScale, crowGrabController);
            crowPush = new CrowPush(transform, rb, animator, pushSpeed, crowGrabController);
            crowHang = new CrowHang(transform, rb, animator, climbOffset, climbTime);
            crowDie = new CrowDie(transform, rb, animator, cameraMovement);

            SetState(crowWalk);
        }

        public void Start()
        {
            crowGrabController = gameObject.GetComponent<CrowGrabController>();
            moveAction = InputSystem.actions.FindAction("Move");
            jumpAction = InputSystem.actions.FindAction("Jump");
            sprintAction = InputSystem.actions.FindAction("Sprint");
            grabAction = InputSystem.actions.FindAction("Attack");

            animator = GetComponent<Animator>();
            rb = GetComponent<Rigidbody2D>();

            InitializeStates();
        }

        private void Update()
        {
            moveValue = moveAction.ReadValue<Vector2>();
            jumpValue = jumpAction.ReadValue<float>();
            sprintValue = sprintAction.ReadValue<float>();
            grabValue = grabAction.ReadValue<float>();
            currentState.UpdateState();
            IsGrounded(groundedRayCastLength);
        }

        private void FixedUpdate()
        {
            currentState.FixedUpdateState();
        }

        public void SetState(ICrowState iCrowState)
        {
            currentState = iCrowState;
            iCrowState.EnterState(this);
        }

        public void FlyStateEnter()
        {
            animator.ResetTrigger("hasLanded");
            SetState(crowFly);
        }

        public void WalkStateEnter()
        {
            animator.ResetTrigger("takeOff");
            cameraMovement.playerRespawning = false;
            SetState(crowWalk);
        }

        public void PushStateEnter()
        {
            SetState(crowPush);
        }

        public void HangStateEnter()
        {
            SetState(crowHang);
        }

        public void DieStateEnter()
        {
            SetState(crowDie);
        }

        public bool IsGrounded(float _rayCastLength)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, -Vector2.up, _rayCastLength, groundMask);

            // If it hits something...
            if (hit)
            {
                animator.SetBool("isGrounded", true);
                return true;
            }

            else
            {
                animator.SetBool("isGrounded", false);
                return false;
            }
        }

        public void SetTrail(bool _state)
        {
            if (_state)
            {
                wingTrail.emitting = true;
            }
            else
            {
                wingTrail.emitting = false;
            }
        }

        public void updateStaminaBar()
        {
            if (stamina < 0)
            {
                stamina = 0;
            }

            else if (stamina > maxStamina)
            {
                stamina = maxStamina;
            }

            //staminaBar.value = stamina / maxStamina;
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            currentState.Collision(collision);
        }

        public bool IsFacingLeft()
        {
            if (transform.localScale.x < 0 || transform.localScale.y < 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void FinishClimbing()
        {
            animator.SetBool("Climb", false);
            animator.SetBool("isHanging", false);

            float xOffset;
            if (IsFacingLeft())
            {
                xOffset = -climbOffset.x;
            }
            else
            {
                xOffset = climbOffset.x;
            }
            
            transform.position = transform.position + new Vector3(xOffset, climbOffset.y, transform.position.z);
            isClimbing = false;
            WalkStateEnter();
        }

        public void Respawn()
        {
            checkpointTrigger = checkpoint.GetComponent<CheckpointTrigger>();

            cameraMovement.playerDead = false;
            cameraMovement.playerRespawning = true;

            Vector3 prevPosition = transform.position;

            transform.position = checkpointTrigger.playerRespawnPoint.transform.position;

            cameraMovement.tpToPlayer(prevPosition, transform.position);

            
            checkpointTrigger.Respawn();
            animator.Play("CrowRespawn");
        }
    }
}