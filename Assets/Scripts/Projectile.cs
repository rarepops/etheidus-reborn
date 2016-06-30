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
		if(col.tag != "Projectile" && col.transform.root.gameObject!=parent)
		{
			IDamageable iDamageable = col.transform.root.GetComponent<IDamageable>();
			if(iDamageable != null)
			{
				iDamageable.TakeDamage(parent, calculatedDamage,projectile.penetrationFactor);
			}
			Destroy();
		}
	}

	private void Destroy ()
	{
		GetComponent<TrailRenderer>().time = -1;
		rb.velocity = Vector3.zero;
		gameObject.DestroyPS();
	}

	IEnumerator DisableAFterTime (float time)
	{
		yield return new WaitForSeconds(time);
		Destroy();
	}

	public void SetAfterFire (float force, Transform target, Vector3 lookAt, GameObject parent)
	{
		GetComponent<TrailRenderer>().time = 0.33f;
		this.parent = parent;
		this.force = force;
		this.target = target;
		transform.LookAt(lookAt);

		rb.AddForce(transform.forward * force, ForceMode.Impulse);

		StartCoroutine(DisableAFterTime(projectile.lifetime));
		if(isHoming)
		{
			Invoke("EnableHoming", homingDelay);
		}
	}
}