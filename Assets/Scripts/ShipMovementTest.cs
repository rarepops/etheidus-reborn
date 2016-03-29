using UnityEngine;
using System.Collections;

public class ShipMovementTest : MonoBehaviour
{
	[Range(0, 1)]
	public float damping;
	public float maxVertical;
	public float maxHorizontal;
	public float verticalStep;
	public float horizontalStep;
	[SerializeField()]
	private float vertical;
	[SerializeField()]
	private float horizontal;
	private Rigidbody rb;


	void Awake ()
	{
		rb = GetComponent<Rigidbody>();
	}

	void Update ()
	{
		if (Input.GetKey(KeyCode.W))
		{
			vertical += verticalStep;
			if (vertical > maxVertical)
			{
				vertical = maxVertical;
			}
		}
		else
		{
			if (Input.GetKey(KeyCode.S))
			{
				vertical -= verticalStep;
				if (vertical < -maxVertical)
				{
					vertical = -maxVertical;
				}
			}
			else
			{
				vertical *= damping;
			}
		}

		if (Input.GetKey(KeyCode.D))
		{
			horizontal += horizontalStep;
			if (horizontal > maxHorizontal)
			{
				horizontal = maxHorizontal;
			}
		}
		else
		{
			if (Input.GetKey(KeyCode.A))
			{
				horizontal -= horizontalStep;
				if (horizontal < -maxHorizontal)
				{
					horizontal = -maxHorizontal;
				}
			}
			else
			{
				horizontal *= damping;
			}
		}
		rb.AddTorque(transform.right * -vertical, ForceMode.Force);
		rb.AddTorque(transform.up * horizontal, ForceMode.Force);

	}
}
