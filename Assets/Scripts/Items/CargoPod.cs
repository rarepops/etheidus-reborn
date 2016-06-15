using System;
using UnityEngine;

/// <summary>
/// Class that manages item pods.
/// </summary>
public class CargoPod : MonoBehaviour, IDamageable, IDestroyable
{
	[SerializeField()]
	public float _health;
	public float health
	{
		get
		{
			return _health;
		}
		set
		{
			_health = value;
		}
	}

	[SerializeField()]
	public float _maxHealth;
	public float maxHealth
	{
		get
		{
			return _maxHealth;
		}
		set
		{
			_maxHealth = value;
		}
	}

	[SerializeField()]
	private int _quantity;
	public int quantity
	{
		get
		{
			return _quantity;
		}
		set
		{
			_quantity = value;
		}
	}

	public float mass
	{
		get
		{
			return quantity * item.mass;
		}
	}

	private ItemC item;
	private GameObject containerModel;


	void Awake ()
	{
		transform.rotation = UnityEngine.Random.rotation;
	}

	protected void ActivateCollider ()
	{
		GetComponent<Collider>().isTrigger = false;
		GetComponent<Rigidbody>().mass = mass;
		gameObject.AddComponent<Signature>().factionIdInit = 1;

	}

	public void SetCargoPod (ItemC item, int quantity)
	{
		this.item = item;
		this.quantity = quantity;

		ActivateCollider();
	}

	public void SetCargoPod (CargoPod container)
	{
		this.item = container.item;
		this.quantity = container.quantity;

		ActivateCollider();
	}

	public void DestroySequence ()
	{
		// TODO : Implement
	}

	public void TakeDamage (GameObject source, float amount, float penetrationFactor)
	{
		// TODO : Implement
	}
}
