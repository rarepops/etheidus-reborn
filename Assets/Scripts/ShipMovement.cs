using UnityEngine;
using System.Collections;

public class ShipMovement : SubSystem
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
			Vector3 v3Pos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 100.0f));
			qTo = Quaternion.LookRotation(v3Pos - transform.position);
			transform.rotation = Quaternion.Slerp(transform.rotation, qTo, Time.deltaTime * speed / 100);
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
