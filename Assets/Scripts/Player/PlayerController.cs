using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// First person movement. Slow, heavy and grounded: walking pace is 2.6 m/s, running
    /// burns stamina, wading is half speed and cold.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public float WalkSpeed = 1.5f;      // a loaded hiker, 5.4 km/h
        public float RunSpeed = 3.4f;       // a jog with a pack
        public float CrouchSpeed = 0.95f;
        public float MouseSensitivity = 2.1f;
        public float JumpSpeed = 3.2f;

        public bool Sprinting;
        public bool Crouching;
        public bool Wading;
        public float Depth;

        CharacterController cc;
        Camera cam;
        Transform camT;
        float pitch;
        float yaw;
        float bobPhase;
        float stepDistance;
        float vertical;
        float eyeHeight = 1.62f;
        float fallPeak = -1000f;
        bool wasGrounded = true;

        public Camera Cam { get { return cam; } }
        public Vector3 Velocity { get { return cc != null ? cc.velocity : Vector3.zero; } }
        public float Yaw { get { return yaw; } }
        public float Pitch { get { return pitch; } }
        public float Speed { get { return new Vector2(cc.velocity.x, cc.velocity.z).magnitude; } }

        public void Setup(Vector3 position, float startYaw)
        {
            cc = GetComponent<CharacterController>();
            cc.height = 1.78f;
            cc.radius = 0.32f;
            cc.center = new Vector3(0f, 0.89f, 0f);
            cc.slopeLimit = 48f;
            cc.stepOffset = 0.42f;
            cc.skinWidth = 0.03f;

            transform.position = position;
            yaw = startYaw;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            GameObject camGo = Go.New("MainCamera", transform);
            camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 1400f;
            cam.fieldOfView = 68f;
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.allowHDR = true;
            camGo.AddComponent<AudioListener>();
            camT = camGo.transform;
            camT.localPosition = new Vector3(0f, eyeHeight, 0f);
        }

        void Update()
        {
            if (Game.Paused || Time.deltaTime <= 0f) return;
            if (Game.Vitals != null && Game.Vitals.Dead) return;

            Look();
            Move();
        }

        void Look()
        {
            if (Cursor.lockState != CursorLockMode.Locked) return;

            float mx = Input.GetAxisRaw("Mouse X") * MouseSensitivity;
            float my = Input.GetAxisRaw("Mouse Y") * MouseSensitivity;

            yaw += mx;
            pitch = Mathf.Clamp(pitch - my, -85f, 85f);

            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            if (camT != null) camT.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        void Move()
        {
            float ix = Input.GetAxisRaw("Horizontal");
            float iz = Input.GetAxisRaw("Vertical");
            Vector3 wish = (transform.right * ix + transform.forward * iz);
            if (wish.sqrMagnitude > 1f) wish = wish.normalized;

            Crouching = Input.GetKey(KeyCode.LeftControl);
            bool wantsSprint = Input.GetKey(KeyCode.LeftShift) && !Crouching && iz > 0.1f;
            Sprinting = wantsSprint && (Game.Vitals == null || Game.Vitals.Stamina > 8f);

            float speed = Crouching ? CrouchSpeed : (Sprinting ? RunSpeed : WalkSpeed);
            if (Game.Vitals != null) speed *= Game.Vitals.SpeedFactor;
            if (Wading) speed *= 0.60f;

            float targetEye = Crouching ? 1.05f : 1.62f;
            eyeHeight = Mathf.Lerp(eyeHeight, targetEye, Time.deltaTime * 9f);
            cc.height = Mathf.Lerp(cc.height, Crouching ? 1.2f : 1.78f, Time.deltaTime * 9f);
            cc.center = new Vector3(0f, cc.height * 0.5f, 0f);

            if (cc.isGrounded)
            {
                vertical = -1.5f;
                if (Input.GetKeyDown(KeyCode.Space) && !Crouching) vertical = JumpSpeed;
            }
            else
            {
                vertical -= 19.6f * Time.deltaTime;
                fallPeak = Mathf.Max(fallPeak, transform.position.y);
            }

            Vector3 motion = wish * speed + Vector3.up * vertical;
            cc.Move(motion * Time.deltaTime);

            // landing after a real drop: broken ankles are the price of jumping off ledges
            if (cc.isGrounded)
            {
                if (!wasGrounded && fallPeak > -900f && Game.Vitals != null)
                    Game.Vitals.Injure(fallPeak - transform.position.y);
                fallPeak = -1000f;
            }
            wasGrounded = cc.isGrounded;

            float ground = Game.World != null ? Game.World.Field.SampleHeight(transform.position.x, transform.position.z) : -100f;
            Depth = HeightField.WaterLevel - ground;
            Wading = Depth > 0.45f && transform.position.y < HeightField.WaterLevel + 0.6f;

            float travelled = Speed * Time.deltaTime;
            if (cc.isGrounded && travelled > 0.001f)
            {
                bobPhase += travelled * (Crouching ? 5.5f : 7.5f);
                stepDistance += travelled;
                if (stepDistance > (Crouching ? 1.1f : 1.6f))
                {
                    stepDistance = 0f;
                    if (Game.Sound != null) Game.Sound.PlayFootstep(Wading, Crouching);
                }
            }

            if (camT != null)
            {
                float bob = Mathf.Sin(bobPhase) * (Crouching ? 0.012f : 0.022f) * Mathf.Clamp01(Speed / WalkSpeed);
                float sway = Mathf.Cos(bobPhase * 0.5f) * 0.008f;
                camT.localPosition = new Vector3(sway, eyeHeight + bob, 0f);
                float roll = Mathf.Sin(bobPhase * 0.5f) * 0.35f;
                camT.localRotation = Quaternion.Euler(pitch, 0f, roll);
            }

            if (Game.Vitals != null)
            {
                float rate = Sprinting ? -4.6f : (Wading ? -1.2f : Game.Vitals.StaminaRegen);
                Game.Vitals.Stamina = Mathf.Clamp(Game.Vitals.Stamina + rate * Time.deltaTime, 0f, 100f);
                if (Wading) Game.Vitals.Wetness = Mathf.Clamp01(Game.Vitals.Wetness + 0.22f * Time.deltaTime);
            }
        }

        public void Teleport(Vector3 position, float newYaw)
        {
            if (cc != null) cc.enabled = false;
            transform.position = position;
            yaw = newYaw;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            vertical = 0f;
            if (cc != null) cc.enabled = true;
        }
    }
}
