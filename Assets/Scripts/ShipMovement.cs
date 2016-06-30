using UnityEngine;
using System.Collections;

public class ShipMovement : MonoBehaviour
{
	public float currentForce;
	public float maxSpeed;
	public float minSpeed;
	public float accelerationSpeed;
	public float afterburnerSpeed;

	private Rigidbody rb;

	public float speed = 0.1f;
	private Quaternion qTo;

	
	void Start ()
	{
		qTo = transform.rotation;
		rb = GetComponent<Rigidbody>();
	}

	void Update ()
	{
		if (Input.GetKey(KeyCode.Space))
		{
			float h = 2 * Input.GetAxis("Mouse X");
			float v = 3 * Input.GetAxis("Mouse Y");
			transform.Rotate(v, h, 0);
		}
	}
	
	void FixedUpdate ()
	{
		if (Input.GetKey(KeyCode.W))
		{
			if (currentForce + accelerationSpeed <= maxSpeed)
			{
				currentForce += accelerationSpeed;
			}
			else
			{
				currentForce = maxSpeed;
			}
		}
		else
		{
			if (Input.GetKey(KeyCode.S))
			{
				if (currentForce - accelerationSpeed >= minSpeed)
				{
					currentForce -= accelerationSpeed;
				}
				else
				{
					currentForce = minSpeed;
				}
			}
		}

		rb.AddForce(transform.forward * currentForce, ForceMode.Acceleration);
	}
}
