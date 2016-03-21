using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CargoHold : MonoBehaviour
{
	public SystemsManager sm;

	public float totalVolume;
	public GameObject container;
	public Dictionary<Item, int> items;
	public float currentVolume
	{
		get
		{
			float volume = 0;
			foreach (Item item in items.Keys)
			{
				volume += item.volume * items[item];
			}
			return volume;
		}
	}
	public float totalMass
	{
		get
		{
			float mass = 0;
			foreach (Item item in items.Keys)
			{
				mass += item.mass * items[item];
			}
			return mass;
		}
	}

	
	public void AddItem (Item item, int quantity, out int addedQuantity)
	{
		addedQuantity = 0;
		if (currentVolume + item.volume * quantity <= totalVolume)
		{
			addedQuantity = quantity;
		}
		else
		{
			if (currentVolume + item.volume <= totalVolume)
			{
				int quantityAdded = 0;
				do
				{
					++quantityAdded;
				} while (currentVolume + item.volume <= totalVolume);
				addedQuantity = quantityAdded;
			}
		}
		if (addedQuantity != 0)
		{
			if (ContainsItem(item))
			{
				items[item] += addedQuantity;
			}
			else
			{
				items.Add(item, addedQuantity);
			}
		}
	}

	public void RemoveItem (Item item, int quantity)
	{
		if (items[item] == quantity)
		{
			items.Remove(item);
		}
		else
		{
			items[item] -= quantity;
		}
	}

	public void EjectItem (Item item, int quantity)
	{
		GameObject tmpContainer = (GameObject) Instantiate(container, transform.position, transform.rotation);
		tmpContainer.GetComponent<Container>().SetContainer(item, quantity);
		if (items[item] == quantity)
		{
			items.Remove(item);
		}
		else
		{
			items[item] -= quantity;
		}
	}

	public bool ContainsItem (Item item)
	{
		if (items.ContainsKey(item))
		{
			return true;
		}
		return false;
	}
}
