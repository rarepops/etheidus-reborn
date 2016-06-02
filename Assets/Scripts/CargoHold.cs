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

	private Dictionary<ItemC, int> items = new Dictionary<ItemC, int>(20);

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
			foreach(ItemC item in items.Keys)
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
			foreach(ItemC item in items.Keys)
			{
				_mass += item.mass * items[item];
			}
			return _mass;
		}
	}


	public void AddItem (ItemC item, int quantity, out int addedQuantity)
	{
		addedQuantity = 0;
		if(currentVolume + item.volume * quantity <= _totalVolume)
		{
			addedQuantity = quantity;
		}
		else
		{
			if(currentVolume + item.volume <= _totalVolume)
			{
				int quantityAdded = 0;
				do
				{
					++quantityAdded;
				} while(currentVolume + item.volume <= _totalVolume);
				addedQuantity = quantityAdded;
			}
		}
		if(addedQuantity != 0)
		{
			if(ContainsItem(item))
			{
				items[item] += addedQuantity;
			}
			else
			{
				items.Add(item, addedQuantity);
			}
		}
	}

	public void RemoveItem (ItemC item, int quantity)
	{
		if(items[item] == quantity)
		{
			items.Remove(item);
		}
		else
		{
			items[item] -= quantity;
		}
	}

	public void EjectItem (ItemC item, int quantity)
	{
		if(quantity == 0)
		{
			return;
		}

		GameObject tmpContainer = (GameObject) Instantiate(item.container, transform.position, transform.rotation);
		tmpContainer.AddComponent<CargoPod>();
		CargoPod tmpCargoPod = tmpContainer.GetComponent<CargoPod>();
		tmpCargoPod.SetCargoPod(item, quantity);

		if(items[item] == quantity)
		{
			items.Remove(item);
		}
		else
		{
			items[item] -= quantity;
		}
	}

	public bool ContainsItem (ItemC item)
	{
		if(items.ContainsKey(item))
		{
			return true;
		}
		return false;
	}
}
