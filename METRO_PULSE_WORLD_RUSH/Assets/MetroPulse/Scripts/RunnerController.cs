using UnityEngine;

namespace MetroPulse
{
    [RequireComponent(typeof(CharacterController))]
    public class RunnerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] float forwardSpeed = 11f;
        [SerializeField] float laneWidth = 3f;
        [SerializeField] float laneChangeSpeed = 13f;
        [SerializeField] float jumpHeight = 2.4f;
        [SerializeField] float gravity = -24f;
        [SerializeField] float slideDuration = 0.75f;

        CharacterController controller;
        int lane = 1; // 0 left, 1 middle, 2 right
        float verticalVelocity;
        float slideTimer;
        float normalHeight;
        Vector3 normalCenter;
        Vector2 touchStart;
        bool trackingTouch;

        public float ForwardSpeed => forwardSpeed;
        public bool IsSliding => slideTimer > 0f;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            normalHeight = controller.height;
            normalCenter = controller.center;
        }

        void Update()
        {
            ReadKeyboard();
            ReadTouch();

            if (slideTimer > 0f)
            {
                slideTimer -= Time.deltaTime;
                if (slideTimer <= 0f) RestoreCapsule();
            }

            float targetX = (lane - 1) * laneWidth;
            float nextX = Mathf.MoveTowards(transform.position.x, targetX, laneChangeSpeed * Time.deltaTime);
            float xVelocity = (nextX - transform.position.x) / Mathf.Max(Time.deltaTime, 0.0001f);

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            verticalVelocity += gravity * Time.deltaTime;
            Vector3 motion = new Vector3(xVelocity, verticalVelocity, forwardSpeed);
            controller.Move(motion * Time.deltaTime);
        }

        void ReadKeyboard()
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) ChangeLane(-1);
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) ChangeLane(1);
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) Jump();
            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) Slide();
        }

        void ReadTouch()
        {
            if (Input.touchCount == 0) return;
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                touchStart = touch.position;
                trackingTouch = true;
            }
            else if (trackingTouch && (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled))
            {
                Vector2 delta = touch.position - touchStart;
                trackingTouch = false;
                if (delta.magnitude < 45f) return;

                if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                    ChangeLane(delta.x > 0 ? 1 : -1);
                else if (delta.y > 0)
                    Jump();
                else
                    Slide();
            }
        }

        public void ChangeLane(int direction)
        {
            lane = Mathf.Clamp(lane + direction, 0, 2);
        }

        public void Jump()
        {
            if (!controller.isGrounded || IsSliding) return;
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        public void Slide()
        {
            if (!controller.isGrounded || IsSliding) return;
            slideTimer = slideDuration;
            controller.height = normalHeight * 0.52f;
            controller.center = new Vector3(normalCenter.x, normalCenter.y * 0.55f, normalCenter.z);
        }

        void RestoreCapsule()
        {
            controller.height = normalHeight;
            controller.center = normalCenter;
        }

        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (hit.collider.GetComponent<Obstacle>() != null)
                GameManager.Instance?.Crash();
        }
    }
}
