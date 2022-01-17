using UnityEngine;
using System.Collections;
using System.Linq;
using MoreMountains.Tools;

namespace MoreMountains.InfiniteRunnerEngine
{	
	public class AxolControl : PlayableCharacter 
	{
		/// the vertical force applied to the character when jumping
		public float JumpForce = 50f;
		public float FlyForce = 50f;

		/// the number of jumps allowed
		public int NumberOfJumpsAllowed=2;
	    /// the minimum time (in seconds) allowed between two consecutive jumps
	    public float CooldownBetweenJumps = 0f;
		/// can the character jump only when grounded ?
		public bool JumpsAllowedWhenGroundedOnly;
		/// the speed at which the character falls back down again when the jump button is released
		public float JumpReleaseSpeed = 50f; 
		/// if this is set to false, the jump height won't depend on the jump button release speed
		public bool JumpProportionalToPress = true;
		/// the minimal time, in seconds, that needs to have passed for a new jump to be authorized
		public float MinimalDelayBetweenJumps = 0.02f;
			
		public int _numberOfJumpsLeft;
		public float flyAfterTime;


		protected bool _ghosted = false;
		protected bool _running=false;
		protected bool _jumping=false;

		protected bool _flying=false;

		protected float _lastJumpTime;

		protected float _startPressTime;

		protected SpriteRenderer _spriteRenderer;
		/// <summary>
		/// On Start() we initialize the last jump time
		/// </summary>
		protected override void Start()
		{
			_lastJumpTime=Time.time;
			_numberOfJumpsLeft = NumberOfJumpsAllowed;
			_spriteRenderer = GetComponent<SpriteRenderer>();
		}


		IEnumerator MoveToStartPosition()
		{
			float elapsedTime = 0.0f;
			float waitTime = 2.5f;
			Vector3 currentPos = transform.position;
			while (elapsedTime < waitTime)
			{
				transform.position = Vector3.Lerp(currentPos, LevelManager.Instance.StartingPosition.transform.position, ( elapsedTime / waitTime));
				elapsedTime += Time.deltaTime;
				yield return null;
			}
			
		}
		
		
		///<summary>
		/// This method handles the players intro aniamtion
		/// </summary>
		public  void  PlayIntroAnim()
		{
			Run();
			StartCoroutine("MoveToStartPosition");
		}

		public void EndPlayIntroAnim()
		{
			_running = false;
			ShouldResetPosition = true;
		}
		
		/// <summary>
		/// Updates all mecanim animators.
		/// </summary>
		protected override void UpdateAllMecanimAnimators()
		{		
			MMAnimator.UpdateAnimatorBoolIfExists(_animator, "Running", _running);
			MMAnimator.UpdateAnimatorBoolIfExists(_animator,"Grounded",_grounded);
			MMAnimator.UpdateAnimatorBoolIfExists(_animator, "Jumping", _jumping);
			MMAnimator.UpdateAnimatorBoolIfExists(_animator, "Flying", _flying);
			MMAnimator.UpdateAnimatorBoolIfExists(_animator, "Ghosted", _ghosted);
			MMAnimator.UpdateAnimatorFloatIfExists(_animator, "VerticalSpeed", _rigidbodyInterface.Velocity.y);
		}
		
		/// <summary>
		/// What happens when the main action button button is pressed
		/// </summary>
		public override void MainActionStart()
		{	
			_startPressTime = Time.time;
		}

		public override void MainActionEnd()
		{	
			_flying = false;
		}

		public override void MainActionOngoing()
		{
			if (GameManager.Instance.Status != GameManager.GameStatus.GameInProgress &&
			    GameManager.Instance.Status != GameManager.GameStatus.GhostMode && 
			    GameManager.Instance.CurrentLives == 0)
			{
				return;
	        }

			// Use this if you want to seperate jumping from flying
			//_______________________________________________________
			/*
			if(Time.time - _startPressTime > flyAfterTime)
			{
				_flying = true;
				ApplyFlyForce();
			}
			else
			{
				Jump();
			}
			*/
			
			// Use this if you DO NOT want to seperate jumping from flying
			//___________________________________________________________
			_grounded = false;
			_running = false;
			_flying=true;
			ApplyFlyForce();

		}
		
		/// <summary>
		/// On update, we update the animator and try to reset the jumper's position
		/// </summary>
		protected  void FixedUpdate ()
		{
			// we send our various states to the animator.      
			UpdateAllMecanimAnimators ();		
			// we determine the distance between the ground and the Jumper
			ComputeDistanceToTheGround();
			// if we're supposed to reset the player's position, we lerp its position to its initial position
			ResetPosition();
			// we check if the player is out of the death bounds or not
	        CheckDeathConditions ();

	        
			// we reset our jump variables if needed
			if (_grounded && 
			    (GameManager.Instance.Status == GameManager.GameStatus.GameInProgress || GameManager.Instance.Status == GameManager.GameStatus.GhostMode) && 
			    GameManager.Instance.CurrentLives > 0 )
			{
				_running = true;
				_jumping = false;
				_flying = false;
				if (Time.time - _lastJumpTime > MinimalDelayBetweenJumps)
				{
					_numberOfJumpsLeft = NumberOfJumpsAllowed;
				}
			}
			
			if(!_grounded && !_flying){_jumping=true;}

			
			// Adjusting drag based on velocity
			if(_rigidbodyInterface.Velocity.y < -5.0f)
				_rigidbodyInterface.InternalRigidBody2D.drag=1.0f;
			else
				_rigidbodyInterface.InternalRigidBody2D.drag = 0.1f;
			
		}


        public void Run()
        {
            _running = true;
        }
		public virtual void Jump()
		{
			if (!EvaluateJumpConditions())
			{
				return;
			}

			PerformJump ();
		}

		protected virtual void PerformJump() 
		{
			_lastJumpTime=Time.time;
			// we jump and decrease the number of jumps left
			_numberOfJumpsLeft--;

			// if the character is falling down, we reset its velocity
			if (_rigidbodyInterface.Velocity.y < 0)
			{
				_rigidbodyInterface.Velocity = Vector3.zero;
			}

			// we make our character jump
			ApplyJumpForce();
			MMEventManager.TriggerEvent(new MMGameEvent("Jump"));

			_lastJumpTime = Time.time;
			_jumping =true;
			_running=false;
		}


		protected virtual void ApplyFlyForce()
		{
			if (_rigidbodyInterface.Velocity.y < 0)
				_rigidbodyInterface.Velocity = Vector3.zero;
			
			_rigidbodyInterface.AddForce(Vector3.up * FlyForce);
		}

		protected virtual void ApplyJumpForce()
		{
			if (_rigidbodyInterface.Velocity.y < 0)
			{
				_rigidbodyInterface.Velocity = Vector3.zero;
			}

			_rigidbodyInterface.AddRelativeForce(Vector3.up * JumpForce);
		}

		protected virtual bool EvaluateJumpConditions()
		{
			// if the character is not grounded and is only allowed to jump when grounded, we do not jump
			if (JumpsAllowedWhenGroundedOnly && !_grounded)
			{
				return false;
			}

			// if the character doesn't have any jump left, we do not jump
			if (_numberOfJumpsLeft <= 0)
			{
				return false;
			}

			// if we're still in cooldown from the last jump AND this is not the first jump, we do not jump
			if ((Time.time - _lastJumpTime < CooldownBetweenJumps) && (_numberOfJumpsLeft!=NumberOfJumpsAllowed))
			{
				return false;
			}
			return true;
		}
		
		protected override void ComputeDistanceToTheGround()
		{
			if (_rigidbodyInterface==null)
			{
				return;
			}

			DistanceToTheGround = -1;

			if (_rigidbodyInterface.Is2D)
			{
				_raycastLeftOrigin = _rigidbodyInterface.ColliderBounds.min;
				_raycastRightOrigin = _rigidbodyInterface.ColliderBounds.min;
				_raycastRightOrigin.x = _rigidbodyInterface.ColliderBounds.max.x;

				// we cast a ray to the bottom to check if we're above ground and determine the distance
				RaycastHit2D raycastLeft = MMDebug.RayCast(_raycastLeftOrigin, Vector2.down,_distanceToTheGroundRaycastLength,1<<LayerMask.NameToLayer("Ground"),Color.gray,true);
				if (raycastLeft)
				{
					DistanceToTheGround = raycastLeft.distance;
					_ground = raycastLeft.collider.gameObject;
				}
				RaycastHit2D raycastRight = MMDebug.RayCast(_raycastRightOrigin, Vector2.down,_distanceToTheGroundRaycastLength,1<<LayerMask.NameToLayer("Ground"),Color.gray,true);
				if (raycastRight)
				{
					if (raycastLeft)
					{
						if (raycastRight.distance < DistanceToTheGround)
						{
							DistanceToTheGround = raycastRight.distance;
							_ground = raycastRight.collider.gameObject;		
						}
					}
					else
					{
						DistanceToTheGround = raycastRight.distance;
						_ground = raycastRight.collider.gameObject;								
					}
				}

				if (!raycastLeft && !raycastRight)
		        {
		        	// if the raycast hasn't hit the ground, we set the distance to -1
					DistanceToTheGround = -1;
					_ground = null;
		        }
				_grounded=DetermineIfGroudedConditionsAreMet();
			}
		}

		public override void Die()
		{
			Debug.Log("KILL THE PLAYER");
		}

		public override void GoIntoGhostMode()
		{
			Debug.Log("Go Into Ghost Mode");
			_ghosted = true;
		}
		/*
		/// <summary>
		/// What happens when the main action button button is released
		/// </summary>
		public override void MainActionEnd()
		{
			// we initiate the descent
			if (JumpProportionalToPress)
			{
				StartCoroutine(JumpSlow());	
			}
		}
		
		/// <summary>
		/// Slows the player's jump
		/// </summary>
		/// <returns>The slow.</returns>
		public virtual IEnumerator JumpSlow()
		{
			while (_rigidbodyInterface.Velocity.y > 0)
			{			
				Vector3 newGravity = Vector3.up * (_rigidbodyInterface.Velocity.y - JumpReleaseSpeed * Time.deltaTime);
				_rigidbodyInterface.Velocity = new Vector3(_rigidbodyInterface.Velocity.x,newGravity.y,_rigidbodyInterface.Velocity.z);
				yield return 0;
			}
		}
		*/
		
				
	}
}