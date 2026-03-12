using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerControls : IPausable
{
	[SerializeField] private InputActionAsset inputActions;
	[SerializeField] private Rigidbody2D rb2D;
	[SerializeField] private RectTransform playerVisuals;
	[SerializeField] private RectTransform canvasRectTransform;
	[SerializeField] private float colliderHeight = 50;
	[SerializeField] private float moveForce = 1;
	[SerializeField] private float jumpForce = 1;

	private InputAction moveAction;
	private Vector2 moveInput;
	private ContactPoint2D contactPoint2D;
	private float furthestContactDistance = 0;
	private float contactDistance = 0;

	private void OnEnable()
	{
		inputActions.FindActionMap("Player").Enable();
	}

	private void OnDisable()
	{
		inputActions.FindActionMap("Player").Disable();
	}

	private void Awake()
	{
		moveAction = InputSystem.actions.FindAction("Move");
	}

	private void Update()
	{
		if(paused)
			return;

		moveInput = moveAction.ReadValue<Vector2>();
		rb2D.AddForceX(moveForce * moveInput.x);
		
		if(moveInput.x < 0)
		{
			playerVisuals.localScale = new Vector3(1, playerVisuals.localScale.y, playerVisuals.localScale.z);
		}
		else if(moveInput.x > 0)
		{
			playerVisuals.localScale = new Vector3(-1, playerVisuals.localScale.y, playerVisuals.localScale.z);
		}
	}

	private void Jump()
	{
		rb2D.AddForceY(jumpForce);
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		furthestContactDistance = 0;
		contactDistance = 0;

		for(int i = 0; i < collision.contactCount; i++)
		{
			contactPoint2D = collision.GetContact(i);
			contactDistance = transform.position.y - contactPoint2D.point.y;

			if(contactDistance > furthestContactDistance)
			{
				furthestContactDistance = contactDistance;
			}
		}

		if(furthestContactDistance >= colliderHeight * canvasRectTransform.localScale.x)
		{
			Jump();
		}
	}

	public override void Pause()
	{
		base.Pause();
		rb2D.simulated = false;
	}

	public override void Resume()
	{
		base.Resume();
		rb2D.simulated = true;
	}
}
