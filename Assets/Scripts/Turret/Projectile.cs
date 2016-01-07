using UnityEngine;
using System.Collections;

public class Projectile : MonoBehaviour
{
	public float distance;
	public float speed;
	public Transform target;
	public float homingDelay;
	public bool isHoming;
	bool homing;


	void Start ()
	{
		Invoke("Destroy", distance / speed);
		if (isHoming)
		{
			Invoke("EnableHoming", homingDelay);
		}
	}

	void Update ()
	{
		if (homing && target != null)
		{
			transform.LookAt(target);
		}
		transform.Translate(Vector3.forward * Time.deltaTime * speed);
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
		speed = 0;
	}
}
