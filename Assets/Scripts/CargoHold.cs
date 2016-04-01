using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Class that manages the Cargo Hold of ships/stations (theoretically).
/// </summary>
public class CargoHold : MonoBehaviour
{
	private SystemsManager _sm;
	public SystemsManager sm
	{
		get
		{
			return _sm;
		}
		set
		{
			_sm = value;
		}
	}

	private Dictionary<Item, int> items=new Dictionary<Item, int>(20);

	[SerializeField()]
	private float _totalVolume;
	public float totalVolume
	{
		get
		{
			return _totalVolume;
		}
		set
		{
			_totalVolume = value;
		}
	}

	public float currentVolume
	{
		get
		{
			float _volume = 0;
			foreach (Item item in items.Keys)
			{
				_volume += item.volume * items[item];
			}
			return _volume;
		}
	}
	public float currentMass
	{
		get
		{
			float _mass = 0;
			foreach (Item item in items.Keys)
			{
				_mass += item.mass * items[item];
			}
			return _mass;
		}
	}


	public void AddItem (Item item, int quantity, out int addedQuantity)
	{
		addedQuantity = 0;
		if (currentVolume + item.volume * quantity <= _totalVolume)
		{
			addedQuantity = quantity;
		}
		else
		{
			if (currentVolume + item.volume <= _totalVolume)
			{
				int quantityAdded = 0;
				do
				{
					++quantityAdded;
				} while (currentVolume + item.volume <= _totalVolume);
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
		if (quantity == 0)
		{
			return;
		}
		GameObject tmpContainer = (GameObject) Instantiate(item.container, transform.position, transform.rotation);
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
