using UnityEngine;
using ShamlyFC.Career;

namespace ShamlyFC.Gameplay
{
    [RequireComponent(typeof(CharacterController))]
    public class FootballerController : MonoBehaviour
    {
        public float moveSpeed = 4.8f;
        public float sprintMultiplier = 1.45f;
        public float rotationSpeed = 14f;
        public VirtualJoystick joystick;
        public VirtualActionButton shootButton;
        public VirtualActionButton passButton;
        public VirtualActionButton sprintButton;
        public Transform ball;
        public Transform cameraTransform;
        public PlayerCareerData career = new PlayerCareerData();

        private CharacterController controller;
        private float verticalVelocity;
        private BallController ballController;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (ball != null) ballController = ball.GetComponent<BallController>();
            career = CareerSaveSystem.Load();
        }

        private void Update()
        {
            Vector2 input = joystick != null ? joystick.Value : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            Vector3 forward = cameraTransform != null ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized : Vector3.forward;
            Vector3 right = cameraTransform != null ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized : Vector3.right;
            Vector3 move = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);

            bool sprint = (sprintButton != null && sprintButton.Pressed) || Input.GetKey(KeyCode.LeftShift);
            float speed = moveSpeed * (sprint ? sprintMultiplier : 1f) * Mathf.Lerp(0.85f, 1.12f, career.pace / 99f);
            if (move.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), rotationSpeed * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -1f;
            verticalVelocity += Physics.gravity.y * Time.deltaTime;
            controller.Move((move * speed + Vector3.up * verticalVelocity) * Time.deltaTime);

            if ((shootButton != null && shootButton.ConsumePress()) || Input.GetKeyDown(KeyCode.Space))
                Kick(12f + career.shooting * 0.12f, 0.12f);
            if ((passButton != null && passButton.ConsumePress()) || Input.GetKeyDown(KeyCode.E))
                Kick(7f + career.passing * 0.07f, 0.32f);
        }

        private void Kick(float power, float lift)
        {
            if (ballController == null || Vector3.Distance(transform.position, ball.position) > 2.3f) return;
            Vector3 direction = cameraTransform != null ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized : transform.forward;
            ballController.Kick(direction * power + Vector3.up * power * lift);
        }

        private void OnApplicationPause(bool pause) { if (pause) CareerSaveSystem.Save(career); }
        private void OnApplicationQuit() { CareerSaveSystem.Save(career); }
    }
}
