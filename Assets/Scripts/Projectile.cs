using UnityEngine;
using System.Collections;

public class Projectile : MonoBehaviour
{
	public float range;
	public float speed;
	public float force;
	public float addLife;
	public Transform target;
	public float homingDelay;
	public bool isHoming;

	private bool homing;
	private Rigidbody rb;

	void Awake ()
	{
		rb = GetComponent<Rigidbody>();
	}

	void Update ()
	{
		if (homing && target != null)
		{
			transform.LookAt(target);
		}
		rb.AddForce(transform.forward * force);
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

	public void SetAfterFire (float range,float speed,Transform target,Vector3 lookAt)
	{
		this.range = range;
		this.speed = speed;
		this.target = target;
		transform.LookAt(lookAt);
		Invoke("Destroy", range / speed + addLife);
		if (isHoming)
		{
			Invoke("EnableHoming", homingDelay);
		}
	}
}
