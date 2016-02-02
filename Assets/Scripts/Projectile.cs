using UnityEngine;
using System.Collections;

public class Projectile : MonoBehaviour
{
	public float range;
	public float force;
	public float lifetime;
	public Transform target;
	public float homingDelay;
	public bool isHoming;

	private bool homing;
	private Rigidbody rb;

	void Awake ()
	{
		rb = GetComponent<Rigidbody>();
	}

	void Start ()
	{
		rb.AddForce(transform.forward * force,ForceMode.Impulse);
	}

	void Update ()
	{
		if (homing && target != null)
		{
			transform.LookAt(target);
		}
	}

	void EnableHoming ()
	{
		homing = true;
	}

	void OnTriggerEnter (Collider col)
	{
		if (col.tag != "Projectile")
		{
			Destroy();
		}
	}

	void Destroy ()
	{
		transform.GetChild(0).gameObject.SetActive(false);
		GetComponent<SphereCollider>().enabled = false;
		force = 0;
		rb.Sleep();
		Destroy(gameObject, 25);
	}

	public void SetAfterFire (float range,Transform target,Vector3 lookAt)
	{
		this.range = range;
		this.target = target;
		transform.LookAt(lookAt);
		Invoke("Destroy", lifetime);
		if (isHoming)
		{
			Invoke("EnableHoming", homingDelay);
		}
	}
}
