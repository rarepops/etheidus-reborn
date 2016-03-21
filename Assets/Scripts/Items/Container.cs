using UnityEngine;
using System.Collections;

public class Container : MonoBehaviour
{
	public int quantity;
	public float mass
	{
		get
		{
			return quantity * item.mass;
		}
	}

	private Item item;
	private GameObject containerModel;


	void Awake ()
	{
		transform.rotation = Random.rotation;
	}

	void GenerateContainer ()
	{
		containerModel = (GameObject) Instantiate(item.container, transform.position, transform.rotation);
		containerModel.transform.parent = transform;
	}

	public void SetContainer (Item item, int quantity)
	{
		this.item = item;
		this.quantity = quantity;

		GenerateContainer();
	}

	public void SetContainer (Container container)
	{
		this.item = container.item;
		this.quantity = container.quantity;

		GenerateContainer();
	}
}
