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

	void GenerateContainer ()
	{
		containerModel = (GameObject) Instantiate(item.container, transform.position, transform.rotation);
		containerModel.transform.parent = transform;
	}

	public void SetContainer (ItemC item, int quantity)
	{
		this.item = item;
		this.quantity = quantity;

		GenerateContainer();
	}

	public void SetContainer (CargoPod container)
	{
		this.item = container.item;
		this.quantity = container.quantity;

		GenerateContainer();
	}

	public void DestroySequence ()
	{
		// TODO : Implement
	}

	public void TakeDamage (GameObject source, float amount)
	{
		// TODO : Implement
	}
}
