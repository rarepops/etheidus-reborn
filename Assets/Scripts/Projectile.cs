using UnityEngine;
using System.Collections;

public class Projectile : MonoBehaviour
{
	[SerializeField()]
	public ProjectileC projectile;

	[System.Obsolete()]
	public float damage;
	[System.Obsolete()]
	public float calculatedDamage;
	[System.Obsolete()]
	public float range
	{
		get
		{
			return force * lifetime;
		}
	}
	[System.Obsolete()]
	public float force;
	[System.Obsolete()]
	public float lifetime;
	public Transform target;
	[System.Obsolete()]
	public float homingDelay;
	[System.Obsolete()]
	public bool isHoming;

	private GameObject parent;
	private bool homing;
	private Rigidbody rb;

	void Awake ()
	{
		rb = GetComponent<Rigidbody>();
		calculatedDamage = damage;
	}

	void Start ()
	{
		rb.AddForce(transform.forward * force, ForceMode.Impulse);
	}

	void Update ()
	{
		if(homing && target != null)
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
		if(col.tag != "Projectile")
		{
			IDamageable iDamageable = col.transform.root.GetComponent<IDamageable>();
			if(iDamageable != null)
			{
				iDamageable.TakeDamage(parent, calculatedDamage,projectile.penetrationFactor);
			}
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

	public void SetAfterFire (float force, Transform target, Vector3 lookAt, GameObject parent)
	{
		this.parent = parent;
		this.force = force;
		this.target = target;
		transform.LookAt(lookAt);
		Invoke("Destroy", lifetime);
		if(isHoming)
		{
			Invoke("EnableHoming", homingDelay);
		}
	}
}