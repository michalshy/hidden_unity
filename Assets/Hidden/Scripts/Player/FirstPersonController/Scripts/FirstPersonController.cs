using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
	[RequireComponent(typeof(CharacterController))]
#if ENABLE_INPUT_SYSTEM
	[RequireComponent(typeof(PlayerInput))]
#endif
	public class FirstPersonController : MonoBehaviour
	{
		[Header("Player")]
		[Tooltip("Move speed of the character in m/s")]
		public float MoveSpeed = 4.0f;
		[Tooltip("Sprint speed of the character in m/s")]
		public float SprintSpeed = 6.0f;
		[Tooltip("Crouch speed of the character")]
		public float CrouchSpeed = 2.0f;
		[Tooltip("Rotation speed of the character")]
		public float RotationSpeed = 1.0f;
		[Tooltip("Acceleration and deceleration")]
		public float SpeedChangeRate = 10.0f;

		[Space(10)]
		[Tooltip("The height the player can jump")]
		public float JumpHeight = 1.2f;
		[Tooltip("The character uses its own gravity value. The engine default is -9.81f")]
		public float Gravity = -15.0f;

		[Space(10)]
		[Tooltip("Time required to pass before being able to jump again. Set to 0f to instantly jump again")]
		public float JumpTimeout = 0.1f;
		[Tooltip("Time required to pass before entering the fall state. Useful for walking down stairs")]
		public float FallTimeout = 0.15f;

		[Header("Player Grounded")]
		[Tooltip("If the character is grounded or not. Not part of the CharacterController built in grounded check")]
		public bool Grounded = true;
		[Tooltip("What layers the character uses as ground")]
		public LayerMask GroundLayers;

		[Header("Cinemachine")]
		[Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow")]
		public GameObject CinemachineCameraTarget;
		[Tooltip("How far in degrees can you move the camera up")]
		public float TopClamp = 90.0f;
		[Tooltip("How far in degrees can you move the camera down")]
		public float BottomClamp = -90.0f;
		[SerializeField] private float crouchHeight = 1f;
        [SerializeField] float crouchEyeHeight = 0.8f;
        [SerializeField] float eyeHeightSpeed = 4f;
        [SerializeField] float leanSpeed = 10f;      
        [SerializeField] float maxLeanOffset = 0.5f; 
        [SerializeField] float maxLeanAngle = 10f;   
        float _lean;                              


        // cinemachine
        private float _cinemachineTargetPitch;

		// player
		private float _speed;
		private float _rotationVelocity;
		private float _verticalVelocity;
		private float _terminalVelocity = -53.0f;

		// timeout deltatime
		private float _jumpTimeoutDelta;
		private float _fallTimeoutDelta;

		// crouch
		private bool wantsCrouch;
		private bool isCrouching;
		private float playerHeight;
		private float standEyeHeight;
	
#if ENABLE_INPUT_SYSTEM
		private PlayerInput _playerInput;
#endif
		private CharacterController _controller;
		private StarterAssetsInputs _input;
		private GameObject _mainCamera;

		private const float _threshold = 0.01f;

		private bool IsCurrentDeviceMouse
		{
			get
			{
				#if ENABLE_INPUT_SYSTEM
				return _playerInput.currentControlScheme == "KeyboardMouse";
				#else
				return false;
				#endif
			}
		}

		private void Awake()
		{
			// get a reference to our main camera
			if (_mainCamera == null)
			{
				_mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
			}
		}

		private void Start()
		{
			_controller = GetComponent<CharacterController>();
			_input = GetComponent<StarterAssetsInputs>();
#if ENABLE_INPUT_SYSTEM
			_playerInput = GetComponent<PlayerInput>();
#else
			Debug.LogError( "Starter Assets package is missing dependencies. Please use Tools/Starter Assets/Reinstall Dependencies to fix it");
#endif

			// reset our timeouts on start
			_jumpTimeoutDelta = JumpTimeout;
			_fallTimeoutDelta = FallTimeout;

			playerHeight = _controller.height;
			standEyeHeight = CinemachineCameraTarget.transform.localPosition.y;
        }

		private void Update()
		{
			GroundedCheck();
			JumpAndGravity();
			Crouch();
			UpdateEyeHeight();
			Move();
			Lean();
        }

		private void LateUpdate()
		{
			CameraRotation();
		}

		private void GroundedCheck()
		{
            // set sphere position, with offset
            float r = _controller.radius * 0.9f;                      // thinner, ignore walls
            Vector3 origin = transform.position + Vector3.up * (r + 0.05f);

            var hit = Physics.SphereCast(origin, r, new Vector3(.0f, -1.0f, .0f), out RaycastHit hitInfo, 0.15f,  GroundLayers, QueryTriggerInteraction.Ignore);
            Grounded = hit && Vector3.Angle(hitInfo.normal, Vector3.up) <= _controller.slopeLimit;
        }

		private void CameraRotation()
		{
			// if there is an input
			if (_input.look.sqrMagnitude >= _threshold)
			{
				//Don't multiply mouse input by Time.deltaTime
				float deltaTimeMultiplier = _input.lookFromTouch ? Time.deltaTime : 1.0f;

                _cinemachineTargetPitch += _input.look.y * RotationSpeed * deltaTimeMultiplier;
				_rotationVelocity = _input.look.x * RotationSpeed * deltaTimeMultiplier;

				// clamp our pitch rotation
				_cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, BottomClamp, TopClamp);

				// rotate the player left and right
				transform.Rotate(Vector3.up * _rotationVelocity);
			}
			// Update Cinemachine camera target pitch
			CinemachineCameraTarget.transform.localRotation = Quaternion.Euler(_cinemachineTargetPitch, 0f, -_lean * maxLeanAngle);
		}

		private void Move()
		{
			// set target speed based on move speed, sprint speed and if sprint is pressed
			float targetSpeed = MoveSpeed;
			
			if (isCrouching)
			{
				targetSpeed = CrouchSpeed;
			}

			if (_input.sprint)
			{
				targetSpeed = SprintSpeed;
			}

			// a simplistic acceleration and deceleration designed to be easy to remove, replace, or iterate upon

			// note: Vector2's == operator uses approximation so is not floating point error prone, and is cheaper than magnitude
			// if there is no input, set the target speed to 0
			if (_input.move == Vector2.zero) targetSpeed = 0.0f;

			// a reference to the players current horizontal velocity
			float currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z).magnitude;

			float speedOffset = 0.1f;
			float inputMagnitude = _input.analogMovement ? _input.move.magnitude : 1f;

			// accelerate or decelerate to target speed
			if (currentHorizontalSpeed < targetSpeed - speedOffset || currentHorizontalSpeed > targetSpeed + speedOffset)
			{
				// creates curved result rather than a linear one giving a more organic speed change
				// note T in Lerp is clamped, so we don't need to clamp our speed
				_speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude, Time.deltaTime * SpeedChangeRate);

				// round speed to 3 decimal places
				_speed = Mathf.Round(_speed * 1000f) / 1000f;
			}
			else
			{
				_speed = targetSpeed;
			}

			// normalise input direction
			Vector3 inputDirection = new Vector3(_input.move.x, 0.0f, _input.move.y).normalized;

			// note: Vector2's != operator uses approximation so is not floating point error prone, and is cheaper than magnitude
			// if there is a move input rotate player when the player is moving
			if (_input.move != Vector2.zero)
			{
				// move
				inputDirection = transform.right * _input.move.x + transform.forward * _input.move.y;
			}

			// move the player
			_controller.Move(inputDirection.normalized * (_speed * Time.deltaTime) + new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);
		}

		private void Lean()
		{
            float target = _input.move == Vector2.zero ? _input.lean : 0f;

            Vector3 head = transform.position + Vector3.up * CinemachineCameraTarget.transform.localPosition.y;
            float allowed = maxLeanOffset;
            _lean = Mathf.MoveTowards(_lean, target, leanSpeed * Time.deltaTime);
            if (_lean != 0f && Physics.SphereCast(head, 0.2f, transform.right * Mathf.Sign(_lean), out var hit, maxLeanOffset, GroundLayers, QueryTriggerInteraction.Ignore))
            {
                allowed = Mathf.Max(0f, hit.distance - 0.05f);
            }

            var t = CinemachineCameraTarget.transform;
            Vector3 p = t.localPosition;
            p.x = _lean * allowed;   
            t.localPosition = p;
        }

		private void JumpAndGravity()
		{
			if (Grounded)
			{
				// reset the fall timeout timer
				_fallTimeoutDelta = FallTimeout;

				// stop our velocity dropping infinitely when grounded
				if (_verticalVelocity < 0.0f)
				{
					_verticalVelocity = -2f;
				}

				// Jump
				if (_input.jump && _jumpTimeoutDelta <= 0.0f)
				{
					// the square root of H * -2 * G = how much velocity needed to reach desired height
					_verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
				}

				// jump timeout
				if (_jumpTimeoutDelta >= 0.0f)
				{
					_jumpTimeoutDelta -= Time.deltaTime;
				}
			}
			else
			{
				// reset the jump timeout timer
				_jumpTimeoutDelta = JumpTimeout;

				// fall timeout
				if (_fallTimeoutDelta >= 0.0f)
				{
					_fallTimeoutDelta -= Time.deltaTime;
				}

				// if we are not grounded, do not jump
				_input.jump = false;
			}

			// apply gravity over time if above terminal (multiply by delta time twice to linearly speed up over time)
			if (_verticalVelocity > _terminalVelocity)
			{
				_verticalVelocity += Gravity * Time.deltaTime;
			}
		}

		private void Crouch()
		{
            if (_input.crouch)
			{
				wantsCrouch = !wantsCrouch;
				_input.crouch = false;

				if (wantsCrouch)
				{
					if (_input.sprint)
					{
						_input.sprint = false;
					}
				}
			}

            if (wantsCrouch)
            {
                _controller.height = crouchHeight;
				_controller.center = new Vector3(.0f, crouchHeight / 2.0f, .0f);
                isCrouching = true;
            }
            if (!wantsCrouch && isCrouching)
            {
                if (CanStand())
                {
                    _controller.height = playerHeight;
                    _controller.center = new Vector3(.0f, playerHeight / 2.0f, .0f);
                    isCrouching = false;
                }
            }
        }

		private void UpdateEyeHeight()
		{
            var t = CinemachineCameraTarget.transform;
            float target = isCrouching ? crouchEyeHeight : standEyeHeight;
            Vector3 p = t.localPosition;
            p.y = Mathf.MoveTowards(p.y, target, eyeHeightSpeed * Time.deltaTime);
            t.localPosition = p;
        }

        private bool CanStand()
        {
            float r = _controller.radius * 0.95f;
            Vector3 bottom = transform.position + Vector3.up * r;
            Vector3 top = transform.position + Vector3.up * (playerHeight - r);
            return !Physics.CheckCapsule(bottom, top, r, GroundLayers, QueryTriggerInteraction.Ignore);
        }

        private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
		{
			if (lfAngle < -360f) lfAngle += 360f;
			if (lfAngle > 360f) lfAngle -= 360f;
			return Mathf.Clamp(lfAngle, lfMin, lfMax);
		}
	}
}